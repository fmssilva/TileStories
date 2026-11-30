/* Play and extras through time (round 80 % · Play and extras, calls 178, 202; study _4.8 W5, G2-G6, J1, J2, V2, L2, C5): pure, Node-testable
   (tests/test14t runs this file as the page runs it). The rules the wall's games and journeys read, each a plain function:
   - the time loupe (W5): the stops its rim offers (the wall's home and the stops with patches on a region, never the stop the wall shows
     now), the stop it opens on (the author's, else the latest), the next one on the rim, its circle on the screen (about a third of the
     width, kept inside the screen);
   - What changed (G3): the changes between two stops (a region patched at one and not the other, a place standing at one and gone or not
     yet built at the other; Expert's "what stayed": places standing at both), the find inside the glass (loupeOver) and its hold;
   - Guess the year (G2): the score of a guess (right, close or far, never a fail; Expert's ±5 years count as right) and Fun's three
     choices on the track;
   - Ask's set_time (G5): a stop, a year or words ("before the earthquake", "today", "antes do terramoto") as a stop of the Years axis;
   - Explore's era filter (L2): a place's eras from its Built years and the wall's terms of kind Era (8.2);
   - the Gallery by date (C5): its pictures in the order of what they depict;
   - journeys (J1): a 6.3 moment of kind "journey" is an ordered list of the Years axis's stops; "The city through time" holds the
     earthquake scene's acts by reference (one home: the acts, which are its stops), so its plan is the acts' plan; an authored journey
     plays its stops in order with their seconds per visit length;
   - A day in 1700 (J2): the show along the Day axis: the axis's position at a second of the show (dawn at its start, the morning by
     noon, dusk, night at its end; Quick ends at dusk).
   - (round Time, part 3) the loupe's edge arrow to the next change (loupeArrow) and Expert's change list per region (changesOfSection).
   Unity PROPOSED: TimeLoupeRule, WhatChangedRule, YearScoreRule, AskTimeParse, JourneyRule, DayShowRule, GalleryOrderRule (plain C#,
   EditMode-tested on the same fixtures); the era facet joins FacetFilterRule. */

/* ----- the time loupe (W5; 3.1 › Time › The time loupe) ----- */
/* the author's choice: On / Off, the stop it opens on, its look (a clear glass at the wall's own scale, or a magnifier); Off at Calm by
   default (a drag held over the wall is tiring and moves a lot) */
D.wall.time.loupe={on:true,stop:"today",look:"clear",calm:false};
/* the fixed rules: its diameter a share of the screen's width (Fun's glass bigger), never under min_px; its rim kept edge_px inside the
   screen; a find is in the glass when its box lies within inner of the radius of the glass's middle, and found once held hold_s; the
   magnifier's power */
var TLOUPE_RULES={d:0.32,d_fun:0.4,min_px:120,edge_px:10,inner:0.45,hold_s:1,magnify:1.6,finds:3,looks:["clear","magnify"]};
/* the scene's acts that paint a region (the quake's ash, the rebuilding's arcades, today's river front): the stops with patches */
function loupePatched(sc){return(sc&&sc.acts||[]).filter(function(a){return a.region||a.quake}).map(function(a){return a.key})}
/* the stops the rim offers, in the axis's order: the home (as painted) and the patched stops, never the one the wall shows (cur) */
function loupeStops(sc,cur){var A=axisOf("years");if(!A)return[];var keys=loupePatched(sc);
  return A.stops.filter(function(s){return(s.id===A.home||keys.indexOf(s.id)>=0)&&s.id!==cur}).map(function(s){return s.id})}
/* the stop the glass opens on: the author's when the rim offers it, else the latest the rim offers */
function loupeStopPick(stops,want){return stops.indexOf(want)>=0?want:stops[stops.length-1]||""}
/* the next stop on the rim (dir 1 or -1, round) */
function loupeNext(stops,cur,dir){var n=stops.length;if(!n)return"";var i=stops.indexOf(cur);return stops[((i<0?0:i+(dir||1))%n+n)%n]}
/* the glass on the screen: its middle (kept inside the screen) and radius, px. W, H the screen; aud the visitor's audience */
function loupeCircle(x,y,W,H,aud){var R=TLOUPE_RULES,r=Math.max(R.min_px,W*(aud==="fun"?R.d_fun:R.d))/2,m=r+R.edge_px;
  return{x:Math.round(Math.max(m,Math.min(W-m,x))*10)/10,y:Math.round(Math.max(m,Math.min(H-m,y))*10)/10,r:Math.round(r*10)/10}}

