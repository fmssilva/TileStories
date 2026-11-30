// test14h (Node, about 2 s): node tests/test14h.js -> PASS/FAIL per check. Round B2 (calls 178, 184; study _4.10 §5.1, §5.3, §5.6): the
// wall in the world and the time's sweep, the pure rules of world/geo-plan.js and world/time-plan.js run as the page runs them (one context:
// core/state.js, core/effects.js, core/media.js, core/content.js, world/places.js, world/time-plan.js, world/geo-osm-lab.js, world/geo-plan.js),
// on the Lab wall's real georeference, places, records and looks.
// [fit]      a synthetic wall made from a known strip camera (the Lab's river axis, terrain and plane; points spread along and up the hill):
//            the fit recovers the along-river line and the camera's four numbers within 1 %, every point's error under a metre;
// [worst]    a point moved 40 units on the wall raises the worst, and the worst is that point;
// [fold]     two neighbouring points crossed on the wall make a fold, named by those two;
// [streets]  on the synthetic wall a street's baked points land on the camera's own projection within half a unit; on the demo wall every
//            baked street point inside the plane comes back through wallToGeo within the fit's median (the two directions agree);
// [credit]   the three baked map records and the 14 static maps (round 80 % · The map): kind map, made by geo from open sources, credited in every language, ODbL, the source's url;
// [google]   Google is refused as a bake source (geoBakeSource throws), and the build's check names a map record or a point that reads it;
// [when]     every Map layer look's When is Today: it fits at today and not as painted;
// [api]      geoToWall / wallToGeo on the demo wall: the door of São Paulo lands on its mark and comes back within the fit's error; the
//            site to São Paulo 3.4 km; each place's today (one reader) and its spot; an older config's Today string migrates to the record;
// [sweep]    timeSweep: from c. 1700 back to 1147 each Built year on its own beat, newest first (1700, 1590, 1520, 1500, 1300), times rising;
//            forward the reverse; Calm slower; Reduce Motion steps; no year between: one glide; Reduce Motion with none: a cut;
// [along]    (80 → 100 % · The map, part 3) a synthetic wall of three sections, each its own scale along the river (0.6, 0.75, 0.68 units a
//            metre, joined): the fit recovers each stretch's slope within 2 % and every point under a metre; one straight line misses;
// [panel22]  the 22 m panel's piecewise scale: a synthetic 8360-unit panel of ten sections along a 12 km river, each its own scale (0.45 to
//            0.9): every stretch's slope within 2 %, never backwards, every point under 2 m, geoAlongS and geoAlongX inverse to 0.01;
// [blend]    the camera's section blending on the Lab section split in two (0-320, 320-640): the eye glides (no jump at the join, the mix
//            linear between the two middles, each section's own at its middle), the demo points round-trip within a unit, the median
//            within 40 % of the one-section fit's;
// [zoom]     the quake's highlight on the Years axis (its span on the quake's stop), its zoom's five stops each with a still; setZoom
//            refuses a move with no by; the build's check names a zoom with fewer than two stops; Fun's four ticks (1147 among them).
// MUTATE=1 (or a list: fit, worst, fold, streets, credit, google, when, sweep, zoom, along, blend; along also turns [panel22] red): the camera's height never fitted; the errors zeroed; no
//   fold check; latitude and longitude swapped in the bake; the credit unchecked; Google accepted; the layers' When ignored; the sweep's
//   events in the wrong order; the zoom's checks off; the sections' joins ignored (one line); the camera never blended. Each turns its
//   checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['fit', 'worst', 'fold', 'streets', 'credit', 'google', 'when', 'sweep', 'zoom', 'along', 'blend'] : process.env.MUTATE.split(',')) : [];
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
  s = mut('sweep', s, 'sort(function(a,b){return fwd?a-b:b-a})', 'sort(function(a,b){return fwd?b-a:a-b})', 'the sweep\'s events in the wrong order');
  s = mut('zoom', s, 'if(Z.stops.length<2)out.push(', 'if(false)out.push(', 'the zoom\'s checks off');
  return s });
