// test15e (Playwright + the installed Edge, about 3 min): node tests/test15e.js -> PASS/FAIL per check. Round 80 → 100 % · The map,
// part 3 (calls 178, 222, 223; _4.11 §8.3; study _4.10 §5.5, M8, M16), through the visitor's and the Editor's own controls.
// [crowd]    the wall with Today's city on, Expert and Fun at 390 px, text M and L, at the painting's east end: no word of the layers sits
//            under the phone's chrome (the city bar, the pointers, the badge, You are here, the guide) nor outside the screen; the edge
//            arrow's words are placed by the arrow and You are here keeps off them; no wall name lies under the chrome; no pointer to a
//            place off the screen shows under the direction badge;
// [pick]     3.1 › Georeference › a control point › Pick on the map: a real click moves its map spot (snapped to a building's corner or a
//            street, said under the map), one Undo step brings it back; Alt + click: free (the spot as clicked);
// [nudge]    the arrows on the picker: Shift + → 10 m east, ↑ 1 m north, a burst is one Undo step; on the Lab's wall a pressed handle is
//            selected (the place under it never tapped) and the arrows nudge its mark (Shift 10 units), one Undo step;
// [today]    3.3.1 › Today › Pick on the map (a real click opens it) and a click on the map sets where the place stands today (the author's);
// [spot]     M16: 3.1 › Questions › a Where today question › + Add a spot, a click on the map: the bank gains a spot named after the nearest
//            named place of the open map data, an answer the questions can pick; one Undo step takes it away;
// [wikidata] the proposals by name: the four points with no Wikidata id get their item (each near its map spot); Accept links one in one
//            click, Refuse keeps one out for good; with a place's point gone its item comes back as a new point, Accept adds it;
// [proposer] the painting's two ends and its river line each quarter, paired with today's shore; Accept adds a softer point (0.5) the
//            fit counts;
// [oldmap]   M8: Expert's 1650 plan switch (a real tap) drapes Tinoco's plan over the painting's east end (its ink drawn in the plan's
//            box, none elsewhere), its credit in the bar; Fun has no switch; the record public domain from the national library, its
//            nine points, its fit under 40 m; 3.1 names the old plan and the sections.
// MUTATE=1 (or a list: crowd, pick, snap, nudge, today, spot, wikidata, proposer, oldmap): the chrome not taken; a pick writing nothing;
// no snapping; no nudge; the map closed; Add a spot writing nothing; no Wikidata proposals; no point proposals; no drape. Each turns
// its checks red.
const { chromium, labUrl } = require('./pw');
(async () => {
  let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 1400) : '')); };
  const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['crowd', 'pick', 'snap', 'nudge', 'today', 'spot', 'wikidata', 'proposer', 'oldmap'] : process.env.MUTATE.split(',')) : [];
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', args: ['--autoplay-policy=no-user-gesture-required', '--disable-accelerated-2d-canvas'] });
  const p = await b.newPage({ viewport: { width: 1500, height: 1000 } });
  const errs = []; p.on('pageerror', e => errs.push(e.message));
  try {
  const R = src => p.evaluate(s => LAB.run(s), src), W = ms => p.waitForTimeout(ms), J = src => R('Promise.resolve(' + src + ').then(function(v){return JSON.stringify(v===undefined?null:v)})').then(JSON.parse);
  await p.goto(labUrl('#probe', {})); await p.waitForFunction(() => window.LAB && window.LAB.run, null, { timeout: 90000 }); await W(1500);
  await p.addStyleTag({ content: '#ptool{display:none!important}' });
  const base = (aud, tx) => 'if(G.gd){G.gd.manual=true;if(G.gd.cur)gdStop("t15e")}P.guide.mute=true;P.introSeen=true;P.profile.asked=true;var ob=ph.querySelector(".onb");if(ob)ob.remove();D.app.welcome.on=false;D.wall.routeRules.ambient.on=false;setWall("lisbon");setProfile("lang","en");P.profile.audience="' + (aud || 'expert') + '";P.profile.motion="phone";P.profile.text="' + (tx || 'm') + '";P.profile.mode="light";P.profile.length="classic";emit("profileChanged","audience");if(ui.city&&ui.city.on)mlClose();timeGlideStop();timeHome("home");goScreen("main",{stop:"closed"});renderPhone(false);""';
  if (MUT.includes('crowd')) await R('mlChromeBoxes=function(){return[]};""');
  if (MUT.includes('pick')) await R('gpSet=function(){};""');
  if (MUT.includes('snap')) await R('geoSnap=function(at){return{at:{lat:at.lat,lon:at.lon},kind:"",name:"",m:0}};""');
  if (MUT.includes('nudge')) await R('GP_KEYS={};""');
  if (MUT.includes('today')) await R('gpMapHtml=(function(f){return function(s,l){return/^today/.test(s)?"":f(s,l)}})(gpMapHtml);""');
  if (MUT.includes('spot')) await R('gpSet=(function(f){return function(s,a,n){if(/^add/.test(s))return;return f(s,a,n)}})(gpSet);""');
  if (MUT.includes('wikidata')) await R('geoWdProposals=function(){return[]};""');
  if (MUT.includes('proposer')) await R('geoPointProposals=function(){return[]};""');
  if (MUT.includes('oldmap')) await R('mlOldmap=function(){};""');
  const box = sel => p.$(sel).then(e => e && e.boundingBox());
  const meters = (a, c) => J(`(function(){var g=D.wall.geo,u=geoLocal(g,${a.lat},${a.lon}),v=geoLocal(g,${c.lat},${c.lon});return[Math.round((v[0]-u[0])*10)/10,Math.round((v[1]-u[1])*10)/10]})()`);

  // ---------- [crowd] ----------
  const crowd = [];
  for (const aud of ['expert', 'fun']) for (const tx of ['m', 'l']) {
    await R(base(aud, tx) + ';ui.city.layers={streets:true,shore:true,spots:true,city3d:false,oldmap:false};mlOpen("menu");""'); await W(4200);
    await R('mainLookAt(0.86,0.8);worldKick();""'); await W(2200);
    crowd.push(await J(`(function(){var r0=ph.getBoundingClientRect(),q=r0.width/ph.offsetWidth,rc=function(el){var b=el.getBoundingClientRect();return{l:(b.left-r0.left)/q,t:(b.top-r0.top)/q,r:(b.right-r0.left)/q,b:(b.bottom-r0.top)/q,sel:el.className}},
      over=function(a,c){return a.l<c.r-1&&a.r>c.l+1&&a.t<c.b-1&&a.b>c.t+1},chrome=[].map.call(ph.querySelectorAll(".ml-bar,.mn-ptr.placed,.gw-dir,.gw-here,.azfab.onwall .azgl"),rc).filter(function(c){return c.r>c.l}),
      here=ph.querySelector(".gw-here"),H=here?rc(here):null,bad=[],out=[],W0=ph.offsetWidth,H0=ph.offsetHeight;
      (ML.boxes||[]).forEach(function(bx){chrome.forEach(function(c){if(bx.kind==="edge"&&/gw-here/.test(c.sel))return;if(over(bx,c))bad.push(bx.kind+":"+bx.id+" under "+c.sel)});if(bx.l<0||bx.r>W0||bx.t<0||bx.b>H0)out.push(bx.kind+":"+bx.id)});
      var names=(WORLD.placed||[]).filter(function(L){return!L.hidden&&!L.off}).filter(function(L){var a={l:L.x,t:L.y,r:L.x+L.w,b:L.y+L.h};return chrome.some(function(c){return over(a,c)})}).map(function(L){return L.text});
      var dir=ph.querySelector(".gw-dir"),D0=dir?rc(dir):null,ptr=D0?[].filter.call(ph.querySelectorAll(".mn-ptr"),function(m){return getComputedStyle(m).visibility!=="hidden"&&over(rc(m),D0)}).length:0;
      var E=ML.edgeRect;return{ptrUnderBadge:ptr,aud:"${aud}",tx:"${tx}",edgeForm:ML.forms.ribeira_palace,edge:E,hereOff:!!(E&&H)&&!over({l:E.l,t:E.t,r:E.r,b:E.b},H),bad:bad,out:out,names:names,n:(ML.boxes||[]).length}})()`));
  }
  ok('[crowd] Today\'s city at the painting\'s east end, Expert and Fun, text M and L: no word under the chrome nor off the screen, the edge words by their arrow with You are here clear of them, no wall name under the chrome, no pointer showing under the badge',
    crowd.every(c => c.bad.length === 0 && c.ptrUnderBadge === 0 && c.out.length === 0 && c.names.length === 0 && c.edgeForm >= 0 && c.edge && c.hereOff && c.n >= 2), crowd);

  // ---------- [pick] ----------
  await R(base() + ';edGoNode("3.1|wall:geo");ui.op["geo:points"]=true;ui.op["gp:cp_chagas"]=true;renderEditor();var f=ed.querySelector(\'[data-gpview="cp|1"]\');if(f)f.scrollIntoView({block:"center"});""'); await W(1000);
  const a0 = await J('D.wall.geo.points[1].at'), u0 = await J('undoPast.length');
  let vb = await box('[data-gpview="cp|1"]');
  if (vb) { await p.mouse.click(vb.x + vb.width * 0.62, vb.y + vb.height * 0.4); await W(700) }
  const a1 = await J('({at:D.wall.geo.points[1].at,words:(ed.querySelector(\'[data-gp="cp|1"] .gp-words\')||{}).textContent,u:undoPast.length})');
  await R('undo();renderAll(true);""'); await W(400); const a2 = await J('D.wall.geo.points[1].at');
  const moved = await meters(a0, a1.at);
  ok('[pick] a real click on the control point\'s map moves its map spot (' + moved.join(', ') + ' m), snapped ("' + a1.words + '"), one Undo step back',
    Math.hypot(moved[0], moved[1]) > 20 && /snapped to/.test(a1.words || '') && a1.u === u0 + 1 && a2.lat === a0.lat && a2.lon === a0.lon, { a0, a1, a2, u0, moved });
  await R('var f=ed.querySelector(\'[data-gpview="cp|1"]\');if(f)f.scrollIntoView({block:"center"});""'); await W(300); vb = await box('[data-gpview="cp|1"]');
  const want = await J(`(function(){var v=ed.querySelector('[data-gpview="cp|1"] .gp-in').getBoundingClientRect(),f=mediaRec("media:map_city_lab").format,b=f.bbox,x=${vb ? vb.x + vb.width * 0.31 : 0},y=${vb ? vb.y + vb.height * 0.57 : 0},fx=(x-v.left)/v.width,fy=(y-v.top)/v.height;return{lat:b[2]-fy*(b[2]-b[0]),lon:b[1]+fx*(b[3]-b[1])}})()`);
  if (vb) { await p.keyboard.down('Alt'); await p.mouse.click(vb.x + vb.width * 0.31, vb.y + vb.height * 0.57); await p.keyboard.up('Alt'); await W(600) }
  const a3 = await J('({at:D.wall.geo.points[1].at,words:(ed.querySelector(\'[data-gp="cp|1"] .gp-words\')||{}).textContent})'), off = await meters(want, a3.at);
  ok('[pick] Alt + click: free, the spot as clicked (' + Math.round(Math.hypot(off[0], off[1]) * 10) / 10 + ' m off the click), "' + (a3.words || '').split(' · ')[0] + '"', Math.hypot(off[0], off[1]) < 2 && /free/.test(a3.words || ''), { want, a3, off });

  // ---------- [nudge] ----------
  await p.click('[data-gpview="cp|1"]', { position: { x: 5, y: 5 }, modifiers: ['Alt'] }).catch(() => {}); await W(400);
  const n0 = await J('({at:D.wall.geo.points[1].at,u:undoPast.length})');
  await R('gpRefocus("cp|1");""'); await p.keyboard.down('Shift'); await p.keyboard.press('ArrowRight'); await p.keyboard.up('Shift'); await p.keyboard.press('ArrowUp'); await W(1200);
  const n1 = await J('({at:D.wall.geo.points[1].at,u:undoPast.length,label:undoPast.length?undoPast[undoPast.length-1].label:""})'), dn = await meters(n0.at, n1.at);
  await R('undo();renderAll(true);""'); await W(300); const n2 = await J('D.wall.geo.points[1].at');
  ok('[nudge] the arrows on the map: Shift + → ' + dn[0] + ' m east, ↑ ' + dn[1] + ' m north, one Undo step ("' + n1.label + '") brings both back',
    Math.abs(dn[0] - 10) < 1.5 && Math.abs(dn[1] - 1) < 1.5 && n1.u === n0.u + 1 && n2.lat === n0.at.lat && n2.lon === n0.at.lon, { n0, n1, n2, dn });
  // the wall: press a handle (it is selected), then the arrows
  await R('goScreen("main",{stop:"closed"});renderPhone(false);var q=D.wall.geo.points[0];if(typeof camLookAt==="function")camLookAt(q.wall.x,q.wall.y);worldKick();""'); await W(1500);
  const hp = await J('(function(){var q=D.wall.geo.points[0],s=worldToScreen(q.wall.x,q.wall.y),r=ph.getBoundingClientRect(),k=r.width/ph.offsetWidth;return{x:r.left+s.x*k,y:r.top+s.y*k}})()');
  await p.mouse.move(hp.x, hp.y); await p.mouse.down(); await p.mouse.up(); await W(400);
  const w0 = await J('({sel:ui.gp.sel,w:D.wall.geo.points[0].wall,u:undoPast.length,tap:!!ui.tap})');
  await p.keyboard.press('ArrowRight'); await p.keyboard.down('Shift'); await p.keyboard.press('ArrowDown'); await p.keyboard.up('Shift'); await W(1200);
  const w1 = await J('({w:D.wall.geo.points[0].wall,u:undoPast.length})'); await R('undo();renderAll(true);""'); await W(300); const w2 = await J('D.wall.geo.points[0].wall');
  ok('[nudge] on the Lab\'s wall a pressed handle is selected (' + w0.sel + ', the place under it not tapped): → 1 unit, Shift + ↓ 10 units down, one Undo step back',
    w0.sel === 'cp_saopaulo' && !w0.tap && Math.abs(w1.w.x - w0.w.x - 1) < 0.01 && Math.abs(w1.w.y - w0.w.y - 10) < 0.01 && w1.u >= w0.u + 1 && Math.abs(w2.x - w0.w.x) < 0.01 && Math.abs(w2.y - w0.w.y) < 0.01, { w0, w1, w2 });

  // ---------- [today] ----------
  await R('var i=D.wall.pois.findIndex(function(p){return p.id==="arched_gate"});ui.tab="places";ui.m=ui.m||{};ui.m.place="arched_gate";ui.op["poi:arched_gate"]=true;edGoNode("3.3.1");ui.m.place="arched_gate";ui.op["poi:arched_gate"]=true;renderEditor();var b0=ed.querySelector(\'[data-geotoday="\'+i+\'|map"]\');if(b0)b0.scrollIntoView({block:"center"});""'); await W(800);
  const ti = await J('D.wall.pois.findIndex(function(p){return p.id==="arched_gate"})'), t0 = await J('placeById("arched_gate").today');
  const tb = await p.$(`[data-geotoday="${ti}|map"]`); if (tb) { await tb.click(); await W(600) }
  await R(`var f=ed.querySelector('[data-gpview="today|${ti}"]');if(f)f.scrollIntoView({block:"center"});""`); await W(300);
  const tv = await box(`[data-gpview="today|${ti}"]`); if (tv) { await p.mouse.click(tv.x + tv.width * 0.45, tv.y + tv.height * 0.55); await W(600) }
  const t1 = await J('placeById("arched_gate").today'); const tm = t1.at && t0.at ? await meters(t0.at, t1.at) : [0, 0];
  ok('[today] 3.3.1 › Today › Pick on the map (a real click) opens the map; a click sets where it stands today (' + Math.round(Math.hypot(tm[0], tm[1])) + ' m away, from ' + t1.from + ')',
    !!tb && !!tv && t1.from === 'author' && Math.hypot(tm[0], tm[1]) > 5, { tb: !!tb, tv: !!tv, t0, t1 });
  await R('undo();renderAll(true);""'); await W(300);

  // ---------- [spot] ----------
  const qi = await J('D.wall.questions.findIndex(function(q){return q.id==="q_today_lookout"})');
  await R(`edGoNode("3.1|wall:questions");ui.op["wq:q_today_lookout"]=true;renderEditor();var b0=ed.querySelector('[data-gpadd="${qi}"]');if(b0)b0.scrollIntoView({block:"center"});""`); await W(700);
  const s0 = await J(`Object.keys(D.wall.questions[${qi}].spots||{})`);
  const ab = await p.$(`[data-gpadd="${qi}"]`); if (ab) { await ab.click(); await W(600) }
  await R(`var f=ed.querySelector('[data-gpview="add|${qi}"]');if(f)f.scrollIntoView({block:"center"});""`); await W(300);
  const sv = await box(`[data-gpview="add|${qi}"]`); if (sv) { await p.mouse.click(sv.x + sv.width * 0.5, sv.y + sv.height * 0.5); await W(700) }
  const s1 = await J(`(function(){var q=D.wall.questions[${qi}],k=Object.keys(q.spots||{}),n=k[k.length-1],sp=q.spots[n];return{keys:k,name:sp&&sp.name.en,from:sp&&sp.from,opt:wqAnsOpts().some(function(o){return o[0]==="today:"+n}),row:!!ed.querySelector('[data-fo="wqs:q_today_lookout:'+n+'"]')}})()`);
  await R('undo();renderAll(true);""'); await W(300); const s2 = await J(`Object.keys(D.wall.questions[${qi}].spots||{})`);
  ok('[spot] M16\'s + Add a spot and a click on the map: the bank gains "' + s1.name + '" (' + s1.from + '), an answer the questions can pick, its row in place; one Undo step takes it away',
    s1.keys.length === s0.length + 1 && !!s1.name && s1.opt && s1.row && s2.length === s0.length, { s0, s1, s2 });

  // ---------- [wikidata] ----------
  await R('edGoNode("3.1|wall:geo");ui.op["geo:props"]=true;renderEditor();var f=ed.querySelector(\'[data-fo="geo:props"]\');if(f)f.scrollIntoView({block:"start"});""'); await W(800);
  const wd0 = await J('gpProposals().wd.map(function(x){return x.kind+":"+x.point+":"+x.q+":"+x.m})');
  const acc = await p.$('[data-gpprop="wd:Q100874082|cp_chagas|accept"]'); if (acc) { await acc.click(); await W(500) }
  const ref = await p.$('[data-gpprop="wd:Q136648690|cp_damasio|refuse"]'); if (ref) { await ref.click(); await W(500) }
  const wd1 = await J('({chagas:D.wall.geo.points.filter(function(p){return p.id==="cp_chagas"})[0].wikidata,refused:D.wall.geo.refused||[],left:gpProposals().wd.map(function(x){return x.point})})');
  // a place's point gone (the Domed church's): its item by the place's name comes back as a new point
  await R('window.T15E_KEEP=JSON.stringify(D.wall.geo.points);D.wall.geo.points=D.wall.geo.points.filter(function(p){return p.id!=="cp_alcantara"});geoRebake();renderAll(true);var f=ed.querySelector(\'[data-fo="geo:props"]\');if(f)f.scrollIntoView({block:"start"});""'); await W(800);
  const nw = await J('gpProposals().wd.filter(function(x){return x.kind==="new"}).map(function(x){return{id:x.id,place:x.place,label:x.label,m:x.m}})');
  const an = nw[0] ? await p.$(`[data-gpprop="${nw[0].id}|accept"]`) : null; if (an) { await an.click(); await W(500) }
  const wd2 = await J('D.wall.geo.points.filter(function(p){return/^cp_wd_/.test(p.id)}).map(function(p){return{id:p.id,state:p.state,wd:p.wikidata,what:p.what.en}})');
  await R('D.wall.geo.points=JSON.parse(window.T15E_KEEP);D.wall.geo.refused=[];geoRebake();renderAll(true);""');
  ok('[wikidata] by name: ' + wd0.length + ' points get their item (each within its km); Accept links the Chagas church (' + wd1.chagas + '), Refuse keeps the Vitorino Damásio square out; a place\'s point gone, its item comes back new ("' + (nw[0] && nw[0].label) + '") and Accept adds it',
    wd0.length === 4 && wd0.every(x => /^link:/.test(x)) && !!acc && !!ref && wd1.chagas === 'Q100874082' && wd1.refused.indexOf('wd:Q136648690|cp_damasio') >= 0 && wd1.left.length === 2 &&
    nw.length >= 1 && nw[0].place === 'domed_church' && wd2.length === 1 && wd2[0].state === 'confirmed' && /^Q\d+$/.test(wd2[0].wd), { wd0, wd1, nw, wd2 });

  // ---------- [proposer] ----------
  await R('renderAll(true);var f=ed.querySelector(\'[data-fo="geo:props"]\');if(f)f.scrollIntoView({block:"start"});""'); await W(600);
  const pp0 = await J('({pp:gpProposals().pp.map(function(x){return x.kind+":"+x.f+":"+Math.round(x.wall.x)}),n:geoNow().n})');
  const pa = await p.$('[data-gpprop="pp:0|accept"]'); if (pa) { await pa.click(); await W(600) }
  const pp1 = await J('({p:D.wall.geo.points.filter(function(p){return p.id==="cp_pp_0"}).map(function(p){return{w:p.weight,st:p.state,from:p.from,x:p.wall.x}})[0],n:geoNow().n,left:gpProposals().pp.length})');
  await R('undo();renderAll(true);""'); await W(300);
  ok('[proposer] the painting\'s ends and its river every quarter (' + pp0.pp.join(' ') + '); Accept adds the west end as a softer point the fit counts (' + pp0.n + ' → ' + pp1.n + ')',
    pp0.pp.length === 5 && /^end:0:0$/.test(pp0.pp[0]) && /^end:1:640$/.test(pp0.pp[4]) && !!pa && pp1.p && pp1.p.w === 0.5 && pp1.p.st === 'confirmed' && pp1.n === pp0.n + 1 && pp1.left === 4, { pp0, pp1 });

  // ---------- [oldmap] ----------
  await R(base('expert') + ';ui.city.layers={streets:false,shore:false,spots:false,city3d:false,oldmap:false};mlOpen("menu");""'); await W(4200);
  await R('mainLookAt(0.9,0.45);OLD.k=0;worldKick();""'); await W(1200);
  const sw = await p.$('#ph [data-ml="oldmap"]'); if (sw) { await sw.click(); await W(2600) }
  const om = await J(`(function(){var c=ph.querySelector("canvas#world,canvas.world,canvas")||null;return{on:ui.city.layers.oldmap,cells:OLD.cells||0,box:OLD.box,k:OLD.k,credit:(ph.querySelector(".ml-bar__credit")||{}).textContent||"",bake:!!OLD.cv}})()`);
  const ink = await J(`(function(){if(!OLD.cv||!OLD.box)return null;var c=OLD.cv.getContext("2d"),s=OLD_RULES.res,inside=0,outside=0,B=OLD.box,a=function(x,y){return c.getImageData(Math.round(x*s),Math.round(y*s),1,1).data[3]};
    for(var x=B.x0;x<B.x1;x+=3)for(var y=B.y0;y<B.y1;y+=3)if(a(x,y)>40)inside++;for(var x2=0;x2<B.x0;x2+=3)for(var y2=0;y2<D.wall.plane.h;y2+=3)if(a(x2,y2)>40)outside++;return{inside:inside,outside:outside}})()`);
  await R(base('fun') + ';ui.city.layers={streets:true,shore:true,spots:true,city3d:false,oldmap:false};mlOpen("menu");""'); await W(3000);
  const fun = await J('!!ph.querySelector("#ph [data-ml=oldmap]")||!!ph.querySelector("[data-ml=oldmap]")');
  const rec = await J('(function(){var r=mediaRec("media:tinoco_1650"),F=geoOldFit(r.geo);return{lic:r.licence,url:r.source.url,n:r.geo.points.length,med:F.median_m,draft:r.review,file:r.file}})()');
  await R(base() + ';edGoNode("3.1|wall:geo");renderEditor();""'); await W(600);
  const ed3 = await J('(function(){var t=(ed.querySelector(\'[data-fo="wall:geo"]\')||{}).textContent||"";return{old:/Tinoco/.test(t)&&/9 points on the plan/.test(t),sec:/1 section: 0-640, a tile ≈ [\\d.]+ m along the river/.test(t)}})()');
  ok('[oldmap] Expert\'s 1650 plan switch (a real tap) drapes Tinoco\'s plan over the painting\'s east end (' + om.cells + ' cells, x ' + (om.box ? Math.round(om.box.x0) + '-' + Math.round(om.box.x1) : '?') + '; ink ' + (ink && ink.inside) + ' inside, ' + (ink && ink.outside) + ' west of it), its credit in the bar; Fun has no switch',
    !!sw && om.on && om.k === 1 && om.cells >= 40 && om.box && om.box.x0 > 350 && om.box.x1 > 600 && ink && ink.inside > 200 && ink.outside === 0 && /Tinoco/.test(om.credit) && !fun, { sw: !!sw, om, ink, fun });
  ok('[oldmap] the record: public domain, the national library\'s copy, one draft, its own nine points, its fit ' + rec.med + ' m; 3.1 names the old plan and the sections',
    /^Public domain/.test(rec.lic) && /purl\.pt\/4503/.test(rec.url) && rec.n === 9 && rec.med < 40 && rec.draft === 'draft' && ed3.old && ed3.sec, { rec, ed3 });
  } catch (e) { fails++; console.log('FAIL (crashed) ' + (e && e.stack || e)) }
  ok('no page errors', errs.length === 0, errs.slice(0, 3));
  console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
  await b.close(); process.exit(fails ? 1 : 0);
})();