/* ----- What changed (G3) ----- */
/* the changes between two stops of the Years axis. o {patches [{stop, key, box, name}] (the regions painted at a stop), places [{id,
   name, box, p (the place: built, lostIn, status)}], kind "changed" | "stayed", n (how many to find)}. A patch at the later stop and
   not at the earlier is a change (the arcades where the palace stood); a place standing at one stop and gone (or not built yet) at the
   other is a change, unless a patched region already holds it (one change, the patch's); "stayed": the places standing at both. Returns
   [{id, kind ("patch" | "gone" | "built" | "stayed"), box, name}], patches first, then by the wall's order left to right, at most n */
function whatChanged(from,to,o){o=o||{};var yf=timeYear("years",stopIndex("years",from)),yt=timeYear("years",stopIndex("years",to)),out=[],kind=o.kind||"changed",
    at=function(st){return(o.patches||[]).filter(function(q){return q.stop===st})},mid=function(b){return{x:(b.x0+b.x1)/2,y:(b.y0+b.y1)/2}},inside=function(b,c){return c.x>=b.x0&&c.x<=b.x1&&c.y>=b.y0&&c.y<=b.y1};
  if(kind==="changed")at(to).forEach(function(q){if(!at(from).some(function(f){return f.key===q.key}))out.push({id:"patch:"+q.key,kind:"patch",box:q.box,name:q.name})});
  var pats=out.slice();
  (o.places||[]).forEach(function(x){var a=placeAt(x.p,yf).state,b=placeAt(x.p,yt).state,sa=a!=="before"&&a!=="gone",sb=b!=="before"&&b!=="gone";
    if(kind==="stayed"){if(sa&&sb)out.push({id:"place:"+x.id,kind:"stayed",box:x.box,name:x.name});return}
    if(sa===sb||pats.some(function(q){return inside(q.box,mid(x.box))}))return;out.push({id:"place:"+x.id,kind:sa?"gone":"built",box:x.box,name:x.name})});
  var rank={patch:0,gone:1,built:2,stayed:1};
  return out.sort(function(a,b){return rank[a.kind]-rank[b.kind]||mid(a.box).x-mid(b.box).x}).slice(0,o.n||TLOUPE_RULES.finds)}
/* the change inside the glass (wall units: c {x, y, r}): the nearest whose box comes within inner of the radius of its middle, else null */
function loupeOver(finds,c){var best=null,bd=1e9;(finds||[]).forEach(function(f){var b=f.box,dx=Math.max(b.x0-c.x,0,c.x-b.x1),dy=Math.max(b.y0-c.y,0,c.y-b.y1),d=Math.hypot(dx,dy);
  if(d<=c.r*TLOUPE_RULES.inner&&d<bd){bd=d;best=f}});return best}
/* (round Time, part 3) the edge arrow (W5, call 177 a's): where the next change is. The nearest change left (finds as whatChanged's, the
   found ones taken out) when none lies inside the glass (c {x, y, r}, wall units): {id, mid {x, y} (its box's middle, for the view's
   angle), d (wall units from the glass's rim)}; null when one is inside the glass (look there) or none is left */
function loupeArrow(finds,c){var best=null,bd=1e9,inside=false;(finds||[]).forEach(function(f){var b=f.box,dx=Math.max(b.x0-c.x,0,c.x-b.x1),dy=Math.max(b.y0-c.y,0,c.y-b.y1),d=Math.hypot(dx,dy);
  if(d<=c.r)inside=true;if(d<bd){bd=d;best=f}});if(!best||inside)return null;
  return{id:best.id,mid:{x:Math.round((best.box.x0+best.box.x1)/2*10)/10,y:Math.round((best.box.y0+best.box.y1)/2*10)/10},d:Math.round((bd-c.r)*10)/10}}
/* (round Time, part 3) Expert's change list per region: the changes of the section (secs [{id, x0, x1, name}], the wall's left to right)
   under x (the glass's middle; the last section holds the wall's right end), in the wall's order. Returns {sec (its id), name, changes}
   or null off the wall's sections */