load('world/geo-osm-lab.js');
load('world/geo-plan.js', s => {
  s = mut('fit', s, 'cost=function(v){var h=v[0],off=v[1];', 'cost=function(v){var h=10,off=v[1];', 'the height of the camera never fitted');
  s = mut('worst', s, 'rx=q.x-q.m.x,ry=q.y-q.m.y,m=Math.hypot(rx*mx,ry*my);', 'rx=0,ry=0,m=0;', 'the errors zeroed');
  s = mut('fold', s, 'F.folds=geoFolds(F,pts,pl);', 'F.folds=[];', 'no fold check');
  s = mut('streets', s, 'var v=geoToWall(q[0],q[1],null,F);if(v&&v.inside)run.push(', 'var v=geoToWall(q[1],q[0],null,F);if(v&&v.inside)run.push(', 'latitude and longitude swapped in the bake');
  s = mut('credit', s, 'if(!r.credit||!r.credit.en||!r.credit.pt)out.push(', 'if(false)out.push(', 'the credit unchecked');
  s = mut('google', s, 'if(from.indexOf(r)>=0)throw new Error(', 'if(false)throw new Error(', 'Google accepted');
  s = mut('along', s, 'joins=secs.slice(1).map(function(sc){return sc.x0});', 'joins=[];', 'the sections\' joins ignored: one line');
  s = mut('blend', s, 'function geoCamAt(F,x){var C=F.cams;if(C.length===1)return C[0];', 'function geoCamAt(F,x){var C=F.cams;return C[0];', 'the camera never blended');
  return s });
if (MUT.includes('when')) vm.runInContext('effectWhen=function(){return null}', cx);
MUT.forEach(m => console.log('MUTATION: ' + m));
const J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));

// ---------- [fit] a synthetic wall from a known strip camera ----------
const syn = J(`(function(){var g=JSON.parse(JSON.stringify(D.wall.geo)),T0={a:-480,b:0.68,yh:180,f:4200,h:75,off:1300},pts=[];
  // points spread along the river (s 720-1650 m) and up the hill (d 80-1100 m), each at the terrain's height plus a building
  [[740,330,8],[820,900,30],[900,520,12],[980,1080,20],[1060,250,4],[1140,700,25],[1220,420,6],[1300,980,18],[1380,160,2],[1460,610,30],[1540,820,10],[1620,380,5]].forEach(function(q,i){
    var ll=geoFromSD(g,q[0],q[1]),z=geoTerrain(g,q[1])+q[2],x=T0.a+T0.b*q[0],y=T0.yh+T0.f*(T0.h-z)/(q[1]+T0.off);pts.push({id:"s"+i,what:T("s"+i,"s"+i),wall:{x:x,y:y},at:{lat:ll.lat,lon:ll.lon,z_m:z},from:"author",state:"confirmed",weight:1})});
  g.points=pts;g.warp={kind:"tps",lambda:0};var F=geoFit(g,D.wall.plane),c=F.cams[0],rel=function(a,b){return Math.abs(a-b)/Math.abs(b)};
  return{T0:T0,got:{a:F.along.a,b:F.along.b,yh:c.yh,f:c.f,h:c.h,off:c.off},err:{a:rel(F.along.a,T0.a),b:rel(F.along.b,T0.b),yh:rel(c.yh,T0.yh),f:rel(c.f,T0.f),h:rel(c.h,T0.h),off:rel(c.off,T0.off)},worst:F.worst,folds:F.folds,g:g}})()`);
ok('[fit] a synthetic wall from a known strip camera: the fit recovers the along-river line and the camera (yh, f, h, off) within 1 %, every point under a metre',
  Object.keys(syn.err).every(k => syn.err[k] < 0.01) && syn.worst.m < 1 && syn.folds.length === 0, { err: syn.err, got: syn.got, worst: syn.worst });

// ---------- [worst] a moved point ----------
const mv = J(`(function(){var g=JSON.parse(JSON.stringify(D.wall.geo)),F0=geoFit(g,D.wall.plane),p=g.points.filter(function(q){return q.id==="cp_dluis"})[0];p.wall.x+=40;var F1=geoFit(g,D.wall.plane);return{w0:F0.worst,w1:F1.worst,m0:F0.points.cp_dluis.m,m1:F1.points.cp_dluis.m}})()`);
ok('[worst] the Dom Luís I square moved 40 units on the wall: the worst rises and is that point', mv.w1.m > mv.w0.m && mv.w1.id === 'cp_dluis' && mv.m1 > mv.m0 + 20, mv);

