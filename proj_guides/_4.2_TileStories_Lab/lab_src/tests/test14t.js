// test14t (Node, about 2 s): node tests/test14t.js -> PASS/FAIL per check. Round 80 % · Play and extras (calls 178, 202; study _4.8 W5,
// G2-G5, J1, J2, L2, C5; _4.5 E8): the pure rules of world/time-play-plan.js and phone/session-plan.js, run as the page runs them (one
// context: core/state.js, core/effects.js, core/media.js, core/content.js, world/places.js, world/wall-moments.js, world/moment-plan.js,
// world/time-plan.js, world/find-plan.js, then the two files), on the Lab wall's real axis, scene, places and media.
// [loupe]    the glass's stops: at home (c. 1700) the quake, the rebuilding and today, never the wall's own stop; it opens on the author's
//            stop (today), else the latest; the chip goes round; at today the home comes back on the rim; the circle kept in the screen;
// [changed]  What changed from c. 1700 to today: the palace's patch first, then the places gone by then, three at most; a place under the
//            patch is the patch's change; Expert's "what stayed": places standing at both; the find in the glass and its 1 s hold;
// [year]     Guess the year: 1758 for "1758" right; 1600 for "1580s" close, 11 years out; 1700 for "1758" far; Expert's ±5 right (1753 for
//            1758); Fun's stop pick right or close, its three choices the answer's stop and its neighbours;
// [ask]      set_time's parse: "before the earthquake" c. 1700, "after the quake" the rebuilding, "today", "antes do terramoto", a year (1600:
//            between the stops), a stop's id; a question with no time null;
// [era]      the era filter: a place's eras from its Built years and 8.2's eras; facetFilter keeps the Manueline places with eras chosen;
// [journey]  The city through time's plan is the acts' plan, second for second, at Quick, Normal and Deep; an authored journey's stops in
//            order, Quick within 40 s; the build's journey check flags a stop out of the axis's order;
// [day]      A day in 1700: the Day axis at dawn at the start, the morning by noon, dusk, night at the end; Quick ends at dusk; Calm holds a stop;
// [session]  a message keeps only its kind's fields (a name, a chat line dropped); a find ticks once per phone; the late joiner at stop 4
//            is offered the three it missed, about 3 min; the Gallery by date and Fun's pairs (two eras a pair, the older the answer).
// MUTATE=1 (or a list: loupe, changed, year, ask, era, journey, day, session): the wall's own stop on the rim; the patch left out; Expert's
//   right band at 50 years; "before" read as after; the era's end ignored; the journey's stops from the axis not the acts; the knots
//   reversed; the fields not cleaned. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['loupe', 'changed', 'year', 'ask', 'era', 'journey', 'day', 'session'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {},
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/find-plan.js'].forEach(f => load(f));
load('world/time-play-plan.js', s => {
  s = mut('loupe', s, '&&s.id!==cur}).map(', '}).map(', 'the wall\'s own stop on the rim');
  s = mut('changed', s, 'if(kind==="changed")at(to).forEach(', 'if(false)at(to).forEach(', 'the patch left out');
  s = mut('year', s, 'var YEAR_RULES={right_y:5,', 'var YEAR_RULES={right_y:50,', 'Expert\'s right band at 50 years');
  s = mut('ask', s, 'if(W.quake.test(s)&&W.before.test(s))return pick(k-1,', 'if(W.quake.test(s)&&W.before.test(s))return pick(k+1,', '"before" read as after');
  s = mut('era', s, '&&(t.to==null||y<t.to)&&out.indexOf(t.id)<0', '&&out.indexOf(t.id)<0', 'the era\'s end ignored');
  s = mut('journey', s, 'if(m.scene&&scenePlanOf){', 'if(false){', 'the journey\'s stops from its own list, not the acts');
  s = mut('day', s, 'knots:[[0,0],[0.42,1],[0.74,2],[0.92,3]]', 'knots:[[0,3],[0.42,2],[0.74,1],[0.92,0]]', 'the knots reversed');
  return s });