function changesOfSection(finds,secs,x){var n=(secs||[]).length,inS=function(z,i,v){return v>=z.x0&&(v<z.x1||i===n-1)},k=-1;(secs||[]).forEach(function(z,i){if(k<0&&inS(z,i,x))k=i});if(k<0)return null;var s=secs[k];
  return{sec:s.id,name:s.name,changes:(finds||[]).filter(function(f){return inS(s,k,(f.box.x0+f.box.x1)/2)}).sort(function(a,b){return(a.box.x0+a.box.x1)-(b.box.x0+b.box.x1)})}}
/* a hold: the same change in the glass for hold_s is found. h {id, s}: the change held and its seconds; over the change in the glass
   now; dt the seconds since the last frame. Returns {id, s, found (the id found now, else "")} */
function loupeHold(h,over,dt){var id=over?over.id:"",s=id?(h&&h.id===id?h.s:0)+dt:0;return{id:id,s:Math.round(s*1000)/1000,found:id&&s>=TLOUPE_RULES.hold_s?id:""}}

/* ----- Guess the year (G2; a question of kind Year, 3.1 › Questions) ----- */
/* the fixed rules: Expert's right within right_y years of the answer's span, close within close_y; three a round */
var YEAR_RULES={right_y:5,close_y:25,rounds:3};
/* the score of a guess (a year: Expert's free slide; a stop's id: Fun's choice) against the answer (a date the one parser reads: "1758",
   "1580s"). Returns {verdict: "right" | "close" | "far", off (years from the span, 0 inside), year (the answer's middle)}; never a fail:
   the words say how close, kindly */
function yearScore(guess,ans,aud){var a=parseDate(ans);if(!a)return null;var g=typeof guess==="string"&&!/^\d/.test(guess)?stopYear(stopOf("years",guess)):+guess;if(g==null||!isFinite(g))return null;
  var off=Math.round(g<a.lo?a.lo-g:g>a.hi?g-a.hi:0);
  if(aud==="fun"&&typeof guess==="string"&&!/^\d/.test(guess))return{verdict:guess===timeStopOfDate(ans)?"right":off<=YEAR_RULES.close_y?"close":"far",off:off,year:Math.round(a.y)};
  return{verdict:off<=YEAR_RULES.right_y?"right":off<=YEAR_RULES.close_y?"close":"far",off:off,year:Math.round(a.y)}}
/* Fun's three choices on the track (words before numbers): the answer's stop and its two neighbours on the Years axis, in its order */
function yearChoices(ans){var A=axisOf("years"),id=timeStopOfDate(ans),i=stopIndex(A,id);if(i<0)return[];var n=A.stops.length,j=Math.max(0,Math.min(n-3,i-1));return A.stops.slice(j,j+3).map(function(s){return s.id})}

/* ----- Ask's set_time (G5): what the visitor asked as a stop of the Years axis ----- */
/* the words a question may use (EN, PT): before / after an event, the event itself, today, the painting's own time */
var ASK_TIME_WORDS={before:/\b(before|antes d[eoa]s?)\b/i,after:/\b(after|depois d[eoa]s?)\b/i,quake:/\b(earthquake|quake|terramoto|sismo)\b/i,today:/\b(today|now|nowadays|hoje|agora|hoje em dia)\b/i,
  painted:/\b(as painted|in the painting|como foi pintad[ao]|na pintura|1700)\b/i,rebuild:/\b(rebuil(t|ding)|reconstru[cç][aã]o|reconstru[ií]d[ao])\b/i};
/* -> {stop, v (the axis's position), year, why} or null when it names no time. A stop's id; a year (between the stops: the markers move,
   and the guide says what stood then); "before the earthquake" the stop before the scene's stop; "after" the one after; today; as painted */