// ---------- [fold] two crossed points ----------
const fd = J(`(function(){var g=JSON.parse(JSON.stringify(D.wall.geo)),a=g.points.filter(function(q){return q.id==="cp_catarina_view"})[0],b=g.points.filter(function(q){return q.id==="cp_dluis"})[0],t=a.wall;a.wall=b.wall;b.wall=t;
  var F=geoFit(g,D.wall.plane),F0=geoFit(D.wall.geo,D.wall.plane);return{folds:F.folds,f0:F0.folds,pr:geoProblems(g,[],[]).filter(function(x){return/fold/.test(x)})}})()`);
ok('[fold] the Santa Catarina lookout and the Dom Luís I square crossed on the wall make a fold named by those two (the real wall none)',
  fd.folds.length === 1 && fd.folds[0].slice().sort().join() === 'cp_catarina_view,cp_dluis' && fd.f0.length === 0 && fd.pr.length === 1, fd);

// ---------- [streets] ----------
const st = J(`(function(){var g=${JSON.stringify(syn.g)},F=geoFit(g,D.wall.plane),T0=${JSON.stringify(syn.T0)},worst=0,n=0;
  var keep=D.wall.geo;D.wall.geo=g;var B=geoBakeStreets(GEO_OSM_LAB,F);D.wall.geo=keep;
  // each baked point against the camera's own projection of the same street point (the fixture's, by its id)
  var by={};GEO_OSM_LAB.streets.forEach(function(w){by[w.id]=w});B.forEach(function(w){w.pts.forEach(function(q){var best=1e9;by[w.id].p.forEach(function(ll){var sd=geoSD(g,ll[0],ll[1]),z=geoTerrain(g,sd.d),x=T0.a+T0.b*sd.s,y=T0.yh+T0.f*(T0.h-z)/(sd.d+T0.off);best=Math.min(best,Math.hypot(x-q[0],y-q[1]))});worst=Math.max(worst,best);n++})});
  // the demo wall: every baked point inside the plane comes back on today's map within the fit's median
  var F2=geoNow(),B2=geoBakeStreets(GEO_OSM_LAB,F2),back=0,m2=0;B2.forEach(function(w){var src=by[w.id];w.pts.forEach(function(q){var ll=wallToGeo(q[0],q[1]),best=1e9;src.p.forEach(function(p){best=Math.min(best,geoDistance({lat:p[0],lon:p[1]},ll))});back=Math.max(back,best);m2++})});
  return{n:n,worst:worst,m2:m2,back:back,median:F2.median_m,stretches:B2.length}})()`);
ok('[streets] a street\'s baked points land on the camera\'s own projection within half a unit (synthetic); on the demo wall each comes back within the fit\'s median (' + st.median + ' m)',
  st.n > 100 && st.worst < 0.5 && st.m2 > 100 && st.back < st.median && st.stretches > 40, st);

// ---------- [credit] ----------
const cr = J(`D.media.filter(function(r){return r.kind==="map"}).map(function(r){return{id:r.id,how:r.make.how,from:r.make.from,cr:r.credit,lic:r.licence,url:r.source.url}})`);
const crP = J(`(function(){var m=JSON.parse(JSON.stringify(D.media.filter(function(r){return r.kind==="map"})));m[0].credit=T("","");return geoProblems(D.wall.geo,m,[]).filter(function(x){return/credit/.test(x)})})()`);
ok('[credit] the three baked map records (streets, shore, spots), and the 14 static maps of round 80 % · The map (the dark treasure map since The map, part 2): made by geo from open sources, credited "© OpenStreetMap contributors" in every language, ODbL; a record with no credit is a problem',
  cr.filter(r => /^geo_/.test(r.id)).map(r => r.id).join() === 'geo_streets,geo_shore,geo_spots' && cr.filter(r => /^map_/.test(r.id)).length === 14 && cr.every(r => r.how === 'geo' && /OpenStreetMap/.test(r.cr.en) && /OpenStreetMap/.test(r.cr.pt) && /ODbL/.test(r.lic) && /openstreetmap\.org/.test(r.url) && r.from.indexOf('google') < 0) && crP.length === 1, { cr, crP });

// ---------- [google] ----------
const gg = J(`(function(){var t=false;try{geoBakeSource({from:["osm","google"]})}catch(e){t=/never/.test(e.message)}
  var m=JSON.parse(JSON.stringify(D.media.filter(function(r){return r.kind==="map"})));m[1].make.from=["google"];var g=JSON.parse(JSON.stringify(D.wall.geo));g.points[0].from="google:places/x";
  return{t:t,pr:geoProblems(g,m,[]).filter(function(x){return/google/i.test(x)}),clean:geoProblems(D.wall.geo,D.media,effectLooks())}})()`);
