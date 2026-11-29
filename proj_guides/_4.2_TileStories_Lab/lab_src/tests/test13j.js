// test13j (about 3 min, Edge over the local server): node tests/test13j.js -> PASS/FAIL per check. Round P10.7 (call 140; study _4.5 G5,
// G6, G7, D19; _4.5.1 §6's P10.7 row): the quiz rally, the timeline sort and the route's stamps, by real clicks and taps on the Lab page.
// [scene]   the console's wt_rally passes (Expert's Play opens the rally: a place held in the ring, one tapped, one chosen, a near miss; a
//           question at a stop of the tour of the wall; the timeline sort with a wrong try, then right, and the fly-back; Explorer);
// [forms]   Fun: a wrong choice is Try again (its button struck out), the right one then counts, and the end card shows the stars; Expert: a
//           wrong choice is the answer at once, and its end card shows the score with its best;
// [pause]   Ask about the view open: the ring held on the right place answers nothing; closed, it answers;
// [still]   no camera: the rally plays on the rest view's photo (no ring), and a real tap on the right place answers it;
// [route]   Quick's tour of the wall with the sort at its end: each stop with a Timeline gives its card at the phone's top, and the sort
//           opens at the end with the cards the stops gave;
// [comfort] Reduce Motion: the sort's cards fade back (no flight); text L: the sort's list and the rally's choices take their large forms;
// [stamps]  Fun Playful: a route completed shows "New stamp!" and the album's Stamps panel holds the route's stamp and Explorer; Expert:
//           no sticker, You counts the stamps;
// [editor]  6.2 lists the five games; the rally opened: its places, its three counts, Along a route; the sort opened: its cards in place
//           and On a route; 6.0 holds the rally's and the sort's rules; Places › The wall › Questions holds the ten questions; App › 1.3
//           › Album names the medals (round P10.7f: their home 6.2 › Medals, eleven in place); the voice registry holds the new lines.
// MUTATE=1 (or a list: near, stop, tries, pause, still, stamps): a near miss counts as nothing; no question at a stop; Fun gets one try;
//   the rally never pauses; the fly-back always flies; no medals. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['near', 'stop', 'tries', 'pause', 'still', 'stamps'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(120); } return false; };
  const mutate = async () => {
    if (MUT.includes('near')) await R('rallyJudge=(function(f){return function(p,c,o,x){var r=f(p,c,o,x);return r.how==="near"?{how:"none",id:null}:r}})(rallyJudge);""');
    if (MUT.includes('stop')) await R('rallyWants=function(){return null};""');
    if (MUT.includes('tries')) await R('RALLY_RULES.fun.tries=1;""');
    if (MUT.includes('pause')) await R('huntPaused=function(){return false};""');
    if (MUT.includes('still')) await R('motionCalm=function(){return false};motionOf=(function(f){return function(k){return k==="transition"?"play":f(k)}})(motionOf);""');
    if (MUT.includes('stamps')) await R('albumMedalsCheck=function(){};""'); };
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1200);
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t13j")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="classic";emit("profileChanged","length");goScreen("main",{stop:"closed"});renderPhone(false);""'); await mutate();
  MUT.forEach(m => console.log('MUTATION: ' + m));
  const clickDoc = async sel => { const c = await J(`(function(){var e=document.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  // a real tap on the wall at an answer's place (its box's middle)
  const tapPlace = async id => { const c = await J(`(function(){var b=wqAnsBox("${id}"),s=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth;return[pr.left+s.x*q,pr.top+s.y*q]})()`); await p.mouse.click(c[0], c[1]); };
  const fresh = (aud, style, text) => R(`if(ui.rally)rallyEnd("t13j",true);if(ui.sort)sortEnd("t13j",true);if(ui.hunt)huntEnd("t13j",true);rtEndRoute("t13j");if(G.on)stopTour();wlClose("t13j");setOverlay("ask",false);ph.querySelectorAll(".rl-offer,.rl-end,.srt-end,.srt-got,.al-cel").forEach(function(x){x.remove()});ui.sticker=null;P.found=[];P.profile.audience="${aud || 'fun'}";emit("profileChanged","audience");setProfile("style","${style || 'playful'}");setProfile("text","${text || 'm'}");twMotion("");LAB.noCamera=false;D.poi.solemn=false;rallyGame().route="off";sortGame().route="off";ui.camZoom=1.1;ui.family=null;goScreen("main",{stop:"closed"});renderPhone(false);rfsStand("ribeira_palace");""`);

  // ---------- [scene] ----------
  const scn = await Promise.race([J('(function(){var i=AGSCENES.findIndex(function(s){return s.id==="wt_rally"});return agRunScene(i).then(function(r){return{ok:r.ok,note:r.note}})})()'), new Promise(r => setTimeout(() => r('TIMEOUT'), 200000))]);
  ok('[scene] the console\'s wt_rally passes: ' + (scn && scn.note), scn && scn.ok === true, scn);

  // ---------- [forms] ----------
  await fresh('fun'); await R('rallyStart("t13j");""'); await until('ui.rally&&ui.rally.phase==="ask"', 20000);
  const wf = await J('ui.rally.it.choices.filter(function(c){return ui.rally.it.ok.indexOf(c.id)<0})[0].id'); await tap(`.rl-card [data-rlid="${wf}"]`); await W(300);
  const f1 = await J(`[ui.rally.phase,ui.rally.tries,!!ph.querySelector('.rl-card [data-rlid="${wf}"].no:disabled')]`); await tap(`.rl-card [data-rlid="${await J('ui.rally.it.ok[0]')}"]`); await W(300);
  const f2 = await J('[ui.rally.phase,ui.rally.verdict&&ui.rally.verdict.ok,ui.rally.stars.length]'); await R('ui.rally.k=ui.rally.n-1;""'); await tap('.rl-card [data-rl="next"]'); await until('!!ph.querySelector(".rl-end")', 6000);
  const fe = await J('[(ph.querySelector(".rl-end .rl-stars")||{}).textContent||"",!!ph.querySelector(".rl-end .rl-score")]');
  await fresh('expert', 'premium'); await R('rallyStart("t13j");""'); await until('ui.rally&&ui.rally.phase==="ask"', 20000);
  const wx = await J('ui.rally.it.choices.filter(function(c){return ui.rally.it.ok.indexOf(c.id)<0})[0].id'); await tap(`.rl-card [data-rlid="${wx}"]`); await W(300);
  const x1 = await J('[ui.rally.phase,ui.rally.verdict&&ui.rally.verdict.ok,ui.rally.right]'); await R('ui.rally.k=ui.rally.n-1;""'); await tap('.rl-card [data-rl="next"]'); await until('!!ph.querySelector(".rl-end")', 6000);
  const xe = await J('[(ph.querySelector(".rl-end .rl-score")||{}).textContent||"",!!ph.querySelector(".rl-end .rl-stars")]');
  ok('[forms] Fun: a wrong choice is Try again (struck out), the right one counts, the end shows the stars; Expert: a wrong choice is the answer at once, the end shows the score and its best',
    f1[0] === 'ask' && f1[1] === 1 && f1[2] && f2[0] === 'done' && f2[1] === true && f2[2] === 1 && /Stars: 1|Estrelas: 1/.test(fe[0]) && !fe[1] && x1[0] === 'done' && x1[1] === false && x1[2] === 0 && /0\/1|best|melhor/.test(xe[0]) && !xe[1], { f1, f2, fe, x1, xe });

  // ---------- [pause] ----------
  await fresh('expert', 'premium'); await R('rallyStart("t13j");""'); await until('ui.rally&&ui.rally.phase==="ask"', 20000);
  await R('setOverlay("ask",true);wrAim(ui.rally.it.ok[0]);""'); await W(2200);
  const pz = await J('[ui.rally.phase,ph.classList.contains("rl-paused")]'); await R('setOverlay("ask",false);renderPhone(false);""'); const pzOk = await until('ui.rally&&ui.rally.phase==="done"', 5000);
  ok('[pause] Ask open: the ring held on the right place answers nothing (the card steps back); closed, it answers', pz[0] === 'ask' && pz[1] && pzOk, { pz, pzOk });

  // ---------- [still] ----------
  await fresh('fun'); await R('LAB.previewBar=true;renderAll(true);""'); await W(200); await clickDoc('#ptool [data-pt="camera"]'); await W(500);
  await R('goScreen("main",{stop:"closed"});renderPhone(false);rallyStart("t13j");""'); await until('ui.rally&&ui.rally.phase==="ask"', 20000); await W(300);
  const s0 = await J('[cameraOn(),wallPictureOn(),!!ph.querySelector(".gdseek"),ui.rally.it.wall]'); const sid = await J('ui.rally.it.ok[0]');
  const onPhoto = await J(`(function(){var b=wqAnsBox("${sid}"),s=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2);return s.x>0&&s.x<ph.offsetWidth&&s.y>0&&s.y<ph.offsetHeight*0.6})()`);
  if (!onPhoto) await R(`(function(){var p=rtPoseOf("${sid}");ui.camX=p.x;ui.camY=p.y;camPaint()})();""`);
  await tapPlace(sid); await W(300); const s1 = await J('[ui.rally.phase,(ui.rally.log.slice(-1)[0]||{}).by]'); await clickDoc('#ptool [data-pt="camera"]'); await W(300);
  ok('[still] no camera: the rally plays on the rest view\'s photo with no ring, and a real tap on the right place answers it', !s0[0] && s0[1] && !s0[2] && s0[3] && s1[0] === 'done' && s1[1] === 'photo', { s0, s1, onPhoto });

  // ---------- [route] ----------
  await fresh('fun'); await R('P.profile.length="quick";emit("profileChanged","length");sortGame().route="finale";window.__cards=[];on("sort.card",function(id){window.__cards.push(id)});rtStart("wall_tour",{why:"t13j"});""');
  await until('ui.route&&ui.route.phase==="stop"&&G.on', 15000); await W(400); const got0 = await J('(ph.querySelector(".srt-got")||{}).textContent||""');
  let k = 0; while (k++ < 30) { const st = await J('{r:!!ui.route,ph:ui.route&&ui.route.phase,on:G.on,sort:!!ui.sort,c:!!(ui.route&&ui.route.choose)}'); if (st.sort || !st.r) break;
    if (st.c) { await R('rtPick(ui.route,"next");""'); continue } if (st.ph === 'link') { await R('rtsTurn();""'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 15000); continue }
    if (st.ph === 'stop' && st.on) { await R('rtsEnd();""'); await until('!ui.route||ui.sort||ui.route.phase==="link"||ui.route.choose', 20000); continue } await W(400); }
  const rs = await J('{sort:!!ui.sort,route:!!(ui.sort&&ui.sort.o.route),deck:ui.sort?ui.sort.deck.map(function(c){return c.id}):[],cards:window.__cards}');
  ok('[route] Quick\'s tour with the sort at its end: the first stop gave its card at the top (' + got0.slice(0, 50) + '); the sort opens at the end holding the cards the stops gave',
    /c\. 1500|1755|1580s/.test(got0) && rs.sort && rs.route && rs.cards.length >= 2 && rs.cards.every(id => rs.deck.indexOf(id) >= 0), { got0, rs });
  await R('P.profile.length="classic";emit("profileChanged","length");""');

  // ---------- [comfort] ----------
  await fresh('fun'); await R('twMotion("reduced");sortStart("t13j");ui.sort.order=ui.sort.deck.slice();sortPaint();window.__still=0;window.__fly=0;new MutationObserver(function(m){m.forEach(function(x){x.addedNodes.forEach(function(n){if(n.classList&&n.classList.contains("srt-fly")){window.__fly++;if(n.classList.contains("still"))window.__still++}})})}).observe(ph,{childList:true});""');
  await tap('[data-srt="check"]'); await until('ui.sort&&ui.sort.phase==="end"', 20000); const rm = await J('[window.__fly,window.__still]');
  await fresh('fun', 'playful', 'l'); await R('sortStart("t13j");""'); await W(300); const tl = await J('!!ph.querySelector(".srt-card--l")'); await R('sortEnd("t13j",true);rallyStart("t13j");""'); await until('ui.rally&&ui.rally.phase==="ask"', 20000); const tr = await J('!!ph.querySelector(".rl-card--l")');
  await R('setProfile("text","m");""');
  ok('[comfort] Reduce Motion: every card fades back (' + rm.join(' of ') + '), no flight; text L: the sort\'s list and the rally\'s choices take their large forms', rm[0] > 0 && rm[0] === rm[1] && tl && tr, { rm, tl, tr });

  // ---------- [stamps] ----------
  await fresh('fun', 'playful'); await R('emit("route.completed","wall_tour",4);""'); await W(300); const sk = await J('(ph.querySelector(".al-cel")||{}).textContent||""');
  await R('goScreen("album");renderPhone(false);""'); await W(300); const al = await J('[[].map.call(ph.querySelectorAll(\'[data-alset="stamps"] .al-tile--stamp.got\'),function(t){return t.dataset.alstamp}),(ph.querySelector(\'[data-alset="stamps"] .ts-badge\')||{}).textContent||""]');
  await fresh('expert', 'premium'); await R('emit("route.completed","wall_tour",4);""'); await W(300); const xs = await J('!!ph.querySelector(".al-cel")'); await R('goScreen("you");renderPhone(false);""'); await W(300);
  const yu = await J('(ph.querySelector(".you-stats")||{}).textContent||""'), nAll = await J('albumStampCount().all');
  // round P10.7f: the badges became the medals (D.wall.medals: eleven, and the four sets' section medals): 1 route + 15 medals
  ok('[stamps] Fun Playful: a route completed shows "New stamp!" (' + sk.slice(0, 40) + '); the Stamps panel holds the route\'s stamp and the Explorer medal; Expert: no sticker, You counts 2 of ' + nAll + ' stamps',
    /New stamp|Selo novo/.test(sk) && al[0].indexOf('route:wall_tour') >= 0 && al[0].indexOf('medal:explorer') >= 0 && !xs && nAll === 16 && new RegExp('2\\s*\\/\\s*' + nAll + '\\s*(Stamps|Selos)').test(yu), { sk, al, xs, yu, nAll });
  await R('goScreen("main",{stop:"closed"});renderPhone(false);""');

  // ---------- [editor] ----------
  // (P10.13, call 205 (2): Guess the year and Which came first? are games of 6.2 now, between the timeline sort and the medals)
  await fresh('expert', 'premium'); await R('ui.tab="exp";ui.level=1;ui.game="rally";ui.op={"n:6.2":true,"game:rally":true};renderEditor();""'); await W(400);
  const e1 = await J('[[].map.call(ed.querySelectorAll(\'[data-node="6.2"] details[data-fo^="game:"]\'),function(d){return d.dataset.fo}),(ed.querySelector(\'[data-fo="game:rally"]\')||{}).textContent||""]');
  await R('ui.game="timeline";ui.op={"n:6.2":true,"game:timeline":true};renderEditor();""'); await W(300);
  const e2 = await J('[[].map.call(ed.querySelectorAll(\'details[data-fo^="sc:"]\'),function(d){return d.dataset.fo}).length,(ed.querySelector(\'[data-fo="game:timeline"]\')||{}).textContent||""]');
  await R('ui.op={"n:6.0":true,"exp:gamerules":true};renderEditor();""'); await W(300); const e3 = await J('(ed.querySelector(\'[data-fo="exp:gamerules"]\')||{}).textContent||""');
  await R('ui.tab="places";ui.op={"n:3.1":true,"wall:lisbon":true,"wall:questions":true};renderEditor();""'); await W(300); const e4 = await J('ed.querySelectorAll(\'details[data-fo^="wq:"]\').length');
  // round P10.7f: 1.3 Album names the medals passively (their home: 6.2 › Medals, its last item, eleven foldouts in place)
  await R('ui.tab="app";ui.op={"n:1.3":true,"ap:album":true};renderEditor();""'); await W(300); const e5a = await J('[ed.querySelectorAll(\'details[data-fo^="ab:"]\').length,!!ed.querySelector(\'[data-fo="ap:album"] [data-gonode^="6.2"]\')]');
  await R('ui.tab="exp";ui.game="medals";ui.op={"n:6.2":true,"game:medals":true};renderEditor();""'); await W(300); const e5 = e5a[0] === 0 && e5a[1] ? await J('ed.querySelectorAll(\'details[data-fo^="md:"]\').length') : -1;
  const vl = await J('(function(){var L0=(typeof vcLines==="function"?vcLines():typeof voiceLines==="function"?voiceLines():[]);return[L0.filter(function(x){return/The rally ·/.test(x.where)}).length,L0.filter(function(x){return/The timeline sort ·/.test(x.where)}).length,L0.filter(function(x){return/a new (stamp|medal)/.test(x.where)}).map(function(x){return x.where}).filter(function(w,i,a){return a.indexOf(w)===i}).length]})()').catch(() => [-1, -1, -1]);
  ok('[editor] 6.2: five games; the rally: its places, three counts, Along a route; the sort: its 6 cards in place, On a route; 6.0: the rally\'s and the sort\'s rules; 3.1: ten questions; 1.3 Album: the medals named, 6.2 › Medals: eleven; the voice registry: ' + vl.join(' / '),
    e1[0].join() === 'game:hunt,game:puzzle,game:lost_tiles,game:rally,game:timeline,game:guess_year,game:pairs,game:medals' && /Asked/.test(e1[1]) && /How many/.test(e1[1]) && /Along a route/.test(e1[1]) && e2[0] === 6 && /On a route/.test(e2[1]) &&
    /A rally is answered by/.test(e3) && /timeline sort's tries/.test(e3) && e4 === 10 && e5 === 11 && vl[0] > 40 && vl[1] >= 12 && vl[2] === 16, { e1: [e1[0], e1[1].slice(0, 120)], e2: [e2[0], e2[1].slice(0, 120)], e3: e3.slice(0, 160), e4, e5, vl });

  ok('no page errors', errs.length === 0, errs.slice(0, 5));
  } finally { await b.close(); }
  console.log(fails ? fails + ' FAILED' : 'ALL PASS'); process.exit(fails ? 1 : 0);
})();