function parseAskTime(q){var A=axisOf("years");if(!A)return null;var s=String(q==null?"":q),W=ASK_TIME_WORDS,qi=A.stops.map(function(x){return x.id}).indexOf(s.trim());
  if(qi>=0)return{stop:s.trim(),v:qi,year:stopYear(A.stops[qi]),why:"a stop"};
  var sc=A.stops.map(function(x){return x.scene?x.id:""}).filter(Boolean)[0]||"quake",k=stopIndex(A,sc),pick=function(i,why){i=Math.max(0,Math.min(A.stops.length-1,i));return{stop:A.stops[i].id,v:i,year:stopYear(A.stops[i]),why:why}};
  if(W.quake.test(s)&&W.before.test(s))return pick(k-1,"before the event");
  if(W.quake.test(s)&&W.after.test(s))return pick(k+1,"after the event");
  if(W.rebuild.test(s))return pick(stopIndex(A,"rebuild")>=0?stopIndex(A,"rebuild"):k+1,"the rebuilding");
  if(W.today.test(s))return pick(A.stops.length-1,"today");
  var m=/\b(1[0-9]{3}|20[0-2][0-9])\b/.exec(s);if(m){var y=+m[1],v=Math.round(timeVOf(A,y)*1000)/1000,st=A.stops[timeStop(A,v)];return{stop:st.id,v:v,year:y,why:"a year"}}
  if(W.painted.test(s))return pick(stopIndex(A,A.home),"as painted");
  if(W.quake.test(s))return pick(k,"the event");
  return null}

/* ----- Explore's era filter (L2): a place's eras (8.2's terms of kind Era: {id, from, to}) from its Built years ----- */
function placeEras(p,eras){var out=[];((p&&p.built)||[]).forEach(function(y){y=+y;if(!isFinite(y))return;(eras||[]).forEach(function(t){if((t.from==null||y>=t.from)&&(t.to==null||y<t.to)&&out.indexOf(t.id)<0)out.push(t.id)})});return out}

/* ----- the Gallery by date (C5; 5.2 › Gallery looks › Order): its items {ref} in the order of what they depict (depictsOf: a record's
   own, else its caption's year); an item with no year keeps its place after the dated ones; a tie keeps the author's order ----- */
function galleryByDate(items,rec){var R=rec||function(ref){return typeof mediaRec==="function"?mediaRec(ref):null};
  return(items||[]).map(function(it,i){var d=depictsOf(R(it.ref||it.media||it)),y=d&&d.span?d.span.lo:null;return{it:it,i:i,y:y}}).sort(function(a,b){return(a.y==null)-(b.y==null)||(a.y==null?0:a.y-b.y)||a.i-b.i}).map(function(x){return x.it})}
/* the year band under the Gallery's counter ("1662 · 1757 · today"): each dated item's year, once */
function galleryYears(items,rec){var R=rec||function(ref){return typeof mediaRec==="function"?mediaRec(ref):null},out=[];
  galleryByDate(items,R).forEach(function(it){var d=depictsOf(R(it.ref||it.media||it)),w=d&&d.span?d.span.now?"today":String(d.span.lo):"";if(w&&out.indexOf(w)<0)out.push(w)});return out}

/* ----- journeys (J1; Experiences › 6.3 Moments, kind Journey) ----- */
/* the journeys: "The city through time" holds the earthquake scene's acts by reference (its stops are the acts: one home, edited on the
   scene's foldout or here); "The palace's three lives" is authored, its stops picked from 3.1 › Time, each its seconds and its line */