ok('[google] Google is refused as a bake source (it throws); the build\'s check names a map record and a point that read it; the real wall clean', gg.t && gg.pr.length === 2 && gg.clean.length === 0, gg);

// ---------- [when] ----------
const wh = J(`(function(){var U=D.wall.onWall.filter(function(u){return/^ml_/.test(u.look)}),out={n:U.length,home:U.map(function(u){return whenFits(effectWhen(u))}),looks:D.effects.looks.filter(function(l){return l.kind==="map layer"}).map(function(l){return l.when})};
  setTime("years",stopIndex("years","today"),"map");out.today=U.map(function(u){return whenFits(effectWhen(u))});timeHome("home");return out})()`);
ok('[when] every Map layer look\'s When is Today: the five uses (round 80 % · The map: the city in 3D; 80 → 100 % · The map, part 3: Tinoco\'s plan) fit at today, none as painted', wh.n === 5 && wh.home.every(v => v === false) && wh.today.every(v => v === true) && wh.looks.every(w => w && w.axis === 'years' && w.stops.join() === 'today'), wh);

// ---------- [api] ----------
const api = J(`(function(){var F=geoNow(),p=D.wall.geo.points.filter(function(q){return q.id==="cp_saopaulo"})[0],w=geoToWall(p.at.lat,p.at.lon,p.at.z_m),b=wallToGeo(p.wall.x,p.wall.y),
  tw=placeById("twin_tower_church"),old={id:"x",today:"gone"},keep=D.wall.pois;D.wall.pois=[old];var n=placeTodayMigrate();D.wall.pois=keep;
  return{w:w,mark:p.wall,back:geoDistance(p.at,b),median:F.median_m,km:geoDistance(D.wall.geo.site,{lat:p.at.lat,lon:p.at.lon}),st:placeToday(tw),spot:placeTodaySpot(tw),n:n,old:old.today,
    none:placeTodaySpot(placeById("hilltop_convent")),fitRec:D.wall.geo.fit}})()`);
ok('[api] the door of São Paulo lands on its mark (under 2 units) and comes back within the fit\'s median; 3.4 km from the site; the Twin-tower church Gone with its spot; a Today string migrates to the record',
  Math.hypot(api.w.x - api.mark.x, api.w.y - api.mark.y) < 2 && api.back < api.median && Math.abs(api.km - 3400) < 100 && api.st === 'gone' && !!api.spot && api.n === 1 && api.old.state === 'gone' && api.old.at === null && api.none === null && api.fitRec && api.fitRec.median_m === api.median, api);

// ---------- [sweep] ----------
const sw = J(`(function(){var A=axisOf("years"),c=stopIndex(A,"c1700"),b=timeSweep(A,c,0,{places:D.wall.pois}),f=timeSweep(A,0,c,{places:D.wall.pois}),k=timeSweep(A,0,c,{places:D.wall.pois,calm:true}),r=timeSweep(A,c,0,{places:D.wall.pois,reduce:true}),
  n=timeSweep(A,stopIndex(A,"quake"),stopIndex(A,"rebuild"),{places:D.wall.pois}),nr=timeSweep(A,stopIndex(A,"quake"),stopIndex(A,"rebuild"),{places:D.wall.pois,reduce:true}),mono=true,last=c;
  for(var t=0;t<=b.dur_s;t+=0.02){var v=sweepAt(b,t);if(v>last+1e-9)mono=false;last=v}
  return{back:b.events.map(function(e){return e.y}),bt:b.events.map(function(e){return e.t}),fwd:f.events.map(function(e){return e.y}),dur:b.dur_s,calm:k.dur_s,eras:k.events.map(function(e){return e.ys.join("+")}),fdur:f.dur_s,steps:r.steps,rv:[sweepAt(r,0.25),sweepAt(r,0.36)],mono:mono,end:sweepAt(b,b.dur_s+1),
    none:{n:n.events.length,d:n.dur_s,k:n.knots.length},nr:nr.dur_s}})()`);
