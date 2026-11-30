// test14n (Node, about 1 s): node tests/test14n.js -> PASS/FAIL per check. Round Time 80 % (calls 178, 184, 193; study _4.8 A2-A5, L1, W4,
// C1, C4, J3, J4): the pure rules of world/time-plan.js run as the page runs them (one context: test14j's files and world/story-plan.js), on
// the Lab wall's real axes, places, uses, looks and stories.
// [zoom]   the zoom's hours (09:30, 09:40, 10:20, noon, 09:00 the next day), the hour between two stops by the blend, the clock's hands
//          at 09:40; a zoom tag fits only at its own stops while its zoom is open; the morning's telling (J3) has its five hours and no
//          problems;
// [day]    the Day axis's looks (dawn, morning as painted, dusk, night) and the blend between two; Night's floor: no pixel of the painting
//          ever below its darkest blue (the cobalt stays on it), Dawn and Dusk never darker; the glide under 3 light changes a second at
//          every distance, Calm slower, Reduce Motion a cut;
// [sun]    sunPhase at Lisbon: 28 November 07:20 UTC dawn, 12:00 day, 17:10 dusk, 22:00 night; 21 June 20:50 night; the phase's stop;
// [offers] the real hour offers dusk or night once, never the stop the wall is at; 1 November offers the quake to Expert, never to Fun;
// [card]   an event's stop (c. 1500, the 1580s, 1755, 1758; 1875 none); the palace's life line (built 1500, lost 1755, today);
// [step]   a step's Go to a time is a stop of the Years axis (stop:y1580 or y1580; an unknown one none);
// [when]   a list of tags fits when every one fits: the lanterns (until 1755, at dusk or night) wait at home and play at 1700's night,
//          not today's; the carriage until 1755; a use resting out of its When counts alone (the wall's budget).
// MUTATE=1 (or a list: zoom, day, sun, offers, card, when): the zoom's hours ignored; Night without its floor and the glide at any
//   speed; the sun's hour angle reversed; the offer at every hour; the stops matched by any year; every tag fitting. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['zoom', 'day', 'sun', 'offers', 'card', 'when'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {}, ui: { m: { poi: 'painting' } }, L(o) { return o && o.en !== undefined ? o.en : String(o || '') },
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js'].forEach(f => load(f));
load('world/time-plan.js', s => {
  s = mut('zoom', s, 'return b&&b.h!=null?Math.round((a.h+(b.h-a.h)*za.k)*1000)/1000:a.h}', 'return 9}', 'the zoom\'s hours ignored');
  s = mut('day', s, 'if(look.floor)out=out.map(', 'if(false)out=out.map(', 'Night without its floor');
  s = mut('day', s, 'var DAY_RULES={stop_s:0.45,min_s:0.6,', 'var DAY_RULES={stop_s:0.1,min_s:0.1,', 'the glide at any speed');
  s = mut('sun', s, 'morning:ha<0,phase:el>=R.day_deg?"day":el<R.night_deg?"night":ha<0?"dawn":"dusk"}', 'morning:ha>0,phase:el>=R.day_deg?"day":el<R.night_deg?"night":ha>0?"dawn":"dusk"}', 'the sun\'s hour angle reversed');
  s = mut('offers', s, 'if(said||TIME_OFFERS.real.indexOf(st)<0)return null;', 'if(said)return null;', 'the offer at every hour');
  s = mut('card', s, 'if(gap<=TIME_RULES.near&&dy<bd)', 'if(dy<bd)', 'the stops matched by any year');
  s = mut('when', s, 'function whenFits(tag,TS){', 'function whenFits(tag,TS){return true;', 'every tag fitting');
  return s });
load('world/geo-osm-lab.js'); load('world/geo-plan.js'); load('world/story-plan.js');
// round Time, part 3: the morning's journey (J3) lives in world/time-play-plan.js (a stale expectation updated: its home moved)
load('world/time-play-plan.js');
const R = src => vm.runInContext(src, cx), J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));
R('timeState()');

// ---------- [zoom] ----------
const hours = J('hlOf("hl_quake").zoom.stops.map(function(s){return s.h})'), mid = R('zoomHour(hlOf("hl_quake"),0.5)'), h1 = R('zoomHour(hlOf("hl_quake"),1)'), hands = J('clockHands(9+40/60)');
ok('[zoom] the zoom\'s hours: 09:30, 09:40, 10:20, noon and 09:00 the next day; half way from 09:30 to 09:40 is 09:35; the clock\'s hands at 09:40: the hour hand at 290°, the minute hand at 240°',
  hours.join() === '9.5,9.667,10.333,12,33' && Math.abs(mid - 9.583) < 0.002 && h1 === 9.667 && hands.h === 290 && Math.abs(hands.m - 240) < 0.2, { hours, mid, h1, hands });