load('phone/session-plan.js', s => mut('session', s, 'F.forEach(function(k){if(m[k]!==undefined)out[k]=m[k]});', 'Object.keys(m).forEach(function(k){out[k]=m[k]});', 'the fields not cleaned'));
const J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));
const SC = 'D.wall.scenes.filter(function(x){return x.id==="quake1755"})[0]';

// ---------- [loupe] ----------
const lp = J(`(function(){var sc=${SC},h=loupeStops(sc,"c1700"),t=loupeStops(sc,"today");return{home:h,today:t,pick:loupeStopPick(h,"today"),pick2:loupeStopPick(h,"y1580"),pick3:loupeStopPick(t,"today"),next:loupeNext(h,"today",1),prev:loupeNext(h,"quake",-1),
  c:loupeCircle(5,900,390,844,"expert"),cf:loupeCircle(200,400,390,844,"fun")}})()`);
ok('[loupe] at home the rim offers the quake, the rebuilding and today (never c. 1700, the wall\'s own); at today the home comes back and today leaves', lp.home.join() === 'quake,rebuild,today' && lp.today.join() === 'c1700,quake,rebuild', lp);
ok('[loupe] it opens on the author\'s stop (today), else the latest the rim offers (y1580 is not patched: today; at today: the rebuilding); the chip goes round', lp.pick === 'today' && lp.pick2 === 'today' && lp.pick3 === 'rebuild' && lp.next === 'quake' && lp.prev === 'today', lp);
ok('[loupe] the circle: 32 % of the width (Fun 40 %), kept 10 px inside the screen', lp.c.r === 62.4 && lp.c.x === 72.4 && lp.c.y === 771.6 && lp.cf.r === 78, { c: lp.c, cf: lp.cf });

// ---------- [changed] ----------
const ch = J(`(function(){var sc=${SC},B={x0:300,y0:500,x1:520,y1:640},pats=[{stop:"rebuild",key:"rebuild",box:B,name:"arcades"},{stop:"today",key:"today",box:B,name:"today"}],
  pl=D.wall.pois.map(function(p){return{id:p.id,name:p.id,p:p,box:{x0:p.pos.x-22,y0:p.pos.y-22,x1:p.pos.x+22,y1:p.pos.y+22}}}),
  a=whatChanged("c1700","today",{patches:pats,places:pl,kind:"changed"}),s=whatChanged("c1700","today",{patches:pats,places:pl,kind:"stayed"}),
  inP=pl.filter(function(x){var c={x:(x.box.x0+x.box.x1)/2,y:(x.box.y0+x.box.y1)/2};return c.x>=B.x0&&c.x<=B.x1&&c.y>=B.y0&&c.y<=B.y1}).map(function(x){return x.id}),
  f=a.slice(0,1),o1=loupeOver(f,{x:410,y:570,r:30}),o2=loupeOver(f,{x:700,y:100,r:30}),h1=loupeHold(null,o1,0.5),h2=loupeHold(h1,o1,0.6),h3=loupeHold(h2,null,0.1);
  return{a:a.map(function(x){return x.id+":"+x.kind}),s:s.map(function(x){return x.id+":"+x.kind}),inP:inP,o1:o1&&o1.id,o2:o2,h1:h1,h2:h2,h3:h3}})()`);
ok('[changed] c. 1700 to today: the palace\'s patch first, then places gone by today, three at most, none under the patch', ch.a.length === 3 && ch.a[0] === 'patch:today:patch' && ch.a.slice(1).every(x => /:gone$/.test(x)) && !ch.a.some(x => ch.inP.some(id => x === 'place:' + id + ':gone')), ch);
ok('[changed] Expert\'s "what stayed": three places standing at both stops, no patch', ch.s.length === 3 && ch.s.every(x => /^place:.*:stayed$/.test(x)), ch.s);
ok('[changed] the find in the glass (its middle on the palace) and not far away; held 1.1 s it is found (0.5 s not yet), a gap starts again', ch.o1 === 'patch:today' && ch.o2 === null && ch.h1.found === '' && ch.h1.s === 0.5 && ch.h2.found === 'patch:today' && ch.h3.s === 0, ch);