(function(){var sc=(D.wall.scenes||[]).filter(function(x){return x.id==="quake1755"})[0];if(!sc||!sc.acts)return;
  D.wall.moments.push({id:"through_time",kind:"journey",name:T("The city through time","A cidade ao longo do tempo"),scene:"quake1755",axis:"years",stops:sc.acts,
    len:{quick:40,classic:74,deep:104},words:{offer:"jn_offer"},watch:"choice",finale:false,visitor:true});
  D.wall.moments.push({id:"palace_lives",kind:"journey",name:T("The palace's three lives","As três vidas do paço"),axis:"years",
    stops:[{key:"y1500",at:{quick:8,classic:10,deep:12},line:"jn_lives_1500",frame:{place:"ribeira_palace",part:"palace_front"}},
      {key:"y1580",at:{quick:8,classic:10,deep:12},line:"jn_lives_1580",frame:{place:"ribeira_palace",part:"palace_front"}},
      {key:"quake",at:{quick:8,classic:10,deep:12},line:"jn_lives_1755",frame:{place:"ribeira_palace",part:"palace_front"}}],
    len:{quick:24,classic:30,deep:36},words:{offer:"jn_offer"},watch:"film",slider:false,finale:false,visitor:true});
  /* (round Time, part 3, J3) "The morning of 1 November": a journey over the earthquake's zoom (zoom: its highlight), its stops the zoom's
     hours (09:30 → 09:40 → 10:20 → noon → the day after), each its seconds and its line; then the quiet and the rebuilding line as the
     wall reaches 1758 (end). History, How sure medium (the hours vary between the sources), Solemn; for Classic and Expert at Normal and
     Deep (auds, lens), never Fun, never Quick; reached from its zoom (Watch the morning), a film. Its eyewitness quotes wait for the
     historian (How we know) */
  D.wall.moments.push({id:"morning_1755",kind:"journey",name:T("The morning of 1 November","A manhã de 1 de novembro"),axis:"years",zoom:"hl_quake",
    stops:[{key:"z_morning",at:{quick:6,classic:9,deep:11},line:"jn_morning_0930",frame:{place:"twin_tower_church"}},
      {key:"z_shock",at:{quick:6,classic:9,deep:11},line:"jn_morning_0940",frame:{place:"ribeira_palace",part:"palace_front"}},
      {key:"z_wave",at:{quick:6,classic:9,deep:11},line:"jn_morning_1020",frame:{place:"ribeira_palace",part:"river"}},
      {key:"z_fire",at:{quick:0,classic:8,deep:10},line:"jn_morning_noon",frame:{place:"ribeira_palace",part:"palace_front"}},
      {key:"z_after",at:{quick:6,classic:9,deep:11},line:"jn_morning_after",frame:{place:"ribeira_palace",part:"palace_front"}}],
    story:{kind:"history",sure:"medium",solemn:true,hook:"jn_morning_hook",
      sources:[{by:"Eyewitness letters of 1755 (the historian's pick)",title:T("The hours are given as about: the sources differ by minutes","As horas são aproximadas: as fontes diferem por minutos"),url:""}]},
    end:{line:"jn_morning_rebuild",stop:"rebuild"},auds:["classic","expert"],lens:["classic","deep"],
    len:{quick:24,classic:44,deep:54},words:{offer:"jn_offer"},watch:"film",slider:false,finale:false,visitor:false})})();
/* (round Time, part 3) a journey's stops: the Years axis's, or its zoom's hours (a journey over a highlight's zoom) */
function journeyStops(m){if(m&&m.zoom){var h=typeof hlOf==="function"?hlOf(m.zoom):null;return h&&h.zoom?h.zoom.stops.map(function(z){return z.id}):[]}var A=axisOf((m&&m.axis)||"years");return A?A.stops.map(function(s){return s.id}):[]}
/* A day in 1700 (J2): the show along the Day axis (Along: The day): its parts the show's uses at their hours, the market by day (people
   crossing the square, the carriage), the bells at dusk, the lanterns on the ships at night; its four stills each at its hour */
D.wall.moments.push({id:"day1700",kind:"show",along:"day",name:T("A day in 1700","Um dia em 1700"),len:{quick:45,classic:75,deep:90},base_s:90,
  parts:[{use:"ow3",at_s:0,hour:"dawn"},{use:"rp3",at_s:2,hour:"dawn"},{use:"rp2",at_s:18,hour:"morning"},{use:"ow4",at_s:26,hour:"morning"},{use:"sq1",at_s:34,hour:"morning"},
    {use:"tw3",at_s:56,hour:"dusk"},{use:"dc2",at_s:60,hour:"dusk"},{use:"ow_lanterns",at_s:76,hour:"night"}],
  stills:[{key:"dawn",name:T("Dawn on the river","Madrugada no rio"),uses:["rp3","ow3"],hour:"dawn"},{key:"noon",name:T("The square at noon","O largo ao meio-dia"),uses:["sq1","ow4"],hour:"morning"},
    {key:"vespers",name:T("The vespers bells","Os sinos das vésperas"),uses:["tw3","dc2"],hour:"dusk"},{key:"night",name:T("Lanterns on the ships","Lanternas nos barcos"),uses:["ow_lanterns"],hour:"night"}],
  /* round Time, part 3: its day is data (6.3 › the show › Along: The day): each Day stop's moment in the show, a share of its length (%),
     a Quick visit's its own (none: not reached, a Quick show ends at dusk); Fun's guide wakes the city as it begins (its beat, dy_wake) */
  day:[{stop:"dawn",at:0,quick:0},{stop:"morning",at:42,quick:50},{stop:"dusk",at:74,quick:96},{stop:"night",at:92,quick:null}],
  words:{offer:"dy_offer",end:"dy_end",beat:"dy_wake"},finale:false,visitor:true,watch:"choice"});