ok('[sweep] c. 1700 back to 1147: each Built year on its own beat, newest first (1700, 1590, 1520, 1500, 1300), times rising, the axis never turning back; forward the reverse; Calm slower, an era at a time (1300+1500, 1520, 1590+1700); Reduce Motion steps; none between: one glide (Reduce Motion: a cut)',
  sw.back.join() === '1700,1590,1520,1500,1300' && sw.bt.every((t, i) => i === 0 || t > sw.bt[i - 1]) && sw.fwd.join() === '1300,1500,1520,1590,1700' && sw.mono && sw.end === 0 && sw.calm > sw.fdur * 1.4 &&
  /* Calm: an era at a time (80 → 100 % · The wall and Time, _4.11 §8.2): the places between the same two stops on one beat */
  sw.eras.join() === '1300+1500,1520,1590+1700' &&
  sw.steps === true && sw.rv[0] === 3 && sw.rv[1] < 3 && sw.none.n === 0 && sw.none.k === 2 && sw.none.d >= 0.6 && sw.nr === 0, sw);

// ---------- [zoom] ----------
const zm = J(`(function(){var A=axisOf("years"),h=axisHighlights(A)[0],sp=hlSpanV(A,h),stills=h.zoom.stops.map(function(z){return z.still}),t=false;try{setZoom(h.id,1)}catch(e){t=true}
  var ok1=setZoom(h.id,1.5,"visitor"),za=zoomAt(h,timeState().zoom.v);setZoom(null,0,"home");
  var keep=JSON.stringify(D.wall.time);A.highlights[0].zoom.stops=A.highlights[0].zoom.stops.slice(0,1);var pr=timeProblems({}).filter(function(x){return/zoom/.test(x)});D.wall.time=JSON.parse(keep);
  return{id:h.id,sp:sp,quake:stopIndex(A,"quake"),stills:stills,t:t,ok1:ok1,za:za,pr:pr,clean:timeProblems({}).length,fun:axisStops("years",{aud:"fun"}).map(function(s){return s.id})}})()`);
ok('[zoom] the quake\'s highlight sits on the quake\'s stop; its zoom\'s five stops each a still; setZoom refuses no by; a zoom of one stop is a problem; Fun\'s four ticks',
  zm.id === 'hl_quake' && zm.sp.v0 === zm.quake && zm.sp.v1 === zm.quake && zm.stills.join() === 'before,cracks,river,ash,ash' && zm.t && zm.ok1 && zm.za.a === 'z_shock' && zm.za.b === 'z_wave' &&
  zm.pr.length === 1 && zm.clean === 0 && zm.fun.join() === 'y1147,c1700,quake,today', zm);

// ---------- [along] three sections, three scales ----------
const al = J(`(function(){var g=JSON.parse(JSON.stringify(D.wall.geo)),cam={yh:180,f:4200,h:75,off:1300},sl=[0.6,0.75,0.68],k0=[730,1030,1300],x0=-6,pts=[];
  // the true line: x0 at s 730, then each stretch its slope; the joins at the wall's thirds
  var X=function(s){var x=x0,a=k0[0];for(var i=0;i<3;i++){var e=i<2?k0[i+1]:1e9,t=Math.min(s,e);if(t>a)x+=sl[i]*(t-a);a=e}return x};
  for(var i=0;i<18;i++){var s=745+i*52,d=[200,700,400,1000,300,850][i%6],ll=geoFromSD(g,s,d),z=geoTerrain(g,d)+[6,20,4,12,10,2][i%6];pts.push({id:"a"+i,what:T("a"+i,"a"+i),wall:{x:X(s),y:cam.yh+cam.f*(cam.h-z)/(d+cam.off)},at:{lat:ll.lat,lon:ll.lon,z_m:z},from:"author",state:"confirmed",weight:1})}
  g.points=pts;g.warp={kind:"tps",lambda:0};g.camera={sections:[{x0:0,x1:X(k0[1])},{x0:X(k0[1]),x1:X(k0[2])},{x0:X(k0[2]),x1:640}]};var F=geoFit(g,D.wall.plane),sls=F.along.slopes||[];
  var mid=[860,1150,1500].map(function(s){return Math.abs(geoAlongX(F,s)-X(s))});return{slopes:sls,err:sls.map(function(v,i){return Math.abs(v-sl[i])/sl[i]}),worst:F.worst,mid:mid}})()`);
ok('[along] three sections with three scales along the river: each stretch\'s slope within 2 %, every point under a metre',
  al.slopes.length === 3 && al.err.every(e => e < 0.02) && al.worst.m < 1 && al.mid.every(m => m < 0.5), al);