const zt = J('(function(){var tag={zoom:"hl_quake",stops:["z_morning"]},o=[];o.push(whenFits(tag,{years:4,day:1,zoom:null}));o.push(whenFits(tag,{years:4,day:1,zoom:{id:"hl_quake",v:0}}));o.push(whenFits(tag,{years:4,day:1,zoom:{id:"hl_quake",v:1}}));return o})()');
ok('[zoom] a zoom tag fits only while its zoom is open at one of its stops (closed no, 09:30 yes, 09:40 no)', zt.join() === 'false,true,false', zt);
// round Time, part 3 (item 214's brief, J3): the morning's telling became a 6.3 journey over the zoom ("journey:morning_1755"), its beats
// the zoom's hours, its end the quiet and the rebuilding line; the highlight keeps no telling (a stale expectation updated)
const tell = J('(function(){var s=storyOf("journey:morning_1755"),p=storyPlan(s,{len:"classic",aud:"expert",lang:"en"});return{home:s&&s.home,kind:s&&s.kind,beats:s?s.beats.map(function(b){return storyBeatWhen(b,s).zoom.stop}):[],n:p.beats.length,quick:storyPlan(s,{len:"quick",aud:"expert",lang:"en"}).beats.length,problems:storyProblems([s]),listed:storyList().some(function(x){return x&&x.id==="journey:morning_1755"}),old:storyOf("zoom:hl_quake")}})()');
ok('[zoom] J3: the morning is a History journey of the zoom (6.3), its beats the zoom\'s five hours in order, Quick shorter, no problems, never in the stories\' list (reached from its zoom only); no "zoom:" story left',
  tell.home === 'journey' && tell.kind === 'history' && tell.beats.join() === 'z_morning,z_shock,z_wave,z_fire,z_after' && tell.n === 5 && tell.quick < 5 && tell.problems.length === 0 && !tell.listed && tell.old === null, tell);

// ---------- [day] ----------
const day = J('(function(){var A=axisOf("day");return{stops:A.stops.map(function(s){return s.id+":"+(s.look||"")}),home:A.home,b:dayBlend(2.5),m:dayBlend(1)}})()');
ok('[day] the Day axis: dawn (its look), morning (as painted, home), dusk, night; half way from dusk to night both looks at 0.5; at the morning none at any strength',
  day.stops.join() === 'dawn:tod_dawn,morning:,dusk:tod_dusk,night:tod_night' && day.home === 'morning' && day.b.a.id === 'tod_dusk' && day.b.b.id === 'tod_night' && day.b.ka === 0.5 && day.b.kb === 0.5 && !day.m.a && (!day.m.b || day.m.kb === 0), day);
const px = J('(function(){var n=dayLookOf("tod_night"),f=n.floor,c=[],bad=[];for(var r=0;r<=255;r+=17)for(var g=0;g<=255;g+=17)for(var b=0;b<=255;b+=17){var q=dayPixel([r,g,b],n,1);if(q[0]<Math.min(r,f[0])||q[1]<Math.min(g,f[1])||q[2]<Math.min(b,f[2]))bad.push([r,g,b,q])}' +
  'var cob=dayPixel([30,55,130],n,1),white=dayPixel([255,255,255],n,1),dn=["tod_dawn","tod_dusk"].map(function(id){var l=dayLookOf(id),w=0;for(var v=0;v<=255;v+=15){var q=dayPixel([v,v,v],l,1);if(q[0]<v||q[1]<v||q[2]<v)w++}return w});return{bad:bad.length,first:bad[0],cob:cob,floor:f,white:white,darker:dn}})()');
ok('[day] Night\'s floor: no pixel below the painting\'s darkest blue (or below itself where it was darker), the cobalt sits on the floor, the tin white a night blue; Dawn and Dusk never darker',
  px.bad === 0 && px.cob.join() === px.floor.join() && px.white[2] > px.white[0] && px.white[0] < 140 && px.darker.join() === '0,0', px);