/* a journey for a visitor (JourneyRule). ctx as momentPlan's {len, reduce, calm}; scenePlanOf (the page's: the scene's own plan) for a
   journey that holds a scene's acts. Returns {id, len_s, form, stops [{key, t0, t1, line}], dropped [{key, why}], stills (Calm and
   Reduce Motion: one a stop), scene}: the through-time journey's stops are the acts' plan (actsPlan: identical, test14b's numbers) */
function journeyPlan(m,ctx,scenePlanOf){ctx=ctx||{};var form=ctx.reduce?"reduced":ctx.calm?"calm":"full",lk=ctx.len==="quick"||ctx.len==="deep"?ctx.len:"classic",out={id:m.id,form:form,stops:[],dropped:[],stills:[],scene:m.scene||""};
  if(m.scene&&scenePlanOf){var sc=(D.wall.scenes||[]).filter(function(x){return x.id===m.scene})[0],p=sc?actsPlan(sc,scenePlanOf(sc,ctx),ctx):null;if(!p)return out;
    out.stops=(p.acts||[]).map(function(a){return{key:a.key,t0:a.t0,t1:a.t1,line:a.line}});out.dropped=(p.actsDropped||[]).slice();out.len_s=p.len_s;out.stills=(p.stills||[]).slice();return out}
  var t=0,Q=lk==="quick"?ACT_RULES.quick_s:Infinity;(m.stops||[]).forEach(function(s){var d=+(s.at||{})[lk];if(!(d>0)){out.dropped.push({key:s.key,why:"no time at a "+lk+" visit"});return}
    if(t+d>Q){out.dropped.push({key:s.key,why:"a Quick visit's "+Q+" s are spent"});return}out.stops.push({key:s.key,t0:Math.round(t*10)/10,t1:Math.round((t+d)*10)/10,line:s.line||""});t+=d});
  out.len_s=Math.round(t*10)/10;if(form!=="full")out.stills=out.stops.map(function(s){return{key:s.key,t0:s.t0,t1:s.t1}});return out}
/* the build's check of a journey: its stops are stops of its axis, in the axis's order, each with a time for Classic and Deep */
function journeyProblems(moments){var out=[];(moments||[]).filter(function(m){return m.kind==="journey"}).forEach(function(m){var n=(m.name&&m.name.en||m.id)+" (a journey)",A=axisOf(m.axis||"years"),last=-1,ks=journeyStops(m);
  if(!A){out.push(n+": no axis "+m.axis);return}if(m.zoom&&!ks.length){out.push(n+": no zoom "+m.zoom);return}if(!(m.stops||[]).length)out.push(n+": no stops");
  (m.stops||[]).forEach(function(s){var i=ks.indexOf(s.key);if(i<0){out.push(n+" › "+s.key+": not a stop of "+(m.zoom?"the zoom "+m.zoom:A.id));return}if(i<last)out.push(n+" › "+s.key+": out of the axis's order");last=i;
    if(!s.quake)["classic","deep"].forEach(function(k){if(!(+(s.at||{})[k]>0))out.push(n+" › "+s.key+": no "+k+" time")})})});return out}
/* a journey as a story (V2: the film; the reel host, world/story-show.js): each stop a beat, its When the stop, its frame the stop's
   (the scene's region for its acts), its line the stop's; read by reference, never copied ;
   (round Time, part 3, J3) a journey over a zoom: each beat at its hour (the zoom open on it), its story's kind, How sure, sources and hook
   its own (m.story), a stop with no Quick seconds left out of a Quick telling, and its end: the quiet, then the rebuilding line as the
   wall reaches the end's stop (end kind "quiet") */
