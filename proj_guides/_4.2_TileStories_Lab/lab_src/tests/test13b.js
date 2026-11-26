// test13b (about 2 min, Edge over the local server): node tests/test13b.js -> PASS/FAIL per check. Round P10.3 (call 126; study _4.5.1
// §4.1, §4.2 rules 6, 8 and 9, §5; _4.5 C1, C4, T7): the visitor leads, the ambient offer, a story's start, 6.0's The line, the time
// left's floor and the three marks of the P10.2 review, by real clicks and taps on the Lab page.
// [scene]   the console's wt_lead passes (You, in order woken by walking after 1.2 s, You, open woken out of order then the nearest
//           unseen, the ambient offer once after 12 s and never twice, a story started on the picture);
// [editor]  6.1's Who leads plays all three (no "later"), Type (List / Story) a real click with one Undo step and the Order line
//           following it; 6.0's The line (Along the foot / On the path zone / Off) and the ambient offer's passive row;
// [lead]    You, in order by Explore's row: the lead's toast, the balloon gone, the line still drawn, guidance quiet ("a route the
//           visitor leads"); a tap on the next stop's marker wakes it at once; You, open: the strip's and the line's ticks, no numbers;
// [story]   a story away from its first stop: Walk there leads there (the pointer first), the stop wakes on arrival with the wake line;
// [line]    The line Off: no line nor beads on the wall (the strip still shows); On the path zone: the foot, said in the Editor;
// [floor]   +2 min until 2 minutes are left: the plan fitted to the Quick plan's minutes, nothing dropped (call 126 b);
// [marks]   Playful's start balloon: the words in two lines unclipped, From the beginning inside the balloon and inside its own border;
//           with the strip open Azu clear of the palace's Reconstruction label; the drop offer's first teleprompter line a whole sentence.
// MUTATE=1 (or a list: wake, nearest, ambient, story, line, floor, marks): the wake at once; You, open in a list's order; the ambient offer
//   again for a place; a story starting where the visitor stands; The line ignored; no floor; the start balloon with its picture and Azu
//   over the label. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['wake', 'nearest', 'ambient', 'story', 'line', 'floor', 'marks'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  const mutate = async () => {
    if (MUT.includes('wake')) await R('routeWake=function(w,id,now){return{id:id,t:now,woke:id}};""');
    if (MUT.includes('nearest')) await R('routeNearest=function(mid){return mid.slice().sort(function(a,b){return a.idx-b.idx})};""');
    if (MUT.includes('ambient')) await R('setInterval(function(){ui.amb.seen={}},200);""');
    if (MUT.includes('story')) await R('routeKeptStart=function(){return null};""');
    if (MUT.includes('line')) await R('rtLineRule=function(){return"foot"};""');
    if (MUT.includes('floor')) await R('rtFloor=function(){return 0};""');
    if (MUT.includes('marks')) await R('rtFromStartOffered=function(){return false};wtAzuLedge=(function(f){return function(p,size){var o=f(p,size),l=ph.querySelector(".ts-recon");if(!l)return o;var q=l.getBoundingClientRect(),r=ph.getBoundingClientRect();return{x:q.left-r.left+q.width/2,y:q.bottom-r.top}}})(wtAzuLedge);""'); };
  const load = async () => { await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
    await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13b")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate(); };
  await p.goto(labUrl('#probe')); await load();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const box = sel => J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var q=e.getBoundingClientRect();return{l:q.left,t:q.top,r:q.right,b:q.bottom}})()`);
  const start = async at => { await R(`rtEndRoute("t13b");if(G.on)stopTour();ambHide();rtLeadHide();goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("${at}");goScreen("explore",{stop:"closed"});renderPhone(false);""`); await tap('.xp [data-xproute="wall_tour"]'); };
  const setRoute = (who, type) => R(`D.wall.routes[0].who="${who}";D.wall.routes[0].type="${type}";""`);
  await R('P.profile.length="classic";emit("profileChanged","length");if(!LAB.realLength)rtRealLength(true);""');

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_lead"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 120000))]);
  ok('[scene] the console\'s wt_lead passes: ' + (scn && scn.note), scn && scn.ok === true, scn);
  await R('P.profile.length="classic";emit("profileChanged","length");if(!LAB.realLength)rtRealLength(true);ui.amb.seen={};""');

  // ---------- [editor] ----------
  await R('ui.tab="exp";ui.level=1;ui.op={"route:wall_tour":true,"n:6.1":true};renderEditor();""'); await W(400);
  const rows0 = await J('(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\')||ed;return[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent})})()');
  const whoTxt = await J('(function(){var e=document.querySelector(\'#ed [data-set$="routes.0.who"]\');return e?e.parentNode.textContent:""})()');
  const tC = await clickDoc('#ed [data-set$="routes.0.type"][data-v="story"]'); await W(300);
  const t1 = await J('[D.wall.routes[0].type,rtOrderLine(D.wall.routes[0])]'); await R('undo();renderEditor();""'); await W(200); const t2 = await J('D.wall.routes[0].type');
  ok('[editor] 6.1: Who leads plays all three (no "later"), Type a real click (Story: the Order line Kept), one Undo step back to List',
    rows0.includes('Who leads') && rows0.includes('Type') && !/later/.test(whoTxt) && tC && t1[0] === 'story' && /^Kept/.test(t1[1]) && t2 === 'list', { rows0, whoTxt, tC, t1, t2 });
  await R('ui.tab="exp";ui.level=1;ui.op={"exp:shared":true,"n:6.0":true};renderEditor();""'); await W(400);
  const rows1 = await J('(function(){var it=ed.querySelector(\'[data-fo="exp:shared"]\');return it?[].map.call(it.querySelectorAll(".row > label"),function(l){return l.textContent}):[]})()');
  ok('[editor] 6.0 › Routes: The line and the ambient offer\'s passive row', rows1.includes('The line') && rows1.includes('The ambient offer'), rows1);

  // ---------- [lead] ----------
  await setRoute('ordered', 'list'); await start('arched_gate');
  const l1 = await until('ui.route&&ui.route.phase==="lead"&&!!ph.querySelector(".rt-lead")', 6000);
  const l1d = await J('[!!ui.wt,G.on,gdContext().route,WAY.beads.length,gdGate(gdContext(),gdNow())]');
  const wk1 = await until('ui.route&&ui.route.phase==="stop"&&G.on', 5000); await R('rtsEnd();""'); await until('ui.route&&ui.route.phase==="lead"', 20000);
  const nx = await J('routeNext(ui.route.state)');
  // a tap on the next stop's bead on the strip, then Go there: it wakes at once (the visitor need not walk there)
  await tap('.wstrip .ws-bar'); await W(300); await tap(`.wstrip [data-wsid="${nx}"]`); await W(300); await tap('.wstrip [data-ws="go"]');
  const tapWake = await until(`ui.route&&ui.route.phase==="stop"&&G.on&&ui.route.stops[ui.route.i].place==="${nx}"`, 3000); await R('ui.wstOpen=false;""');
  ok('[lead] You, in order: the lead\'s toast, no balloon, the line drawn, guidance quiet ("a route the visitor leads"); the first stop woke; a tap on the next stop wakes it',
    l1 && l1d[0] === false && l1d[1] === false && /visitor leads/.test(l1d[2]) && l1d[3] > 0 && /visitor leads/.test(l1d[4]) && wk1 && tapWake === true, { l1, l1d, wk1, nx, tapWake });
  await setRoute('open', 'list'); await start('twin_tower_church'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 6000); await R('rtsEnd();""'); await until('ui.route&&ui.route.phase==="lead"', 20000);
  await R('ui.wstOpen=true;WST.html="";wstPaint();""'); await W(300);
  const op = await J('[[].map.call(ph.querySelectorAll(".wstrip .ws-bead"),function(b){return b.textContent}),WAY.beads.length,ui.route.state.why,routeNext(ui.route.state)]');
  ok('[lead] You, open: the strip ticks the place seen, no numbers ahead; the plan nearest first (the Domed church next to the twin-tower church)',
    op[0].filter(t => t === '\u2713').length === 1 && op[0].filter(t => t === '').length === 3 && op[2] === 'nearest first' && op[3] === 'domed_church', op);
  await R('ui.wstOpen=false;""');

  // ---------- [story] ----------
  await setRoute('azu', 'story'); await start('ribeira_palace');
  const s1 = await until('!!ph.querySelector(\'[data-rtstory="walk"]\')', 5000); const s1t = await J('(ph.querySelector(".rt-lead")||{}).textContent||""');
  await tap('[data-rtstory="walk"]'); await W(300);
  const s2 = await J('[ui.route.phase,routeNext(ui.route.state),(ph.querySelector(".mn-ptr")||{}).textContent||"",!!ph.querySelector(".rt-lead")]');
  await R('rfsStand("arched_gate");""'); const s3 = await until('ui.route&&ui.route.phase==="stop"&&G.on', 5000); const s3e = await J('ui.route.entry');
  ok('[story] away from its first stop: two chips; Walk there leads there (the pointer first), it wakes on arrival with the wake line',
    s1 && /Arched gate/.test(s1t) && s2[0] === 'lead' && s2[1] === 'arched_gate' && /Arched gate/.test(s2[2]) && !s2[3] && s3 && /Arched gate/.test(s3e) && !/A tour of the whole wall|Let's walk/.test(s3e), { s1, s1t, s2, s3, s3e });

  // ---------- [line] ----------
  await setRoute('azu', 'list'); await R('D.wall.routeRules.line="off";""'); await start('ribeira_palace'); await until('ui.route&&G.on', 6000); await W(600);
  const ln1 = await J('[WAY.beads.length,!!ph.querySelector(".wstrip")]');
  await R('D.wall.routeRules.line="path";ui.tab="exp";ui.level=1;ui.op={"exp:shared":true,"n:6.0":true};renderEditor();worldKick();""'); await W(600);
  const ln2 = await J('[WAY.beads.length,(function(){var it=ed.querySelector(\'[data-fo="exp:shared"]\');return it?it.textContent.indexOf("No path zone on this wall yet")>=0:false})()]');
  await R('D.wall.routeRules.line="foot";renderEditor();""');
  ok('[line] Off: no line nor beads, the strip still shows; On the path zone: along the foot, and the Editor says so', ln1[0] === 0 && ln1[1] && ln2[0] > 0 && ln2[1], { ln1, ln2 });

  // ---------- [floor] ----------
  await R('rtEndRoute("t13b");ui.rtVisitT0=0;LAB.rtClock=0;""'); await start('ribeira_palace'); await until('ui.route&&G.on', 6000);
  // the preview bar's +2 min (drawn while a route plays); where the bar has not redrawn yet, its own step
  // pressed until 2 minutes are left (a press that lands while the bar redraws is pressed again)
  await R('renderAll(true);""'); let clicks = 0; for (let i = 0; i < 24 && await J('rtLeft(ui.route.len)>=150'); i++) { if (await clickDoc('[data-pt="rtclock"]')) clicks++; else await R('LAB.rtClock+=120000;""'); await W(60); }
  await R('rtsEnd();""'); await until('ui.route&&(ui.route.phase==="link"||ui.route.choose)', 20000);
  console.log('  (+2 min pressed ' + clicks + ' times)');
  const fl = await J('[Math.round(rtLeft(ui.route.len)),Math.round(rtFloor(rtRoute("wall_tour"))),Math.round(ui.route.state.secs),ui.route.state.dropped,ui.route.state.over]');
  ok('[floor] 2 minutes left: the plan fitted to the Quick plan\'s minutes (its floor), nothing dropped, never over', fl[0] < 150 && fl[1] > fl[0] && fl[2] <= fl[1] + 1 && fl[3].length === 0 && fl[4] === 0, fl);

  // ---------- [marks] ----------
  await R('rtEndRoute("t13b");ui.rtVisitT0=0;LAB.rtClock=0;setProfile("style","playful");setProfile("mode","light");renderAll(true);goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("ribeira_palace");rtStart("wall_tour",{why:"t13b"});""');
  await until('!!ph.querySelector(\'.wt-ball [data-rt="fromstart"]\')', 6000); await W(900);
  const mb = await J('(function(){var b=ph.querySelector(".wt-ball .ts-panel")||ph.querySelector(".wt-ball"),c=ph.querySelector(\'.wt-ball [data-rt="fromstart"]\'),l=ph.querySelector(".wt-ball .wt-l"),r=function(e){var q=e.getBoundingClientRect();return{l:q.left,t:q.top,r:q.right,b:q.bottom}};var lab=c&&(c.querySelector(".ts-chip__label")||c);return{ball:b&&r(b),chip:c&&r(c),lw:lab&&lab.scrollWidth,cw:lab&&lab.clientWidth,pic:!!ph.querySelector(".wt-ball .wt-pic"),clip:l&&l.scrollHeight>l.clientHeight+1,text:l&&l.textContent}})()');
  const inside = (a, o) => a && o && a.l >= o.l - 0.5 && a.r <= o.r + 0.5 && a.t >= o.t - 0.5 && a.b <= o.b + 0.5;
  ok('[marks] Playful\'s start balloon: no picture beside the words, the words unclipped, From the beginning inside the balloon and its label inside its border',
    mb && !mb.pic && !mb.clip && inside(mb.chip, mb.ball) && mb.lw <= mb.cw + 1, mb);
  await R('ui.wstOpen=true;WST.html="";wstPaint();""'); await W(1600);
  const az = await box('.azwalker.az-wall'), lb = await box('.ts-recon');
  const ov = az && lb ? Math.max(0, Math.min(az.r, lb.r) - Math.max(az.l, lb.l)) * Math.max(0, Math.min(az.b, lb.b) - Math.max(az.t, lb.t)) : -1;
  ok('[marks] with the strip open Azu stands clear of the palace\'s Reconstruction label', ov === 0, { az, lb, ov });
  await R('ui.wstOpen=false;setProfile("style","premium");renderAll(true);""');
  const dl = await J('(function(){var t=rtFill(TXT("rt_drop"),[null,"Arched gate"],{0:"2"}),L0=tpLines(t);return L0.ws.slice(L0.ls[0].a,L0.ls[0].b+1).join(" ")})()');
  ok('[marks] the drop offer\'s first line is a whole sentence, never a loose comma ("' + dl + '")', /[.!?]$/.test(dl), dl);
  } catch (e) { ok('the run finished: ' + e.message, false) }
  try { await R('rtEndRoute("t13b");D.wall.routes[0].who="azu";D.wall.routes[0].type="list";D.wall.routeRules.line="foot";if(LAB.realLength)rtRealLength(false);""') } catch (e) {}
  ok('No page errors', errs.length === 0, errs.slice(0, 4));
  await b.close();
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