const gl = J('(function(){var o=[];for(var a=0;a<=3;a++)for(var b=0;b<=3;b++)if(a!==b)o.push(dayGlidePlan(a,b,{}).hz);return{max:Math.max.apply(null,o),calm:dayGlidePlan(0,3,{calm:true}).dur_s,full:dayGlidePlan(0,3,{}).dur_s,rm:dayGlidePlan(0,3,{reduce:true})}})()');
ok('[day] a glide on the dial: under 3 light changes a second at every distance; Calm slower; Reduce Motion a cut (one change, no glide)',
  gl.max < 3 && gl.calm > gl.full && gl.rm.dur_s === 0 && gl.rm.changes === 1, gl);

// ---------- [sun] ----------
const sun = J('(function(){var L0=SUN_RULES.lisbon,f=function(t){return sunPhase(new Date(t),L0[0],L0[1]).phase};return[f("2026-11-28T07:20:00Z"),f("2026-11-28T12:00:00Z"),f("2026-11-28T17:10:00Z"),f("2026-11-28T22:00:00Z"),f("2026-06-21T20:50:00Z"),f("2026-06-21T12:00:00Z")]})()');
ok('[sun] Lisbon\'s sun: 28 November 07:20 UTC dawn, noon day, 17:10 dusk, 22:00 night; 21 June 20:50 night, noon day; each phase its Day stop',
  sun.join() === 'dawn,day,dusk,night,night,day' && R('dayStopOfPhase("day")') === 'morning' && R('dayStopOfPhase("night")') === 'night', sun);

// ---------- [offers] ----------
const of = J('[realHourOffer("dusk",1,false),realHourOffer("night",1,false),realHourOffer("day",1,false),realHourOffer("dawn",1,false),realHourOffer("dusk",2,false),realHourOffer("dusk",1,true),(dateOfferOf("11-01","expert")||{}).stop,dateOfferOf("11-01","fun"),dateOfferOf("11-02","expert")]');
ok('[offers] the real hour offers dusk and night (never day or dawn, never the stop the wall is at, once); 1 November offers the quake to Expert, never to Fun, only that day',
  JSON.stringify(of) === JSON.stringify(['dusk', 'night', null, null, null, null, 'quake', null, null]), of);

// ---------- [card] ----------
const st = J('["c. 1500","1580s","1755","1758","1875","today"].map(timeStopOfDate)'), life = J('placeLifeLine(placeById("ribeira_palace"))');
ok('[card] an event\'s stop: c. 1500, the 1580s, 1755, 1758, today; 1875 none (the markers only)', st.join() === 'y1500,y1580,quake,rebuild,,today', st);
ok('[card] the palace\'s life line: built (its first Built year), lost 1755, today (its state)', life.length === 3 && life[0].k === 'built' && life[1].k === 'fall' && life[1].y === 1755 && life[2].k === 'today' && !!life[2].state, life);

// ---------- [step] ----------
const sp = J('[stepTimeOf({onWallTime:"stop:y1580"}),stepTimeOf({onWallTime:"y1580"}),stepTimeOf({onWallTime:"y9999"}),stepTimeOf({}),stepTimeOf({ref:"r:r2"},{"r:r2":"y1500"}),stepTimeOf({ref:"r:r9"},{"r:r2":"y1500"})]');
ok('[step] a step\'s Go to a time is a stop of the Years axis (stop:y1580 or y1580, or its tour\'s by its ref: r2 c. 1500); an unknown stop or none, nothing', sp.join() === 'y1580,y1580,,,y1500,', sp);

// ---------- [when] ----------
const wh = J('(function(){var u=D.wall.onWall.filter(function(x){return x.id==="ow_lanterns"})[0],c=D.wall.onWall.filter(function(x){return x.id==="ow4"})[0],ny=stopIndex("day","night"),ty=stopIndex("years","today"),hy=axisHome("years");' +
  'return{home:whenFits(u.when,{years:hy,day:1,zoom:null}),night1700:whenFits(u.when,{years:hy,day:ny,zoom:null}),nightToday:whenFits(u.when,{years:ty,day:ny,zoom:null}),cHome:whenFits(c.when,{years:hy,day:1}),cToday:whenFits(c.when,{years:ty,day:1}),restHome:whenFitsHome(u.when),alone:effectAlone(u,effectLook(u.look)),carriageAlone:effectAlone(c,effectLook(c.look))}})()');
ok('[when] the lanterns (until 1755, at dusk or night): wait at home, play at 1700\'s night, wait at today\'s night; the carriage until 1755; the lanterns resting out of their When count alone, the carriage in the wall\'s budget',
  wh.home === false && wh.night1700 === true && wh.nightToday === false && wh.cHome === true && wh.cToday === false && wh.restHome === false && wh.alone === true && wh.carriageAlone === false, wh);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