function storyOfJourney(id){var m=(D.wall.moments||[]).filter(function(x){return x.id===id&&x.kind==="journey"})[0];if(!m)return null;var sc=m.scene?(D.wall.scenes||[]).filter(function(x){return x.id===m.scene})[0]:null,
    tx=function(k){return k&&D.words&&D.words.tx?D.words.tx[k]||null:null},st=m.story||{},h=m.zoom&&typeof hlOf==="function"?hlOf(m.zoom):null,zStop=h?timeStopOfDate(h.span.from):"";
  return{id:"journey:"+id,home:"journey",moment:id,name:m.name,kind:st.kind||"history",sure:st.sure||"high",solemn:!!st.solemn,sources:(st.sources||[]).slice(),hook:tx(st.hook),teller:"guide",
    end:m.end&&tx(m.end.line)?{kind:"quiet",line:tx(m.end.line),when:m.end.stop?{stop:m.end.stop}:null}:{kind:"none"},
    beats:(m.stops||[]).map(function(s){var fr=s.frame||(sc?{place:sc.place,part:"palace_front"}:null);return{id:"jn_"+s.key,when:h?{stop:zStop,zoom:{id:m.zoom,stop:s.key}}:{stop:s.key},frame:fr,line:tx(s.line),
      tags:{len:h?(+(s.at||{}).quick>0?"":"classic"):sc&&ACT_RULES.quick_acts.indexOf(s.key)<0?"classic":""}}})}}
/* (round Time, part 3, J3) the journey over a highlight's zoom that the visitor may watch now (its audiences and visit lengths), else null */
function journeyOfZoom(hlId,aud,len){return(D.wall.moments||[]).filter(function(m){return m.kind==="journey"&&m.zoom===hlId&&(!m.auds||m.auds.indexOf(aud)>=0)&&(!m.lens||m.lens.indexOf(len)>=0)})[0]||null}

/* ----- A day in 1700 (J2; 6.3 › the show › Along: The day) ----- */
/* the show's hours: at what share of its length the Day axis reaches each stop (dawn at the start, the morning by noon, dusk, night at the
   end; a Quick show ends at dusk); the axis glides between them */
var DAY_SHOW_RULES={knots:[[0,0],[0.42,1],[0.74,2],[0.92,3]],quick:[[0,0],[0.5,1],[0.96,2]]};
/* (round Time, part 3) a show's own day (m.day: each Day stop's share of the show, %; Quick its own, none not reached) as knots [[share
   0-1, the stop's index]], in time order; null when the show declares none (DAY_SHOW_RULES then) */
function dayKnots(m,A,len){var q=len==="quick",out=[];((m&&m.day)||[]).forEach(function(d){var at=q?d.quick:d.at,i=stopIndex(A,d.stop);if(at==null||at===""||!isFinite(+at)||i<0)return;
  out.push([Math.round(Math.max(0,Math.min(100,+at)))/100,i])});out.sort(function(a,b){return a[0]-b[0]});return out.length?out:null}
/* the Day axis's position at t (s) of a show of len_s: linear between the knots (o.knots, the show's own day, else the rule's); Calm and
   Reduce Motion hold each stop (a still a stop, cross-faded by the stills) */
function dayShowV(len_s,t,o){o=o||{};var K=o.knots||(o.len==="quick"?DAY_SHOW_RULES.quick:DAY_SHOW_RULES.knots),x=Math.max(0,Math.min(1,t/Math.max(0.001,len_s))),i=0;
  for(var j=0;j<K.length;j++)if(x>=K[j][0])i=j;if(o.still||i===K.length-1)return K[i][1];var a=K[i],b=K[i+1];return Math.round((a[1]+(b[1]-a[1])*(x-a[0])/(b[0]-a[0]))*1000)/1000}

/* ----- Which came first? (G4, Fun's quick pair; 6.2 › the timeline sort › Pairs for Fun): n rounds of two places, each pair from two
   different eras (their first Built years at least gap_y apart, so the older is clear), the older the answer; items [{id, y}] ----- */
var PAIR_RULES={gap_y:50,rounds:3};
function pairRounds(items,n){var L0=(items||[]).filter(function(x){return isFinite(+x.y)}).slice().sort(function(a,b){return a.y-b.y||(a.id<b.id?-1:1)}),out=[],used={},k=n||PAIR_RULES.rounds,h=Math.ceil(L0.length/2);
  for(var i=0;i<h&&out.length<k;i++){var a=L0[i];if(used[a.id])continue;for(var j=L0.length-1;j>=h;j--){var b=L0[j];if(used[b.id]||b.y-a.y<PAIR_RULES.gap_y)continue;used[a.id]=used[b.id]=1;
    // the older one left or right in turn, so the answer is never always on one side
    out.push({a:out.length%2?b.id:a.id,b:out.length%2?a.id:b.id,older:a.id});break}}return out}
