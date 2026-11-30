// test14f (Node, about 1 s): node tests/test14f.js -> PASS/FAIL per check. Round B1 (calls 178, 181; study _4.8 §5): the wall's time,
// the pure rules of world/time-plan.js run as the page runs them (one context: core/state.js, core/effects.js, core/media.js, core/content.js,
// world/places.js, world/wall-moments.js, world/moment-plan.js, world/time-plan.js), on the Lab wall's real axes, places, records and cards.
// [at]        timeAt and timeYear on the Years axis's stops: a stop alone, the blend half way, its year between two stops' years; clamped;
// [visible]   axisStops: Fun the four stops of importance 1 (1147, c. 1700, the quake, today: call 184 a); Expert at a Quick visit 1-2; Expert every stop;
// [parse]     the one date parser: "c. 1500" 1475-1525, "1580s" 1580-1589, "1495-1505" a span, "today" this year and now, no year null;
// [place]     placeAt: before its first Built year it waits; built, it stands; at 1755 a struck place shows its condition; after its Lost
//             year (its own, else the scene's year for a place whose Today is Gone) it is gone; no Built year, it stands at every year;
// [proposals] the Automatic proposals: the places' Built years and the pictures' Depicts the axis lacks (1300, 1590, 1662), never a date
//             inside a stop's span or within 5 years of it (1520 is c. 1500's), never a hidden one; Accept puts the stop in time order;
// [problems]  timeProblems: the real wall clean; a stop out of time order, an act not on the axis, the acts out of the axis's order each
//             a problem (the fixed order of P10.9's actsProblems is gone);
// [depicts]   depictsOf: proposed from the caption, the name or the credit (the ruins 1757, from its name), a record's own (the photo,
//             2025); the label check: a Before and After whose After is labelled Today and depicts 1757 is a problem, today's photo none;
// [clock]     one clock: setTime without by is refused (it throws); with by it moves the axis, says who, emits timeChanged once; the same
//             value emits nothing; timeHome and timeAway;
// [when]      whenFits: the palace in depth's When (until 1755) fits at c. 1700 and not today; a stops tag fits only at its stops.
// MUTATE=1 (or a list: at, visible, parse, place, proposals, problems, depicts, clock, when): the blend snapping to stops; Fun seeing
//   every stop; "c. 1500" one year; no waiting before Built; proposals ignoring the stops and the hidden; the axis order unchecked; the
//   Today label unchecked; a move with no by accepted; every When fitting. Each turns its checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['at', 'visible', 'parse', 'place', 'proposals', 'problems', 'depicts', 'clock', 'when'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const events = [];
const cx = { console, on() {}, emit(n, v) { events.push([n, v]) }, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {},
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js'].forEach(f => load(f));
load('world/time-plan.js', s => {
  s = mut('at', s, 'k:Math.round((x-i)*1000)/1000}', 'k:Math.round(x-i)}', 'the blend snapping to the stops');
  s = mut('visible', s, 'max=ctx.aud==="fun"?R.fun:', 'max=ctx.aud==="fun"?R.all:', 'Fun sees every stop');
  s = mut('parse', s, 'return{lo:y-TIME_RULES.approx,hi:y+TIME_RULES.approx,y:y,approx:true}', 'return{lo:y,hi:y,y:y,approx:true}', '"c. 1500" one year');
  s = mut('place', s, 'if(built!=null&&year<built)st="before";else ', '', 'no waiting before Built');
  s = mut('proposals', s, 'if(seen[id]||hid.indexOf(id)>=0||near(d.y))return;', 'if(seen[id])return;', 'proposals ignore the stops and the hidden');
  s = mut('problems', s, 'if(Y&&actStops(sc).join()!==keys.join())out.push(', 'if(false)out.push(', 'the axis order unchecked');
  s = mut('depicts', s, 'else if(!d.span.now&&d.span.hi<TIME_RULES.today_from)', 'else if(false)', 'the Today label unchecked');
  s = mut('clock', s, 'if(TIME_RULES.by.indexOf(by)<0)throw new Error(', 'if(false)throw new Error(', 'a move with no by accepted');
  s = mut('when', s, 'return(!f||y>=f.lo)&&(!t||y<=t.hi)}', 'return true}', 'every When fits');
  return s });
const run = src => vm.runInContext(src, cx), J = src => JSON.parse(JSON.stringify(run(src)));
const idx = id => run('stopIndex("years","' + id + '")');

// ---------- [at] ----------
const stops = J('axisOf("years").stops.map(function(s){return s.id})');
ok('[at] the Years axis: 1147, c. 1500, 1580s, c. 1700 (home), 1755, 1758, today, in time order', stops.join() === 'y1147,y1500,y1580,c1700,quake,rebuild,today' && run('axisOf("years").home') === 'c1700' && run('axisHome("years")') === 3, stops);
const a0 = J('timeAt("years",3)'), a1 = J('timeAt("years",3.5)'), a2 = J('timeAt("years",99)');
ok('[at] timeAt: c. 1700 alone at its stop; half way to 1755 a blend of 0.5; clamped at today', a0.a === 'c1700' && a0.k === 0 && a1.a === 'c1700' && a1.b === 'quake' && a1.k === 0.5 && a2.b === 'today' && a2.k === 1, [a0, a1, a2]);
ok('[at] timeYear: 1147 at the first stop, 1727.5 half way from c. 1700 to 1755, 1758 at the rebuilding; timeStop the nearest', run('timeYear("years",0)') === 1147 && run('timeYear("years",3.5)') === 1727.5 && run('timeYear("years",5)') === 1758 && run('timeStop("years",4.6)') === 5,
  [run('timeYear("years",0)'), run('timeYear("years",3.5)'), run('timeYear("years",5)')]);

// ---------- [visible] ----------
const vis = c => J('axisStops("years",' + JSON.stringify(c) + ').map(function(s){return s.id})').join();
ok('[visible] Fun sees the four stops of importance 1: 1147, c. 1700, the quake, today', vis({ aud: 'fun', len: 'classic' }) === 'y1147,c1700,quake,today', vis({ aud: 'fun' }));
ok('[visible] Expert sees every stop; at a Quick visit importance 1-2 (every stop of this wall: none is 3)', vis({ aud: 'expert', len: 'classic' }) === stops.join() && vis({ aud: 'expert', len: 'quick' }) === 'y1147,y1500,y1580,c1700,quake,rebuild,today', [vis({ aud: 'expert' }), vis({ aud: 'expert', len: 'quick' })]);

// ---------- [parse] ----------
const pd = d => J('parseDate(' + JSON.stringify(d) + ')');
ok('[parse] "c. 1500" 1475-1525 (approx), "1580s" 1580-1589, "1755" itself, "1495-1505" a span', pd('c. 1500').lo === 1475 && pd('c. 1500').hi === 1525 && pd('c. 1500').approx && pd('1580s').lo === 1580 && pd('1580s').hi === 1589 && pd('1755').lo === 1755 && pd('1755').hi === 1755 && pd('1495-1505').lo === 1495 && pd('1495-1505').hi === 1505,
  [pd('c. 1500'), pd('1580s'), pd('1495-1505')]);
ok('[parse] "today" (and Hoje) is this year and now; no year, null', pd('today').now === true && pd('today').y === new Date().getFullYear() && pd('Hoje').now === true && pd('soon') === null, [pd('today'), pd('soon')]);

// ---------- [place] ----------
const pa = (id, y) => J('placeAt(placeById("' + id + '"),' + y + ')').state;
ok('[place] before its first Built year a place waits (the Domed church, built 1700, at 1600); built, it stands (at 1700)', pa('domed_church', 1600) === 'before' && pa('domed_church', 1700) === 'standing' && pa('castle_hill', 1147) === 'standing' && pa('ribeira_palace', 1147) === 'before',
  [pa('domed_church', 1600), pa('domed_church', 1700), pa('castle_hill', 1147), pa('ribeira_palace', 1147)]);
ok('[place] the palace (Today: Gone): struck at 1755 (its condition), gone after (its Lost year proposed: the scene\'s, 1755); a place with no Built year stands in 1100',
  pa('ribeira_palace', 1755) === 'struck' && pa('ribeira_palace', 1758) === 'gone' && J('placeLost(placeById("ribeira_palace"))').proposed === true && pa('arcaded_house', 1100) === 'standing' && pa('hilltop_convent', 1758) === 'standing',
  [pa('ribeira_palace', 1755), pa('ribeira_palace', 1758), pa('arcaded_house', 1100)]);
ok('[place] its own Lost year wins: Lost 1760 keeps the palace struck in 1758 and gone in 1761', run('(function(){var p=placeById("ribeira_palace");p.lostIn=1760;var a=placeAt(p,1758).state,b=placeAt(p,1761).state;delete p.lostIn;return a+","+b})()') === 'struck,gone');

// ---------- [proposals] ----------
const props = J('timeProposals("years",{places:D.wall.pois,media:D.media}).map(function(p){return p.id+"|"+p.from})');
ok('[proposals] from the places\' Built years and the pictures: 1300 (the convent), 1590 (the Twin-tower church), 1650 (the Tinoco plan), 1662 (the painting); 1520 is c. 1500\'s, 1687 c. 1700\'s', props.join() === 'p1300|built,p1590|built,p1650|media,p1662|media', props);
const hid = J('(function(){D.wall.time.hidden.push("p1590");var r=timeProposals("years",{places:D.wall.pois,media:D.media}).map(function(p){return p.id});D.wall.time.hidden.pop();return r})()');
ok('[proposals] a hidden proposal stays out', hid.join() === 'p1300,p1650,p1662', hid);
const acc = J('(function(){var A=axisOf("years"),k=JSON.stringify(A.stops),p=timeProposals("years",{places:D.wall.pois,media:D.media}).filter(function(x){return x.id==="p1590"})[0];timeAccept(A,p);var ids=A.stops.map(function(s){return s.id}),left=timeProposals("years",{places:D.wall.pois,media:D.media}).map(function(x){return x.id});A.stops=JSON.parse(k);return{ids:ids,left:left}})()');
ok('[proposals] Accept puts 1590 in time order (after the 1580s, before c. 1700) and it is no longer proposed', acc.ids.join() === 'y1147,y1500,y1580,y1590,c1700,quake,rebuild,today' && acc.left.indexOf('p1590') < 0, acc);

// ---------- [problems] ----------
const cards = 'cards:[{where:"the card of the Ribeira Palace",blocks:D.poi.card}].concat(Object.keys(POINTS).filter(function(k){return POINTS[k].card}).map(function(k){return{where:"the card of "+POINTS[k].label,blocks:POINTS[k].card}}))';
const tp = extra => J('(function(){' + (extra || '') + ';return timeProblems({scenes:D.wall.scenes,qlen:scenePlan(D.wall.scenes[0],{aud:"expert",len:"quick",tier:2}).len_s,' + cards + ',media:D.media})})()');
const p0 = tp();
ok('[problems] the real wall\'s time is clean (its axes, the scene\'s acts on the Years axis, every Today label)', p0.length === 0, p0);
const keep = 'var A=axisOf("years"),k=JSON.stringify(A.stops),sc=D.wall.scenes[0],ka=JSON.stringify(sc.acts)';
const pOrder = J('(function(){' + keep + ';A.stops[0].date="1800";var r=timeProblems({scenes:[]});A.stops=JSON.parse(k);return r})()');
const pOff = J('(function(){' + keep + ';sc.acts[2].key="y1760";var r=timeProblems({scenes:D.wall.scenes});sc.acts=JSON.parse(ka);return r})()');
const pSwap = J('(function(){' + keep + ';var t=sc.acts[2];sc.acts[2]=sc.acts[3];sc.acts[3]=t;var r=timeProblems({scenes:D.wall.scenes});sc.acts=JSON.parse(ka);return r})()');
ok('[problems] a stop out of time order, an act that is no stop, the acts out of the axis\'s order: each a problem', pOrder.some(x => /out of time order/.test(x)) && pOff.some(x => /not a stop of the Years axis/.test(x)) && pSwap.some(x => /not in the Years axis's order/.test(x)), { pOrder, pOff, pSwap });

// ---------- [depicts] ----------
const dp = id => J('depictsOf(mediaRec("media:' + id + '"))');
ok('[depicts] proposed from its name (the ruins, 1757), its caption (the painting, 1662); a record\'s own (the photo from the Tagus, 2025)', dp('paco_gallery_2').date === '1757' && dp('paco_gallery_2').proposed && dp('paco_hero').date === '1662' && dp('h7_act4_today').date === '2025' && !dp('h7_act4_today').proposed,
  [dp('paco_gallery_2'), dp('paco_hero'), dp('h7_act4_today')]);
const lab = after => J('timeLabelProblems([{where:"the card",blocks:[{id:"b_ba",kind:"before_after",c:{after:"media:' + after + '",alabel:T("Today","Hoje")}}]}],D.media)');
ok('[depicts] the label check: an After labelled Today that depicts 1757 is a problem; today\'s photo is none', lab('paco_gallery_2').length === 1 && /1757/.test(lab('paco_gallery_2')[0]) && lab('h7_act4_today').length === 0, [lab('paco_gallery_2'), lab('h7_act4_today')]);

// ---------- [clock] ----------
let threw = false; try { run('setTime("years",1)') } catch (e) { threw = /who moves/.test(e.message) }
const c0 = J('(function(){G.time=null;var a=timeState().years;return a})()'); events.length = 0;
const moved = run('setTime("years",5,"visitor")'), ev1 = events.filter(e => e[0] === 'timeChanged').length, same = run('setTime("years",5,"visitor")'), ev2 = events.filter(e => e[0] === 'timeChanged').length;
const st1 = J('({v:G.time.years,by:G.time.by,away:timeAway()})'); run('timeHome("home")'); const st2 = J('({v:G.time.years,by:G.time.by,away:timeAway()})');
ok('[clock] a move with no by is refused (it throws): no surface moves the wall\'s time unnamed', threw === true, { threw });
ok('[clock] the state starts at home (c. 1700); setTime moves it, says who (the visitor), emits timeChanged once; the same value emits nothing; timeHome takes it back',
  c0 === 3 && moved === true && ev1 === 1 && same === false && ev2 === 1 && st1.v === 5 && st1.by === 'visitor' && st1.away && st2.v === 3 && st2.by === 'home' && !st2.away, { c0, moved, ev1, same, ev2, st1, st2 });

// ---------- [when] ----------
const rp4 = J('placeById("ribeira_palace").world.onWall.filter(function(u){return u.id==="rp4"})[0]');
const fits = v => run('whenFits(' + JSON.stringify(rp4.when) + ',{years:' + v + '})');
ok('[when] the palace in depth (cue Time and date, until 1755): fits at c. 1700 and at 1755, not at 1758 or today', rp4.cue === 'time' && fits(3) === true && fits(4) === true && fits(5) === false && fits(6) === false, { rp4, f: [fits(3), fits(4), fits(5), fits(6)] });
ok('[when] a stops tag fits only at its stops (the quake), and no tag always fits', run('whenFits({axis:"years",stops:["quake"]},{years:4})') === true && run('whenFits({axis:"years",stops:["quake"]},{years:3})') === false && run('whenFits(null,{years:0})') === true);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