// ---------- [year] ----------
const yr = J(`[yearScore(1758,"1758","expert"),yearScore(1600,"1580s","expert"),yearScore(1700,"1758","expert"),yearScore(1753,"1758","expert"),yearScore("rebuild","1758","fun"),yearScore("quake","1758","fun"),yearScore("y1147","1758","fun"),yearChoices("1758"),yearChoices("1147")]`);
ok('[year] Expert: 1758 right (0); 1600 for the 1580s close, 11 years out; 1700 for 1758 far (58); 1753 for 1758 right (within 5)', yr[0].verdict === 'right' && yr[0].off === 0 && yr[1].verdict === 'close' && yr[1].off === 11 && yr[2].verdict === 'far' && yr[2].off === 58 && yr[3].verdict === 'right', yr.slice(0, 4));
ok('[year] Fun: the rebuilding for 1758 right, the big shake close (3 years), 1147 far; never a fail word; its three choices the answer\'s stop and its neighbours', yr[4].verdict === 'right' && yr[5].verdict === 'close' && yr[6].verdict === 'far' && yr[7].join() === 'quake,rebuild,today' && yr[8].join() === 'y1147,y1500,y1580', yr.slice(4));

// ---------- [ask] ----------
const ak = J(`["Show me the palace before the earthquake","What came after the quake?","show me today","Mostre-me o paço antes do terramoto","What was here in 1600?","rebuild","Tell me about the ships"].map(function(q){var t=parseAskTime(q);return t?t.stop+" "+t.v+" "+t.why:null})`);
ok('[ask] before the earthquake c. 1700; after the quake the rebuilding; today; antes do terramoto c. 1700; 1600 between the stops; a stop\'s id; no time null', ak[0] === 'c1700 3 before the event' && ak[1] === 'rebuild 5 after the event' && ak[2] === 'today 6 today' && ak[3] === 'c1700 3 before the event' && /^y1580 2\.1\d* a year$/.test(ak[4]) && ak[5] === 'rebuild 5 a stop' && ak[6] === null, ak);

// ---------- [era] ----------
const er = J(`(function(){var E=[{id:"er_medieval",to:1495},{id:"er_manueline",from:1495,to:1580},{id:"er_philippine",from:1580,to:1640},{id:"er_baroque",from:1640,to:1755},{id:"er_pombaline",from:1755}],
  a=placeEras({built:[1501,1520]},E),b=placeEras({built:[1580,1758]},E),c=placeEras({built:[]},E);return{a:a,b:b,c:c,f1:facetFilter({eras:a},{eras:["er_manueline"]}),f2:facetFilter({eras:b},{eras:["er_manueline"]}),f3:facetFilter({eras:c},{eras:[]})}})()`);
ok('[era] a place\'s eras from its Built years (1501 Manueline; 1580 Philippine and 1758 Pombaline, never Manueline); the era filter keeps the Manueline place only', er.a.join() === 'er_manueline' && er.b.join() === 'er_philippine,er_pombaline' && er.c.length === 0 && er.f1 && !er.f2 && er.f3, er);

// ---------- [journey] ----------
const jn = J(`(function(){var sc=${SC},m=D.wall.moments.filter(function(x){return x.id==="through_time"})[0],out={same:m.stops===sc.acts,ok:[]};["quick","classic","deep"].forEach(function(len){var c={aud:"expert",len:len,reduce:false,calm:false,tier:2,ageMin:12},
  jp=journeyPlan(m,c,scenePlan),ap=actsPlan(sc,scenePlan(sc,c),c);out.ok.push(len+":"+(jp.stops.map(function(s){return s.key+s.t0+"-"+s.t1}).join()===ap.acts.map(function(a){return a.key+a.t0+"-"+a.t1}).join()&&jp.len_s===ap.len_s&&jp.stops.length>0))});
  var L0=D.wall.moments.filter(function(x){return x.id==="palace_lives"})[0],q=journeyPlan(L0,{len:"quick"}),c2=journeyPlan(L0,{len:"classic",calm:true}),bad=JSON.parse(JSON.stringify(L0));bad.stops.reverse();
  out.lives=q.stops.map(function(s){return s.key}).join();out.q=q.len_s;out.calm=c2.stills.length;out.probs=journeyProblems(D.wall.moments).length;out.bad=journeyProblems([bad]);return out})()`);