// ---------- [panel22] the 22 m panel's piecewise scale ----------
const pn = J(`(function(){var keep=D.wall.plane,pl={w:8360,h:2200,pxcm:3.8},g=JSON.parse(JSON.stringify(D.wall.geo));D.wall.plane=pl;
  // a straight river 12 km west to east, the terrain the Lab's; ten sections, each its own scale
  g.shore=[[38.70,-9.23],[38.70,-9.092]];var n=10,sl=[0.45,0.6,0.9,0.7,0.5,0.8,0.65,0.55,0.85,0.75],ks=[],x=0,s=0,L=12000/n,pts=[],secs=[];
  for(var i=0;i<n;i++){ks.push({s:s,x:x});s+=L;x+=sl[i]*L}var tot=x,sc=pl.w/tot;sl=sl.map(function(v){return v*sc});ks=ks.map(function(k){return{s:k.s,x:k.x*sc}});ks.push({s:12000,x:pl.w});
  var X=function(s){for(var i=0;i<n;i++)if(s<=ks[i+1].s||i===n-1)return ks[i].x+sl[i]*(s-ks[i].s)},cam={yh:900,f:9000,h:120,off:2500};
  for(var i2=0;i2<n;i2++){secs.push({x0:ks[i2].x,x1:ks[i2+1].x});for(var j=0;j<4;j++){var ss=ks[i2].s+L*(0.12+0.25*j),d=[150,600,350,900][j],ll=geoFromSD(g,ss,d),z=geoTerrain(g,d)+5;
    pts.push({id:"p"+i2+"_"+j,what:T("p","p"),wall:{x:X(ss),y:cam.yh+cam.f*(cam.h-z)/(d+cam.off)},at:{lat:ll.lat,lon:ll.lon,z_m:z},from:"author",state:"confirmed",weight:1})}}
  g.points=pts;g.camera={sections:secs};g.warp={kind:"tps",lambda:0};var F=geoFit(g,pl),S=F.along.slopes||[],inv=0;
  for(var q=0;q<=40;q++){var xx=pl.w*q/40;inv=Math.max(inv,Math.abs(geoAlongX(F,geoAlongS(F,xx))-xx))}D.wall.plane=keep;
  return{n:S.length,err:S.map(function(v,i){return Math.abs(v-sl[i])/sl[i]}),back:F.along.back,worst:F.worst,inv:inv}})()`);
ok('[panel22] the 22 m panel: ten sections each its own scale along a 12 km river: every stretch\'s slope within 2 %, never backwards, every point under 2 m, the two directions inverse',
  pn.n === 10 && pn.err.every(e => e < 0.02) && !pn.back && pn.worst.m < 2 && pn.inv < 0.01, pn);

// ---------- [blend] the camera's section blending, on the Lab section split in two ----------
const bl = J(`(function(){var g=JSON.parse(JSON.stringify(D.wall.geo)),F1=geoFit(g,D.wall.plane);g.camera={sections:[{x0:0,x1:320},{x0:320,x1:640}]};var F=geoFit(g,D.wall.plane),C=F.cams,
    y=function(c){return c.yh+c.f*(c.h-20)/(500+c.off)},e=1e-4,jump=Math.abs(y(geoCamAt(F,320-e))-y(geoCamAt(F,320+e))),m0=geoCamAt(F,C[0].mid),m1=geoCamAt(F,C[1].mid),q=geoCamAt(F,(C[0].mid+C[1].mid)/2),
    lin=Math.abs(q.f-(C[0].f+C[1].f)/2)+Math.abs(q.yh-(C[0].yh+C[1].yh)/2),keep=D.wall.geo;D.wall.geo=g;var rt=0;g.points.forEach(function(p){var v=geoToWall(p.at.lat,p.at.lon,p.at.z_m,F,g);rt=Math.max(rt,Math.hypot(v.x-p.wall.x,v.y-p.wall.y))});D.wall.geo=keep;
  return{two:C.length,differ:Math.abs(C[0].f-C[1].f)>1,jump:jump,own:m0.f===C[0].f&&m1.f===C[1].f,lin:lin,rt:rt,med1:F1.median_m,med2:F.median_m}})()`);
ok('[blend] the Lab section split in two: two cameras, the eye glides (no jump at the join, a linear mix between the middles, each its own at its middle), the demo points round-trip within a unit, the median within 40 % of one section\'s',
  bl.two === 2 && bl.differ && bl.jump < 1e-3 && bl.own && bl.lin < 1e-6 && bl.rt < 1 && Math.abs(bl.med2 - bl.med1) <= 0.4 * bl.med1, bl);

console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
