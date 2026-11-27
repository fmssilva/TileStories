// test12v (about 150 s): node tests/test12v.js -> PASS/FAIL per check. Round P10.0 (call 118, study _4.5 §4 T1-T4, §5.2): the route
// runner (world/wall-route.js) on the built tour on the wall, by real taps, as a visitor plays it.
// [explore]  Explore › Tours lists "A tour of the wall" first, its places and minutes at the visitor's visit length; a real tap starts it
//            on the wall at the leftmost place, the card closed (round P10.1: the camera is no longer posed: the visitor stands at the
//            wall's start first; on the Lab's short plane the author's order holds wherever they stand);
// [plan]     round P10.7t (the visit's time filled block by block): Quick about 5 minutes (4-6), Normal longer, Deep longer still (the
//            references' real times); each stop keeps the blocks of its Depth's importances (no budget); each stop plays only what its plan
//            keeps (the teaser and the end always);
// [words]    the start names the places, the minutes and the first place; each link names the next place by the way it lies along the
//            wall; the arrival names the place and its summary; the end names the places; Fun's lines are Fun's ("Follow me!"), Expert's
//            calmer; no line opens with "Now";
// [link]     a stop's last line said: the told place is the next one, named on the edge pointer ("Next along the wall: …", the ordinary
//            pointer to it stepped aside) or on the balloon; Azu walks along the ledge; a real tap on the edge pointer turns the phone
//            there and its stop begins with its arrival line, Azu on (no hop from the guide's button again); Reduce Motion: Azu never walks;
// [card]     at a stop the balloon's ⤢ opens the card at Half at the same step and Back to the wall brings the balloon back;
// [jump]     the Mini's Stops (a real tap) lists the four stops with Here on the current one; a real tap on the last goes there by a link;
// [end]      the last stop's end line is the route's end, the balloon becomes What next?, the route is over (round P10.1: a jump plans
//            again, so the stops jumped over still play first, each turned to and let end, then the end);
// [rest]     without the camera (the preview bar's No camera) Explore's route plays on the rest view, and a link walks the photo to the
//            next place by itself;
// [editor]   Experiences › 6.1 Routes: the automatic row first (Automatic · from the places, Azu leads, each length's minutes, 4 stops);
//            opened: Who leads (Azu; You, in order; You, open: all three play since round P10.3), each stop with its minutes per length;
//            a real click on You, in order writes it (one Undo step) and the route's line says You, in order leads;
// [voice]    the registry has the route's lines (the start per visit length and audience, each arrival, each link between two stops,
//            the end), owned by world/wall-route.
// MUTATE=1 (or a list: budget, link, pointer, walk, jump): every step plays (the importance ignored); a stop's end goes to What next? (no link); the edge pointer
//   keeps the place's own name; Azu hops instead of walking; the list's rows do nothing. Each turns its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['budget', 'link', 'pointer', 'walk', 'jump'] : process.env.MUTATE.split(',')) : [];
  const T0 = Date.now();
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  await p.goto(labUrl('#probe')); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await p.waitForTimeout(1200);
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v)})').then(JSON.parse);
  const until = async (cond, ms) => { const t0 = Date.now(); while (Date.now() - t0 < (ms || 30000)) { if (await R('!!(' + cond + ')')) return true; await W(150); } return false; };
  // a real tap on the phone: the element's centre, the mouse there (the phone's own pointer events)
  // round P10.7e: Explore's longer page (the places by section) puts Tours below the fold: the row is scrolled into view first, as a visitor does
  const tap = async sel => { const c = await J(`(function(){var e=ph.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;if(e.scrollIntoView)e.scrollIntoView({block:"nearest"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  const click = async sel => { const c = await J(`(function(){var e=ed.querySelector(${JSON.stringify(sel)});if(!e||!e.getClientRects().length)return null;e.scrollIntoView({block:"center"});var q=e.getBoundingClientRect();return[q.left+q.width/2,q.top+q.height/2]})()`); if (!c) return false; await p.mouse.click(c[0], c[1]); return true };
  if (MUT.includes('budget')) { await R('var _rti=rtInfos;rtInfos=function(c,p,x){return _rti(c,p,x).map(function(s){return Object.assign({},s,{imp:1})})};RT_MEMO={};""'); console.log('MUTATION: every step plays (the importance ignored)'); }
  if (MUT.includes('link')) { await R('rtLinkStart=function(){var R=ui.route;R.phase="end";G.waiting=false;stopTour()};""'); console.log('MUTATION: a stop\'s end goes to What next? (no link)'); }
  if (MUT.includes('pointer')) { await R('var _rls=rtLinkStart;rtLinkStart=function(k,l){_rls(k,l);if(ui.wt&&ui.wt.link){ui.wt.link.title=rtName(ui.wt.link.to);ui.wt.link.lead=""}};""'); console.log('MUTATION: the edge pointer keeps the place\'s own name'); }
  if (MUT.includes('walk')) { await R('var _aws=azWallStand;azWallStand=function(to,size,hop,done,walk){return _aws(to,size,hop||!!walk,done,false)};""'); console.log('MUTATION: Azu hops instead of walking'); }
  if (MUT.includes('jump')) { await R('rtJump=function(){rtListClose(true)};""'); console.log('MUTATION: the list\'s rows do nothing'); }
  await R('if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t12v")}P.guide.mute=true;P.introSeen=true;setWall("lisbon");P.profile.length="quick";emit("profileChanged","length");goScreen("explore",{stop:"closed"});renderPhone(false);""');
  // the link watched each frame: Azu walking, the balloon's way, the title on the edge pointer or the balloon
  const watchLink = ms => J(`new Promise(function(res){var o={walk:false,moved:0,dock:"",ball:"",ptr:[]},w=ui.wt,s0=w&&w.s?{x:w.s.x,y:w.s.y}:null,t0=performance.now();(function f(){var az=ph.querySelector(".azwalker.az-wall"),d=ph.querySelector(".wt-dock"),bt=ph.querySelector(".wt-ball .wt-title");
    if(az&&az._walking)o.walk=true;if(d)o.dock=d.getAttribute("aria-label")+"|"+d.textContent;if(bt)o.ball=bt.textContent;if(ui.wt&&ui.wt.s&&s0)o.moved=Math.max(o.moved,Math.round(Math.hypot(ui.wt.s.x-s0.x,ui.wt.s.y-s0.y)));
    o.ptr=pointersList().map(function(x){return x.p.id});if(performance.now()-t0<${ms}&&ui.route&&ui.route.phase==="link")requestAnimationFrame(f);else res(o)})()})`);
  const endStop = () => R('(function(){var st=D.tour.guideSteps.filter(function(s){return s.act==="end"}).pop();if(st)twStep(st.id)})();""');

  // ---------- [explore] ----------
  const row = await J('(function(){var r=ph.querySelector(".xp [data-xpsec=tour] [data-xproute]"),all=[].map.call(ph.querySelectorAll(".xp [data-xpsec=tour] .ts-row"),function(e){return e.getAttribute("data-xproute")||e.getAttribute("data-xptour")});return{first:all[0],text:r?r.textContent:"",min:rtPlan(D.wall.routes[0],"quick").min}})()');
  // round P10.1: Explore no longer poses the camera at the first stop (the route starts where the visitor stands): the visitor stands at
  // the wall's start, by the Arched gate, then taps the row (on the Lab's short plane the author's order holds wherever they stand)
  await R('rtPoseAt("arched_gate");""');
  await tap('.xp [data-xproute="wall_tour"]'); await until('ui.route&&G.on&&ui.wt&&ui.route.i===0', 10000);
  const st0 = await J('(function(){var R=ui.route;return{stops:R.stops.map(function(s){return s.place}),place:ui.wt&&ui.wt.place,view:ui.view,stop:ui.stop,len:R.len,line:stepText(D.tour.guideSteps[0]),first:rtName(R.stops[0].place)}})()');
  ok('[explore] Explore › Tours lists A tour of the wall first, its places and minutes at the visit length (Quick)', row.first === 'wall_tour' && row.text.indexOf('A tour of the wall') === 0 && row.text.indexOf('4 places · about ' + row.min + ' min') > 0, row);
  ok('[explore] a real tap starts it on the wall at the leftmost place (the Arched gate), the card closed, at Quick', st0.place === 'arched_gate' && st0.view === 'main' && st0.stop === 'closed' && st0.len === 'quick' && st0.stops.join() === 'arched_gate,ribeira_palace,twin_tower_church,domed_church', st0);

  // ---------- [plan] ----------
  const plan = await J('(function(){var r=D.wall.routes[0],q=rtPlan(r,{level:"quick"}),c=rtPlan(r,{level:"classic"}),d=rtPlan(r,{level:"deep"});return{q:q.secs,c:c.secs,d:d.secs,qk:q.stops.map(function(s){return s.keep.length}),ck:c.stops.map(function(s){return s.keep.length})}})()');
  ok('[plan] Quick plays in about 5 minutes (4 to 6), Normal longer, Deep longer still (real sums); each stop keeps fewer blocks at Quick than at Normal, none more',
    plan.q >= 240 && plan.q <= 360 && plan.c > plan.q && plan.d > plan.c && plan.qk.every((n, i) => n <= plan.ck[i]) && plan.qk.some((n, i) => n < plan.ck[i]), plan);
  const played = await J('(function(){var R=ui.route;return{keep:Object.keys(R.keep),played:D.tour.guideSteps.map(function(s){return s.id}),acts:D.tour.guideSteps.map(function(s){return s.act})}})()');
  ok('[plan] the stop plays only what its plan keeps, its teaser first and its end last', played.played.length > 1 && played.played.every(id => played.keep.indexOf(id) >= 0) && played.acts[0] === 'teaser' && played.acts[played.acts.length - 1] === 'end', played);

  // ---------- [words] ----------
  const words = await J(`(function(){var R=ui.route,S=R.stops,out={};var keep=P.profile.audience;
    ["expert","fun"].forEach(function(a){P.profile.audience=a;out[a]={start:rtEntryLine(S,0,5),arrive:rtEntryLine(S,1,5),links:[rtLinkLine(S[0].place,S[1].place),rtLinkLine(S[2].place,S[3].place),rtLinkLine(S[1].place,S[0].place)],end:rtExitLine(S,3,null)}});P.profile.audience=keep;
    out.dirs=[routeLinkDir(placeById(S[0].place),placeById(S[1].place)),routeLinkDir(placeById(S[2].place),placeById(S[3].place))];out.summary=L(placeById(S[1].place).summary);return out})()`);
  const e = words.expert, f = words.fun, all = [e.start, e.arrive, e.end, f.start, f.arrive, f.end].concat(e.links, f.links);
  ok('[words] the start names the places, the minutes and the first place; the arrival the place and its summary; the end the places',
    /4 places, about 5 minutes/.test(e.start) && /Arched gate/.test(e.start) && /Ribeira Palace/.test(e.arrive) && e.arrive.indexOf(words.summary) > 0 && /4 places/.test(e.end), e);
  ok('[words] each link names the next place by the way it lies along the wall (right, up, and left back), never opening with "Now"',
    words.dirs.join() === 'right,up' && /right/.test(e.links[0]) && /Ribeira Palace/.test(e.links[0]) && /hill/.test(e.links[1]) && /Domed church/.test(e.links[1]) && /left/.test(e.links[2]) && all.every(t => !/^Now\b/.test(t)), [words.dirs, e.links]);
  ok('[words] Fun\'s lines are Fun\'s (Follow me!), Expert\'s calmer', /^Follow me!/.test(f.links[0]) && !/Follow me/.test(e.links[0]) && f.start !== e.start && f.end !== e.end, [f.links[0], e.links[0]]);

  // ---------- [card] at the first stop ----------
  await R('if(!ph.querySelector(\'.wt-ball [data-wt="card"]\')){ui.wt.size="caption";ui.wt.key=""}""'); await W(300);
  const i0 = await R('G.i'); await tap('.wt-ball [data-wt="card"]'); await until('ui.stop==="half"&&ph.querySelector(\'.wt-back [data-wt="back"]\')', 4000);
  const c1 = await J('[ui.stop,G.i,ui.wt&&ui.wt.where]'); await tap('.wt-back [data-wt="back"]'); await until('ui.stop==="closed"&&ui.wt&&ui.wt.where==="wall"', 4000);
  const c2 = await J('[ui.stop,G.i,G.on,ui.route&&ui.route.i]');
  ok('[card] at a stop the balloon\'s ⤢ opens the card at Half at the same step; Back to the wall brings the balloon back, the route going on', c1[0] === 'half' && c1[1] === i0 && c1[2] === 'card' && c2[0] === 'closed' && c2[1] === i0 && c2[2] && c2[3] === 0, { i0, c1, c2 });

  // ---------- [link] the first stop's end ----------
  await endStop(); const linked = await until('ui.route&&ui.route.phase==="link"', 25000);
  const lk = await J('(function(){var R=ui.route;return R?{to:R.stops[R.next]&&R.stops[R.next].place,told:ui.wt&&ui.wt.place,title:ui.wt&&ui.wt.link&&ui.wt.link.title,exit:R.exit,said:G.tpText}:null})()');
  const seen = await watchLink(2500);
  ok('[link] the stop\'s last line is the link (said), then the told place is the next one, the Ribeira Palace', linked && lk && lk.to === 'ribeira_palace' && lk.told === 'ribeira_palace' && lk.said === lk.exit && /Ribeira Palace/.test(lk.exit), lk);
  ok('[link] the next place named on the edge pointer ("Next along the wall: …") or on the balloon; the ordinary pointer to it stepped aside',
    /^Next along the wall: the Ribeira Palace\|Next along the wall/.test(seen.dock) || /^Next along the wall: the Ribeira Palace$/.test(seen.ball), seen);
  ok('[link] no ordinary edge pointer names the next place during the link', seen.ptr.indexOf('ribeira_palace') < 0, seen.ptr);
  ok('[link] Azu walks along the ledge to it', seen.walk, seen);
  const turned = await tap('.wt-dock'); if (!turned) await R('rtsTurn();""');
  const arrived = await until('ui.route&&ui.route.i===1&&ui.route.phase==="stop"&&G.on', 15000);
  const ar = await J('(function(){var R=ui.route;return{poi:ui.m.poi,place:ui.wt&&ui.wt.place,line:stepText(D.tour.guideSteps[0]),entry:R.entry,hop:ui.wt&&ui.wt.hop,walker:!!ph.querySelector(".azwalker.az-wall")}})()');
  ok('[link] a real tap on the edge pointer turns the phone there; its stop begins with its arrival line, Azu on the wall all along (no hop)', turned && arrived && ar.poi === 'painting' && ar.place === 'ribeira_palace' && ar.line === ar.entry && /^Here it is: the Ribeira Palace/.test(ar.line) && ar.hop === false && ar.walker, { turned, arrived, ar });

  // ---------- [jump] the Mini's Stops ----------
  const mini = await tap('.gdock [data-rt="list"]'); await until('ph.querySelector(".rt-list [data-rtjump]")', 4000);
  const ls = await J('(function(){var rs=[].map.call(ph.querySelectorAll(".rt-list [data-rtjump]"),function(e){return[e.dataset.rtjump,!!e.querySelector(".ts-badge"),e.textContent]});return{rows:rs,paused:G.paused}})()');
  await tap('.rt-list [data-rtjump="3"]'); const jl = await until('ui.route&&ui.route.phase==="link"&&ui.route.next===3', 4000);
  const jw = await J('[ui.wt&&ui.wt.place,G.tpText,!ph.querySelector(".rt-list")]');
  if (!(await tap('.wt-dock'))) await R('rtsTurn();""');
  const jarr = await until('ui.route&&ui.route.i===3&&ui.route.phase==="stop"&&G.on', 15000);
  ok('[jump] the Mini\'s Stops (a real tap) lists the four stops, Here on the current one, the tour paused', mini && ls.rows.length === 4 && ls.rows[1][1] && !ls.rows[0][1] && ls.paused, ls);
  ok('[jump] a real tap on the last stop goes there by a link (its line said), and its stop begins', jl && jw[0] === 'domed_church' && /Domed church/.test(jw[1]) && jw[2] && jarr, { jl, jw, jarr });

  // ---------- [end] ----------
  // the stops the jump went past still play (planned again from the last stop): each one turned to and let end, then the route's end
  for (let n = 0; n < 4 && await R('!!(ui.route&&ui.route.state.order.length>1)'); n++) { await endStop(); await until('ui.route&&ui.route.phase==="link"', 25000); if (!(await tap('.wt-dock'))) await R('rtsTurn();""'); await until('ui.route&&ui.route.phase==="stop"&&G.on', 15000); }
  await endStop(); const ended = await until('ui.wt&&ui.wt.end&&!ui.route', 25000);
  const en = await J('[!!ph.querySelector(".wt-ball--end .wt-end"),G.tpText]');
  ok('[end] the last stop\'s end line is the route\'s end; the balloon becomes What next?; the route is over', ended && en[0] && /4 places/.test(en[1]), { ended, en });
  await R('if(G.on)stopTour();wtEnd();""');

  // ---------- [walk] Reduce Motion: Azu appears at the next stop ----------
  await R('P.profile.motion="reduced";LAB.phone.reduce=true;applyTokens();emit("profileChanged","motion");rtStart("wall_tour",{pose:true});""');
  await until('ui.route&&G.on&&ui.route.i===0', 10000); await endStop(); await until('ui.route&&ui.route.phase==="link"', 25000);
  const rm = await watchLink(2000);
  ok('[link] Reduce Motion: Azu never walks (he appears at the next place)', !rm.walk, rm);
  await R('rtEndRoute("t12v");if(G.on)stopTour();wtEnd();P.profile.motion="phone";LAB.phone.reduce=false;applyTokens();emit("profileChanged","motion");""');

  // ---------- [rest] no camera ----------
  await R('cameraSet(false);""'); await W(500);
  const xp = await tap('.xp [data-xproute="wall_tour"]'); await until('ui.route&&G.on&&ui.wt&&ui.route.i===0', 10000);
  const r0 = await J('[ui.wt&&ui.wt.rest,ph.classList.contains("wt-resting"),ui.camX]');
  await endStop(); await until('ui.route&&ui.route.phase==="link"', 25000);
  const rArr = await until('ui.route&&ui.route.i===1&&ui.route.phase==="stop"&&G.on', 15000);
  const r1 = await J('[ui.wt&&ui.wt.rest,ui.wt&&ui.wt.place,ui.camX]');
  ok('[rest] without the camera Explore\'s route plays on the rest view; a link walks the photo to the next place by itself (no turn), its stop begins',
    xp && r0[0] && r0[1] && rArr && r1[0] && r1[1] === 'ribeira_palace' && Math.abs(r1[2] - r0[2]) > 0.01, { r0, r1, rArr });
  await R('rtEndRoute("t12v");if(G.on)stopTour();wtEnd();cameraSet(true);""');

  // ---------- [editor] Experiences › 6.1 Routes ----------
  await R('ui.tab="exp";ui.level=1;ui.op={};renderEditor();""'); await W(400);
  const ed1 = await J('(function(){var n=ed.querySelector(\'[data-node="6.1"]\'),it=n&&n.querySelector(\'[data-fo="route:wall_tour"]\');return{node:!!n,item:!!it,line:it?it.querySelector("summary").textContent:"",first:n?(n.querySelector(":scope > .inner > details")||{}).dataset.fo:""}})()');
  await R('ui.op["route:wall_tour"]=true;ui.op["n:6.1"]=true;renderEditor();""'); await W(400);
  const ed2 = await J('(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\'),rs=it?[].map.call(it.querySelectorAll(".row"),function(r){var l=r.querySelector("label");return[l?l.textContent:"",r.textContent]}):[];return{rows:rs.map(function(r){return r[0]}),who:(it&&it.querySelector(\'[data-set="@D.wall.routes.0.who"]\')?[].map.call(it.querySelectorAll(\'[data-set="@D.wall.routes.0.who"]\'),function(b){return b.textContent}):[]),stops:rs.filter(function(r){return/^\\d\\./.test(r[0])}).map(function(r){return r[1]})}})()');
  const undo0 = await R('D.wall.routes[0].who');
  const wrote = await click('[data-set="@D.wall.routes.0.who"][data-v="ordered"]'); await W(400);
  const ed3 = await J('[D.wall.routes[0].who,(ed.querySelector(\'[data-fo="route:wall_tour"] summary\')||{}).textContent||"",(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\'),r=it&&[].filter.call(it.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&l.textContent.indexOf("Who leads")===0})[0];return r?r.textContent:""})(),(function(){var it=ed.querySelector(\'[data-fo="route:wall_tour"]\'),r=it&&[].filter.call(it.querySelectorAll(".row"),function(x){var l=x.querySelector("label");return l&&l.textContent.indexOf("Plays now")===0})[0];return r?r.textContent:""})()]');
  await R('undo();""'); await W(300); const ed4 = await R('D.wall.routes[0].who');
  ok('[editor] Experiences › 6.1 Routes: the automatic row first (Automatic · from the places, Azu leads, the three references\' real times, 4 stops)',
    ed1.node && ed1.item && ed1.first === 'route:wall_tour' && /A tour of the wall/.test(ed1.line) && /Automatic · from the places · Azu leads · Quick about \d+ min · Normal \d+ · Deep \d+/.test(ed1.line) && /4 stops/.test(ed1.line), ed1);
  ok('[editor] opened: Who leads (Azu; You, in order; You, open), each stop with its seconds and blocks at Quick, Normal and Deep (round P10.7t), Try',
    ed2.who.join('|') === 'Azu|You, in order|You, open' && ed2.rows.indexOf('Try') >= 0 && ed2.stops.length === 4 && ed2.stops.every(t => /Quick \d+ s \(\d+ blocks.* Normal \d+ s \(\d+ blocks.* Deep \d+ s/.test(t)), ed2);
  ok('[editor] a real click on You, in order writes it (one Undo step back) and the route line says You, in order leads', undo0 === 'azu' && wrote && ed3[0] === 'ordered' && /You, in order leads/.test(ed3[1]) && !/later/.test(ed3[1]) && ed4 === 'azu', { undo0, ed3, ed4 });

  // ---------- [voice] ----------
  const vo = await J('(function(){var L=voiceLines({lang:"en"}).filter(function(x){return x.owner==="world/wall-route"});return{n:L.length,w:L.map(function(x){return x.where})}})()');
  const has = re => vo.w.some(w => re.test(w));
  ok('[voice] the registry has the route\'s lines: the start (each visit length and audience), the arrivals, the links between two stops, the end',
    has(/the start \(Quick, Expert\)/) && has(/the start \(Normal, Fun\)/) && has(/the arrival at the Ribeira Palace|the arrival at The Ribeira Palace/) && vo.w.filter(w => /the link to/.test(w)).length >= 12 && has(/the end \(Expert\)/), vo);

  console.log('page errors:', JSON.stringify(errs.slice(0, 5)));
  ok('[errors] no page error', errs.length === 0, errs.slice(0, 3));
  } catch (x) { fails++; console.log('FAIL crashed: ' + x.message) }
  console.log((fails ? 'FAILED ' + fails : 'ALL PASS') + ' (' + Math.round((Date.now() - T0) / 1000) + ' s)');
  await b.close(); process.exit(fails ? 1 : 0);
})();