ok('[journey] The city through time holds the scene\'s acts (one home) and its plan is the acts\' plan, second for second, at Quick, Normal and Deep', jn.same && jn.ok.join() === 'quick:true,classic:true,deep:true', jn);
ok('[journey] The palace\'s three lives in the axis\'s order (c. 1500, the 1580s, 1755), Quick within 40 s, Calm a still a stop; the wall\'s journeys pass the build\'s check; a stop out of order is flagged', jn.lives === 'y1500,y1580,quake' && jn.q <= 40 && jn.calm === 3 && jn.probs === 0 && jn.bad.some(x => /out of the axis's order/.test(x)), jn);

// ---------- [day] ----------
const dy = J(`[dayShowV(90,0),dayShowV(90,37.8),dayShowV(90,66.6),dayShowV(90,90),dayShowV(90,20),dayShowV(45,45,{len:"quick"}),dayShowV(90,50,{still:true}),D.wall.moments.filter(function(m){return m.id==="day1700"})[0].stills.map(function(s){return s.hour}).join()]`);
ok('[day] A day in 1700: dawn at its start, the morning by noon (42 %), dusk (74 %), night at its end; between, a glide; Quick ends at dusk; Calm holds a stop; its stills at dawn, morning, dusk, night', dy[0] === 0 && dy[1] === 1 && dy[2] === 2 && dy[3] === 3 && dy[4] > 0 && dy[4] < 1 && dy[5] === 2 && dy[6] === 1 && dy[7] === 'dawn,morning,dusk,night', dy);

// ---------- [session] ----------
const ss = J(`(function(){var a=sessionClean({kind:"event",phone:"phone1",what:"find",id:"patch:today",name:"Ana",text:"hello there"}),b=sessionClean({kind:"chat",phone:"phone1",text:"hi"}),c=sessionClean({kind:"state",phone:"phone1",years:5,route:{id:"r",order:["a","b"],at:1,phase:"stop",who:"Ana"}}),
  f1=sessionFind({},"x","phone1"),f2=sessionFind(f1.finds,"x","phone1"),f3=sessionFind(f2.finds,"x","phone2"),j=sessionJoinRest({order:["p1","p2","p3","p4","p5"],at:3},["p2"]),j0=sessionJoinRest({order:["p1","p2"],at:0},[]);
  return{a:a,b:b,c:c,f:[f1.ticked,f2.ticked,f3.ticked,f3.n],j:j,j0:j0}})()`);
ok('[session] a message keeps only its kind\'s fields: a name and a chat line never leave the phone; an unknown kind is dropped; the route keeps only its state', !('name' in ss.a) && !('text' in ss.a) && ss.a.id === 'patch:today' && ss.b === null && !('who' in ss.c.route) && ss.c.years === 5, ss);
ok('[session] a find ticks once per phone (the second tick from the same phone nothing), and on both phones; the late joiner at stop 4 is offered the two it missed of the first three, about 2 min', ss.f.join() === 'true,false,true,2' && ss.j.at === 4 && ss.j.missed.join() === 'p1,p3' && ss.j.min === 2 && ss.j.offer && !ss.j0.offer, ss);
const gp = J(`(function(){var R=function(r){return{depicts:r==="a"?"1890":r==="b"?"c. 1662":r==="c"?"today":null,kind:"picture"}};return{g:galleryByDate(["a","b","n","c"],R),y:galleryYears(["a","b","n","c"],R),p:pairRounds([{id:"cast",y:1147},{id:"gate",y:1520},{id:"tower",y:1580},{id:"pal",y:1505},{id:"ch",y:1600},{id:"sq",y:1758}],3)}})()`);
ok('[session] the Gallery by date (c. 1662, 1890, today, then the undated one) with its year band; Fun\'s pairs from two eras each, the older the answer, never always on one side', gp.g.join() === 'b,a,c,n' && gp.y.join() === '1637,1890,today' && gp.p.length === 3 && gp.p.every(r => r.older === r.a || r.older === r.b) && gp.p[0].older === gp.p[0].a && gp.p[1].older === gp.p[1].b, gp);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
