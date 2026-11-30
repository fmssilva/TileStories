/* The wall's time (round B1, calls 178, 181; study _4.8 §5) and E3 · the city through time (round P10.9, calls 118 Q8, 173, 174; study
   _4.5 §4 (E) E3): pure, Node-testable (tests/test14f and tests/test14b run this file as the page runs it; tools/effects_check.js runs
   timeProblems in the build). The one home of dates and of the wall's time:
   - the data, D.wall.time: the wall declares its axes (Places › The wall › Time). Each axis is a line of stops; a stop has its date (one
     text, read by parseDate: "1147", "c. 1500", "1580s", "today"), its name (Fun's own words where they differ), its importance (1-3: a
     visit sees the stops up to its rank, as places do) and what it calls (a scene, a moment). This wall: Years (1147 to today, home
     c. 1700 "as painted"; the four stops of the quake's acts among them) and The day (dawn, morning, dusk, night; home the morning; Dusk
     is the Dusk moment);
   - the state, G.time (runtime only): a position per axis kept as stop ids (round 80 → 100 %: G.time.pos[axis] = {id: the stop at or
     before it, k: the share on to the next stop}, so an edit that adds or removes a stop, or its Undo, never moves the wall), read as a
     number (TS.years: the index of that stop plus k, fractional between two stops: 4.5 is half way from the 5th stop to the 6th), the
     zoom (a highlight's zoom ruler open: its id and its position, written only by setZoom) and by (who moved it last). One clock:
     setTime(axis, v, by) is its only writer, and it refuses a move that does not say who made it; timeChanged tells every reader;
   - the rules every surface reads: timeAt (the two stops either side and the blend), timeYear, axisStops (the stops a visitor sees),
     placeAt (a place before it was built, standing, damaged, lost), whenFits (a When tag against the state), depictsOf (the year a
     picture shows), timeProposals (stops proposed from the places' Built years, the Timeline blocks and the pictures) and timeProblems
     (the build's check: the axes, the acts in the axis's order, a picture labelled Today that shows the past);
   - the sweep (round B2, call 184 a): moving between two stops (a tap on a tick, ⌂, a tour step) sweeps the years between them quickly
     and smoothly, each place's Built (or Lost) year on its own beat, in time order (timeSweep: Calm slower, Reduce Motion steps);
   - the highlights (call 184 c): an event or a short period on an axis, drawn in the accent --ts-highlight on the uniform ruler, each
     with its zoom ruler (the span the author sets: hours, one or more days), its stops naming the scene's stills and acts.
   The earthquake scene's acts (P10.9) are four of the Years axis's stops, played in one WallScene:
   - act 1, c. 1700: the wall as it is (the panel's own date), act 1's line;
   - act 2, the earthquake: the built v1 (world/wall-moments.js scenePlan) at its length, its parts after act 1;
   - act 3, the rebuilding (1758): the Praça do Comércio's arcades rise where the palace stood, a region patch revealed along the tile
     grid; the rebuilding line is said as it begins (Fun: built again, stronger; Expert: the dates and Pombal's plan);
   - act 4, today: today's river front crossfades in over the region (a photo with its credit; its code twin until the photo).
   Each act carries its record and so its label: Reconstruction · AI for an AI repaint, Reconstruction for an engraving recoloured by
   code (or the code's own patch), the photo's credit for today. Quick: acts 1-3 in 40 s, the region only (act 4 has no time at a Quick
   visit; act 3 takes the rest of the 40 s). Calm and Reduce Motion: four stills, one an act (Quick three). Then the time control
   (world/time-control.js) on the acts' stops.
   Unity PROPOSED: WallTimeDefinition (the axes, a ScriptableObject), TimeAxisDefinition, TimeStop, TimeState (the runtime value per axis,
   its one writer and its changed event), TimeRule (At, Year, Visible, ParseDate), PlaceTimeRule, TimeTag (Fits), TimeValidator (the
   build's checks), WallSceneActs, ActsRule (plain C#, EditMode-tested: this file); the acts' patches region quads on the WallScene
   Timeline (a grid-reveal Shader Graph, a crossfade track). */

/* ----- the rules of time (code; Unity TimeRules) ----- */
/* approx: a "c." date's years either side; near: a proposal within these years of a stop is that stop; recent: a date within these
   years of now is the Today stop's (a photo of 2025 is today); today_from: a picture that
   depicts a year before it is never labelled Today; event: the year a damaged place shows its condition (the wall's scene stop's year);
   glide_s: a glide's shortest and longest seconds (Reduce Motion: a cut); by: who may move the wall's time. (The rules a wall may
   change are its data since 80 → 100 %: D.wall.time.rules, home after a pause and one control on screen) */
var TIME_RULES={approx:25,near:5,recent:30,today_from:1800,glide_s:[0.6,2],imp_max:{fun:1,quick:2,all:3},
  by:["home","visitor","journey","step","card","ask","offer","moment","editor","map","story","session"],
  /* the sweep (call 184 a): a beat a Built or Lost year (s), Calm's pace (x) and its beat an era (s: Calm's places arrive an era at a
     time, 80 → 100 %), the lead in and out, the longest sweep; Reduce Motion steps: each beat a cut */
  sweep:{beat_s:0.34,calm:1.6,era_s:0.8,lead_s:0.18,out_s:0.3,max_s:3.4},lost_default:"the wall's scene year (a place whose Today is Gone)"};
var TIME_NOW_Y=new Date().getFullYear();
/* the wall's axes (Places › The wall › Time; Unity WallTimeDefinition) */
D.wall.time={axes:[
  {id:"years",kind:"years",name:T("Through the years","Ao longo dos anos"),home:"c1700",scale:"sequential",stops:[
    /* (80 → 100 %) each stop's picture (pic: a UI icon): Fun's ruler shows it on its tick, words and a picture before numbers */
    {id:"y1147",date:"1147",name:T("The castle is taken","O castelo é conquistado"),fun:T("Long, long ago","Há muito, muito tempo"),imp:1,pic:"tower"},
    {id:"y1500",date:"c. 1500",name:T("The court moves to the river","A corte muda-se para o rio"),imp:2,pic:"crown"},
    {id:"y1580",date:"1580s",name:T("The Torreão rises","Ergue-se o Torreão"),imp:2,pic:"tower"},
    {id:"c1700",date:"c. 1700",name:T("As painted","Como foi pintada"),fun:T("Long ago","Há muito tempo"),imp:1,pic:"frame"},
    {id:"quake",date:"1755",name:T("The earthquake","O terramoto"),fun:T("The big shake","O grande abanão"),imp:1,scene:"quake1755",pic:"crack"},
    {id:"rebuild",date:"1758",name:T("The rebuilding","A reconstrução"),fun:T("Built again","Construída de novo"),imp:2,pic:"grid"},
    {id:"today",date:"today",name:T("Today","Hoje"),imp:1,pic:"camera"}],
   /* the highlights (call 184 c; Places › The wall › Time › the axis's Highlights): an event on the axis (its span, its name) and its zoom
      ruler: the span it opens (from, to: a day and an hour), its unit and its stops, each naming the scene's still it shows (the
      earthquake's Calm stills: before, cracks, river, ash) and the act it belongs to. Round Time 80 % (A2): each stop's hour h (hours
      from the zoom's first midnight: 33 is 09:00 the next day; the clock face reads it) and its life: "on" (the city goes on, the wall's
      uses play: the quiet morning) or quiet (the default: only a use whose When names this stop plays, the Solemn frame) */
   highlights:[{id:"hl_quake",name:T("The earthquake","O terramoto"),fun:T("The big shake","O grande abanão"),span:{from:"1755",to:"1755"},scene:"quake1755",
     zoom:{from:"1 Nov 1755, 09:00",to:"2 Nov 1755",unit:"hours",stops:[
       {id:"z_morning",at:T("09:30","09:30"),day:T("1 November 1755","1 de novembro de 1755"),name:T("All Saints' morning","Manhã de Todos os Santos"),fun:T("A quiet morning","Uma manhã calma"),still:"before",act:"c1700",h:9.5,life:"on"},
       {id:"z_shock",at:T("09:40","09:40"),day:T("1 November 1755","1 de novembro de 1755"),name:T("The ground shakes","A terra treme"),fun:T("The big shake!","O grande abanão!"),still:"cracks",act:"quake",h:9.667},
       {id:"z_wave",at:T("10:20","10:20"),day:T("1 November 1755","1 de novembro de 1755"),name:T("The river draws back, then rises","O rio recua e depois sobe"),fun:T("The river jumps up","O rio salta"),still:"river",act:"quake",h:10.333},
       {id:"z_fire",at:T("Noon","Meio-dia"),day:T("1 November 1755","1 de novembro de 1755"),name:T("Fires spread through the city","Os incêndios espalham-se pela cidade"),fun:T("Fires everywhere","Fogo por todo o lado"),still:"ash",act:"quake",h:12,pic:"media:lebas_patriarchal_tower"},
       {id:"z_after",at:T("2 Nov","2 nov."),day:T("2 November 1755","2 de novembro de 1755"),name:T("The day after","O dia seguinte"),fun:T("The next day","No dia a seguir"),still:"ash",act:"quake",h:33,pic:"media:lebas_patriarchal_square"}]},
     /* round Time 80 % (J3): the zoom told as a story, "The morning of 1 November" (world/story-plan.js storyOf("zoom:hl_quake")): History,
        How sure medium (the hours vary between the sources: "about"), Solemn (no music, the scene's quiet at its end, never playful);
        its beats the zoom's stops; offered in the zoom (Watch the morning) for Expert at Classic and Deep, never Fun, never Quick */
     telling:{name:T("The morning of 1 November","A manhã de 1 de novembro"),kind:"history",sure:"medium",solemn:true,
       sources:[{by:"Eyewitness letters of 1755 (the historian's pick)",title:T("The hours are given as about: the sources differ by minutes","As horas são aproximadas: as fontes diferem por minutos"),url:""}],
       hook:T("One morning in 1755 changed this city for ever. Shall we live it, hour by hour?","Uma manhã de 1755 mudou esta cidade para sempre. Vamos vivê-la, hora a hora?"),
       beats:[
        {id:"m1",line:T("All Saints' Day, 1755. About half past nine: the churches are full, and candles burn on every altar.","Dia de Todos os Santos, 1755. Por volta das nove e meia: as igrejas estão cheias e há velas acesas em todos os altares."),
         when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_morning"}},frame:{place:"twin_tower_church"}},
        {id:"m2",line:T("About twenty to ten, the ground shakes: three times, for close to ten minutes. The great churches fall on the people inside.","Por volta das dez menos vinte, a terra treme: três vezes, durante quase dez minutos. As grandes igrejas caem sobre quem lá está dentro."),
         when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_shock"}},frame:{place:"ribeira_palace",part:"palace_front"}},
        {id:"m3",line:T("Many run to the open quay, away from the falling stone. Then the river draws back, and returns as a wave.","Muitos fogem para o cais aberto, longe da pedra que cai. Depois o rio recua, e volta como uma onda."),
         when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_wave"}},frame:{place:"ribeira_palace",part:"river"}},
        {id:"m4",line:T("By noon, the fallen candles have lit the ruins. The fires will burn for five days.","Ao meio-dia, as velas caídas incendeiam as ruínas. O fogo vai arder durante cinco dias."),
         when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_fire"}},frame:{place:"ribeira_palace",part:"palace_front"},tags:{len:"classic"}},
        {id:"m5",line:T("The next morning, the palace and its library are ashes. And still, the city began again.","Na manhã seguinte, o paço e a sua biblioteca são cinzas. E mesmo assim, a cidade recomeçou."),
         when:{stop:"quake",zoom:{id:"hl_quake",stop:"z_after"}},frame:{place:"ribeira_palace",part:"palace_front"}}]}}]},
  {id:"day",kind:"day",name:T("The day","O dia"),home:"morning",stops:[
    /* round Time 80 % (A3, L1): each stop its look (Library › 5.2 › Looks by kind › Time of day looks: Dawn, Dusk, Night); the morning is as painted;
       Fun's words (Wake the city, Put the city to bed); offer: the visitor's real hour may offer it (A4, Lit like now) */
    {id:"dawn",date:"",name:T("Dawn","Amanhecer"),fun:T("Wake the city","Acordar a cidade"),imp:2,look:"tod_dawn"},
    {id:"morning",date:"",name:T("Morning","Manhã"),fun:T("Daytime","Dia"),imp:1},
    {id:"dusk",date:"",name:T("Dusk","Entardecer"),fun:T("Evening","Fim do dia"),imp:1,moment:"dusk",look:"tod_dusk"},
    {id:"night",date:"",name:T("Night","Noite"),fun:T("Put the city to bed","Pôr a cidade a dormir"),imp:1,look:"tod_night"}],
   /* the visitor's real hour as an offer (A4, Places › The wall › Time › The day › Offer it at the real hour): on (offered once a visit,
      at the one pace) or off */
   realHour:"offer",
   /* (Time, part 2) the venue's opening hours (the Museu Nacional do Azulejo, Tuesday to Sunday 10:00-18:00): Lit like now's line says
      open until 18:00, or closed now and when it opens (Places › The wall › Time › The day › Opens, Closes) */
   hours:{open:"10:00",close:"18:00"},
   /* call 196 (3): the day is a circle: night leads on to dawn (a drag past night carries on, a tap glides forward round the clock) */
   cyclic:true}],
  /* the proposals the author hid (Automatic › Hide), by their id */
  hidden:[],
  /* round 80 → 100 % · The wall and Time: the rules, as data with their rows (Places › The wall's time › Rules; Unity WallTimeDefinition's
     fields): home_min, a visit paused this long (the phone put away, or no touch) comes back to the wall at home (0: never); oneControl,
     one control on screen: the time control and Today's city bar are never open together (the one opening takes the other's place) */
  rules:{home_min:30,oneControl:true}};
/* the rules as the wall has them (an older wall's data without them: the defaults) */
function timeRules(){return Object.assign({home_min:30,oneControl:true},(D.wall.time||{}).rules||{})}
/* a pause that sends the wall home (TimeRule.PauseHome): the minutes since the visitor last touched or saw the phone, against the rule */
function timePauseHome(gapMs,rules){var m=+((rules||timeRules()).home_min)||0;return m>0&&gapMs>=m*60000}

/* ----- one date parser (TimeRule.ParseDate): every reader of a date calls it (the sort, the Timeline block, the stops, the proposals,
   the build's checks). "1755" -> 1755; "1580s" -> 1580-1589; "c. 1500" -> 1475-1525; "1495-1505" a span; "today" -> this year, now;
   null with no year in it ----- */
function parseDate(date){var s=String(date==null?"":date).trim();if(/^(today|now|hoje|agora)$/i.test(s))return{lo:TIME_NOW_Y,hi:TIME_NOW_Y,y:TIME_NOW_Y,approx:false,now:true};
  var sp=/(\d{3,4})\s*[-–]\s*(\d{3,4})/.exec(s);if(sp)return{lo:+sp[1],hi:+sp[2],y:(+sp[1]+ +sp[2])/2,approx:true};
  var m=/(\d{3,4})(s?)/.exec(s);if(!m)return null;var y=+m[1];if(m[2])return{lo:y,hi:y+9,y:y+4.5,approx:true};
  if(/^\s*(c\.|ca\.|circa|about|por volta)/i.test(s))return{lo:y-TIME_RULES.approx,hi:y+TIME_RULES.approx,y:y,approx:true};return{lo:y,hi:y,y:y,approx:false}}

/* ----- the axes and their stops ----- */
function axisOf(id){return((D.wall.time||{}).axes||[]).filter(function(a){return a.id===id})[0]||null}
function stopOf(axis,id){var a=typeof axis==="string"?axisOf(axis):axis;return a?a.stops.filter(function(s){return s.id===id})[0]||null:null}
function stopIndex(axis,id){var a=typeof axis==="string"?axisOf(axis):axis;return a?a.stops.map(function(s){return s.id}).indexOf(id):-1}
/* a stop's year (its date's middle; today this year), null on an axis with no dates (the day) */
function stopYear(st){var d=st&&parseDate(st.date);return d?d.y:null}
/* the axis's position v as two stops and a blend (TimeRule.At): {a, b (their ids), k (b's share), i (the nearest stop's index), n} */
function timeAt(axis,v){var A=typeof axis==="string"?axisOf(axis):axis,st=A?A.stops:[],n=st.length-1;if(n<1)return{a:st[0]?st[0].id:"",b:st[0]?st[0].id:"",k:0,i:0,n:n};
  // a cyclic axis (the day): past its last stop it blends on into its first (night into dawn)
  if(A.cyclic){var c=timeWrap(A,v);if(c>n){var kc=Math.round((c-n)*1000)/1000;return{a:st[n].id,b:st[0].id,i:kc<0.5?n:0,n:n,k:kc}}}
  var x=Math.max(0,Math.min(n,+v||0)),i=Math.min(n-1,Math.floor(x));return{a:st[i].id,b:st[i+1].id,i:Math.round(x),n:n,k:Math.round((x-i)*1000)/1000}}
/* round Stories (call 196 (3)): a position on an axis as it is kept: a cyclic axis wraps on [0, n+1) (n+1 is its first stop again), any
   other is held to [0, n] */
function timeWrap(axis,v){var A=typeof axis==="string"?axisOf(axis):axis,n=A?A.stops.length-1:0,x=+v||0;if(!A||n<1)return 0;
  if(!A.cyclic)return Math.max(0,Math.min(n,x));var m=n+1;x=((x%m)+m)%m;return Math.round(x*1000)/1000%m}
/* a tap's target on a cyclic axis, forward round the clock (never back through the day): the position to glide to from "from" (above it,
   by less than one turn; the glide's setTime wraps it). A non-cyclic axis goes straight there */
function dayForward(from,to,axis){var A=typeof axis==="string"?axisOf(axis):axis||axisOf("day"),n=A?A.stops.length-1:0;if(!A||!A.cyclic)return to;var m=n+1,f=timeWrap(A,from),t=timeWrap(A,to);
  return Math.round((t<f-0.0005?t+m:t)*1000)/1000}
/* the stop nearest v (its index) */
function timeStop(axis,v){return timeAt(axis,v).i}
/* the year at v (a years axis): between two stops' years by the blend */
function timeYear(axis,v){var A=typeof axis==="string"?axisOf(axis):axis,t=timeAt(A,v);if(!A)return null;var ya=stopYear(stopOf(A,t.a)),yb=stopYear(stopOf(A,t.b));if(ya==null)return null;return yb==null?ya:Math.round((ya+(yb-ya)*t.k)*10)/10}
/* the stops a visitor sees (TimeRule.Visible), in the axis's order: the importance up to the visit's rank (Fun 1; Expert at a Quick
   visit 2; Expert 3, every stop); ctx {aud, len} */
function axisStops(axis,ctx){var A=typeof axis==="string"?axisOf(axis):axis;if(!A)return[];ctx=ctx||{};var R=TIME_RULES.imp_max,max=ctx.aud==="fun"?R.fun:ctx.len==="quick"?R.quick:R.all;
  return A.stops.filter(function(s){return(+s.imp||1)<=max})}
/* the axis's home (its index) */
function axisHome(axis){var A=typeof axis==="string"?axisOf(axis):axis;return A?Math.max(0,stopIndex(A,A.home)):0}
/* the year of the wall's scene stop (the event a damaged place shows its condition at): the years axis's stop that calls a scene */
function timeEventYear(){var A=axisOf("years"),s=A&&A.stops.filter(function(x){return x.scene})[0];return s?stopYear(s):null}

/* ----- the state: one clock (TimeState) ----- */
/* a position as stop ids (TimeState's stored value): {id (the stop at or before v), k (0..1 on to the next; on a cyclic axis past its last
   stop, on to the first), y (its year then: a removed stop's place is found again by it)} */
function timePos(A,v){var x=timeWrap(A,v),n=A.stops.length-1,i=Math.max(0,Math.min(n,Math.floor(x+0.0005))),k=Math.round((x-i)*1000)/1000;if(k<0.0005)k=0;if(!A.cyclic&&i===n)k=0;
  return{id:A.stops[i].id,k:k,y:A.kind==="years"?timeYear(A,x):null}}
/* the number a stored position reads as: its stop's index now plus k. Its stop gone (an edit took it away): the position of its year on the
   stops left (the years), else the axis's home */
function timeVOfPos(A,p){if(!A||!p)return 0;var i=stopIndex(A,p.id);if(i<0)return p.y!=null?Math.round(timeVOf(A,p.y)*1000)/1000:axisHome(A);return Math.round((i+p.k)*1000)/1000}
/* G.time, made at its first read from the axes' homes: each axis id a property read as a number (its stop ids underneath, G.time.pos), so
   every reader keeps reading TS.years; a new axis gains its property at the next read */
function timeState(){var axes=(D.wall.time||{}).axes||[];if(!G.time)G.time={zoom:null,by:"home",at:0,pos:{}};var TS=G.time;
  if(TS._n!==axes.length){axes.forEach(function(a){if(TS.pos[a.id])return;TS.pos[a.id]=timePos(a,axisHome(a));
    Object.defineProperty(TS,a.id,{enumerable:true,configurable:true,get:function(){return timeVOfPos(axisOf(a.id),TS.pos[a.id])},set:function(v){var A=axisOf(a.id);if(A)TS.pos[a.id]=timePos(A,v)}})});
    Object.defineProperty(TS,"_n",{value:axes.length,writable:true,configurable:true,enumerable:false})}return TS}
/* the one writer: an axis's position, and who moved it (TIME_RULES.by). A move with no by is refused (it throws): no surface keeps a
   clock of its own or moves the wall's time unnamed. Returns true when the position changed */
function setTime(axis,v,by){if(TIME_RULES.by.indexOf(by)<0)throw new Error("setTime: who moves the wall's time? ("+axis+", by "+by+")");var A=axisOf(axis);if(!A)return false;
  var TS=timeState(),x=Math.round(timeWrap(A,v)*1000)/1000,was=TS[axis];TS.by=by;if(x===was)return false;TS[axis]=x;TS.at=Date.now();
  emit("timeChanged",{axis:axis,v:x,was:was,by:by});return true}
/* every axis home (⌂ As painted; a tour's end; a long pause); a zoom open closes */
function timeHome(by){if(timeState().zoom)setZoom(null,0,by||"home");((D.wall.time||{}).axes||[]).forEach(function(a){setTime(a.id,axisHome(a),by||"home")})}
/* the zoom's one writer (a highlight's zoom ruler): its id (null closes it) and its position over its stops (fractional between two);
   refuses a move with no by, as setTime does. Returns true when it changed */
function setZoom(id,v,by){if(TIME_RULES.by.indexOf(by)<0)throw new Error("setZoom: who moves the wall's time? (zoom "+id+", by "+by+")");var TS=timeState(),was=TS.zoom,
    H=id?hlOf(id):null,n=H?H.zoom.stops.length-1:0,x=H?Math.round(Math.max(0,Math.min(n,+v||0))*1000)/1000:0,now=H?{id:id,v:x}:null;
  TS.by=by;if(JSON.stringify(was)===JSON.stringify(now))return false;TS.zoom=now;TS.at=Date.now();emit("timeChanged",{axis:"zoom",v:x,was:was,by:by,id:id});return true}
/* ----- the highlights (call 184 c): an axis's events, their place on it, and their zoom rulers ----- */
function axisHighlights(axis){var A=typeof axis==="string"?axisOf(axis):axis;return A&&A.highlights||[]}
function hlOf(id){var out=null;((D.wall.time||{}).axes||[]).forEach(function(a){(a.highlights||[]).forEach(function(h){if(h.id===id)out=h})});return out}
/* the axis position of a year (timeYear's inverse, between the stops either side; clamped to the axis's ends) */
function timeVOf(axis,y){var A=typeof axis==="string"?axisOf(axis):axis;if(!A)return 0;var ys=A.stops.map(stopYear),n=ys.length-1;if(y<=ys[0])return 0;if(y>=ys[n])return n;
  for(var i=0;i<n;i++)if(y<=ys[i+1])return i+(ys[i+1]===ys[i]?0:(y-ys[i])/(ys[i+1]-ys[i]));return n}
/* a highlight's span on its axis: its first and last positions {v0, v1} (a single year: the same position) */
function hlSpanV(axis,h){var f=parseDate(h.span.from),t=parseDate(h.span.to||h.span.from);return{v0:f?timeVOf(axis,f.lo):0,v1:t?timeVOf(axis,t.hi):0}}
/* the zoom's position as two of its stops and a blend (as timeAt does for an axis) */
function zoomAt(h,v){var st=h.zoom.stops,n=st.length-1,x=Math.max(0,Math.min(n,+v||0)),i=Math.min(Math.max(0,n-1),Math.floor(x));if(n<1)return{a:st[0].id,b:st[0].id,k:0,i:0,n:0};
  return{a:st[i].id,b:st[i+1].id,i:Math.round(x),n:n,k:Math.round((x-i)*1000)/1000}}
function zoomStop(h,id){return h.zoom.stops.filter(function(s){return s.id===id})[0]||null}

/* ----- the sweep (call 184 a; TimeRule.Sweep): from one position of an axis to another, the years between them paced so every place's
   Built year (and Lost year) arrives on its own beat, in time order, and the visitor sees the order of time without asking. o {places,
   calm, reduce}. Returns {knots [[t (s), v]], dur_s, events [{y, ids, t}], steps}: the runner moves the axis along the knots, linearly
   between two (Reduce Motion: holds each knot, a cut a beat). No event between: one glide, 0.6-2 s by the distance ----- */
function timeSweep(axis,from,to,o){var A=typeof axis==="string"?axisOf(axis):axis;o=o||{};var R=TIME_RULES.sweep,G0=TIME_RULES.glide_s,d=Math.abs(to-from);
  if(!A||d<0.001)return{knots:[[0,to]],dur_s:0,events:[],steps:!!o.reduce};
  var ya=timeYear(A,from),yb=timeYear(A,to),lo=Math.min(ya,yb),hi=Math.max(ya,yb),fwd=yb>=ya,by={};
  (o.places||[]).forEach(function(p){var b=(p.built||[]).filter(function(y){return isFinite(+y)}),L=placeLost(p),ys=[];if(b.length)ys.push(Math.min.apply(null,b));if(L)ys.push(L.y);
    ys.forEach(function(y){if(y>lo&&y<=hi){(by[y]=by[y]||[]).push(p.id)}})});
  var ev=Object.keys(by).map(Number).sort(function(a,b){return fwd?a-b:b-a}).map(function(y){return{y:y,ids:by[y]}}),pace=o.calm?R.calm:1;
  // (80 → 100 %) Calm: an era at a time: the places whose years fall between the same two stops arrive together, on one beat (the last
  // year of the era in the sweep's direction), so a calm visitor sees the city grow stop by stop, not place by place
  if(o.calm&&ev.length>1){var seg=function(y){var v=timeVOf(A,y),f=Math.floor(v);return v===f&&f>0&&fwd?f-1:f},g=[];
    ev.forEach(function(e){var k=seg(e.y),last=g[g.length-1];if(last&&last.seg===k){last.ids=last.ids.concat(e.ids);last.ys.push(e.y);last.y=e.y}else g.push({y:e.y,ids:e.ids.slice(),ys:[e.y],seg:k})});
    ev=g.map(function(e){return{y:e.y,ids:e.ids,ys:e.ys,era:true}})}
  if(!ev.length){if(o.reduce)return{knots:[[0,to]],dur_s:0,events:[],steps:true};var g=Math.max(G0[0],Math.min(G0[1],d*0.4))*pace;return{knots:[[0,from],[g,to]],dur_s:g,events:[],steps:!!o.reduce}}
  // each event a beat (shorter when many share the longest sweep), the axis just past the event's year at the beat's middle
  var beat=Math.min((o.calm?R.era_s:R.beat_s)*pace,(R.max_s*pace-R.lead_s-R.out_s)/ev.length),t=R.lead_s,knots=[[0,from]],eps=0.02*(fwd?1:-1);
  ev.forEach(function(e,i){var v=Math.max(0,Math.min(A.stops.length-1,timeVOf(A,e.y)+eps));e.t=Math.round((t+beat*(i+0.5))*1000)/1000;knots.push([e.t,Math.round(v*1000)/1000])});
  var dur=Math.round((t+beat*ev.length+R.out_s)*1000)/1000;knots.push([dur,to]);return{knots:knots,dur_s:dur,events:ev,steps:!!o.reduce}}
/* the sweep's position at t (s): linear between two knots; steps (Reduce Motion): the last knot reached */
function sweepAt(sw,t){var K=sw.knots;if(t>=sw.dur_s)return K[K.length-1][1];for(var i=K.length-1;i>=0;i--)if(t>=K[i][0]){if(sw.steps||i===K.length-1)return K[i][1];var a=K[i],b=K[i+1];return a[1]+(b[1]-a[1])*(t-a[0])/Math.max(0.001,b[0]-a[0])}return K[0][1]}
/* is the wall's time away from home on any axis */
function timeAway(){var TS=timeState();return((D.wall.time||{}).axes||[]).some(function(a){return TS[a.id]!==axisHome(a)})}

/* ----- a place through time (PlaceTimeRule): its presence at a year from its Built years and its Lost year ----- */
/* its Lost year: its own (lostIn), else (Today: Gone) the wall's scene year, proposed */
function placeLost(p){if(p.lostIn!=null&&p.lostIn!=="")return{y:+p.lostIn,proposed:false};if(placeToday(p)==="gone"){var e=timeEventYear();return e!=null?{y:e,proposed:true}:null}return null}
/* -> {present, state: "before" | "standing" | "struck" | "gone", built, lostIn}: before its first Built year it waits; at the scene's year
   a place struck (its condition in the upper half of the condition scale: Damaged and worse, Marker Config › Markers › Condition, or
   lost that year) shows its condition; after its Lost year it is gone; a place with no Built year stands at every year */
function placeAt(p,year){var b=(p.built||[]).filter(function(y){return isFinite(+y)}),built=b.length?Math.min.apply(null,b):null,L=placeLost(p),lostIn=L?L.y:null,ev=timeEventYear(),st="standing",
    cs=typeof conditionStep==="function"?conditionStep(p.status):null,hit=!!cs&&cs.i>=Math.floor(cs.n/2);
  if(year==null)return{present:true,state:"standing",built:built,lostIn:lostIn};
  if(built!=null&&year<built)st="before";else if(lostIn!=null&&year>lostIn)st="gone";else if(ev!=null&&year>=ev&&(year===lostIn||hit))st="struck";
  return{present:st!=="before",state:st,built:built,lostIn:lostIn}}

/* ----- When: a tag on content (TimeTag), {axis, stops: [ids]} or {axis, from, to} (dates), read against the state ----- */
/* (round Time 80 %, §5.2) a list of tags fits when every one fits (the lanterns on the 1700 ships: {years until 1755} and {day: dusk,
   night}); a zoom tag {zoom: a highlight's id, stops} fits only while that zoom is open at one of its stops (a use of the morning) */
function whenFits(tag,TS){if(Array.isArray(tag))return tag.every(function(t){return whenFits(t,TS)});if(tag&&tag.zoom){TS=TS||timeState();var Z=TS.zoom,H=Z&&Z.id===tag.zoom?hlOf(Z.id):null;
    return!!H&&(tag.stops||[]).indexOf(H.zoom.stops[zoomAt(H,Z.v).i].id)>=0}
  if(!tag||!tag.axis)return true;var A=axisOf(tag.axis);if(!A)return true;TS=TS||timeState();var v=TS[tag.axis];
  if(tag.stops&&tag.stops.length)return tag.stops.indexOf(A.stops[timeStop(A,v)].id)>=0;
  var y=timeYear(A,v);if(y==null)return true;var f=parseDate(tag.from),t=parseDate(tag.to);return(!f||y>=f.lo)&&(!t||y<=t.hi)}
/* a When against the wall at home (every axis at its home, no zoom): does the content play at rest */
function whenFitsHome(tag){var H={zoom:null};((D.wall.time||{}).axes||[]).forEach(function(a){H[a.id]=axisHome(a)});return whenFits(tag,H)}
/* a When in words, for the Editor: "1500 to 1755", "until 1755", "c. 1700 · Today" */
function whenWords(tag){if(Array.isArray(tag))return tag.map(whenWords).filter(Boolean).join(" and ");if(tag&&tag.zoom){var H=hlOf(tag.zoom);return(tag.stops||[]).map(function(id){var z=H&&zoomStop(H,id);return z?L(z.at):id}).join(" · ")}
  if(!tag||!tag.axis)return"";var A=axisOf(tag.axis);if(tag.stops&&tag.stops.length)return tag.stops.map(function(id){var s=stopOf(A,id);return s?s.date||L(s.name):id}).join(" · ");
  return tag.from&&tag.to?tag.from+" to "+tag.to:tag.to?"until "+tag.to:tag.from?"from "+tag.from:""}

/* the years in a text as a When's date (a block's or a story row's, proposed): "1755", "1500-1580" (its first and last year); "" with none */
function whenFromWords(s){var m=String(s||"").match(/(1[0-9]{3}|20[0-2][0-9])s?/g);if(!m)return"";var ys=m.map(function(x){return parseInt(x,10)}),lo=Math.min.apply(null,ys),hi=Math.max.apply(null,ys);return lo===hi?String(lo):lo+"-"+hi}

/* the Timeline block's lit event at a year: the last event whose date's span starts at or before it (the "Now" event for today); -1
   before the first */
function timeLitIndex(dates,year){var k=-1;(dates||[]).forEach(function(d,i){var p=parseDate(d);if(p&&p.lo<=year)k=i});return k}

/* ----- Depicts: the year a picture shows (a media record's own, else proposed from its caption, its name or its credit) ----- */
function depictsOf(rec){if(!rec)return null;if(rec.depicts)return{date:rec.depicts,span:parseDate(rec.depicts),proposed:false,from:"its own"};
  var src=[["its caption",rec.caption&&rec.caption.en],["its name",rec.name],["its credit",rec.credit&&rec.credit.en]];
  for(var i=0;i<src.length;i++){var s=String(src[i][1]||"");if(/\btoday'?s?\b/i.test(s))return{date:"today",span:parseDate("today"),proposed:true,from:src[i][0]};
    var m=/(c\.\s*)?\b(1[0-9]{3}|20[0-9]{2})s?\b/.exec(s);if(m)return{date:m[0],span:parseDate(m[0]),proposed:true,from:src[i][0]}}return null}

/* ----- the Automatic proposals (3.1 › Time): stops the wall's content implies that the axis lacks. o {places, events [{date, text, src}],
   media}. A date within TIME_RULES.near years of a stop (or inside its span) is that stop; one proposal a year; the hidden ones left out.
   -> [{id, date, name, from: "built" | "timeline" | "media", src, why}] in time order ----- */
function timeProposals(axis,o){var A=typeof axis==="string"?axisOf(axis):axis;if(!A)return[];o=o||{};var hid=(D.wall.time&&D.wall.time.hidden)||[],out=[],seen={};
  var near=function(y){return A.stops.some(function(s){var d=parseDate(s.date);return d&&(d.now?y>=d.y-TIME_RULES.recent:y>=d.lo&&y<=d.hi||Math.abs(y-d.y)<=TIME_RULES.near)})||out.some(function(p){return Math.abs(parseDate(p.date).y-y)<=TIME_RULES.near})};
  var add=function(date,name,from,src,why){var d=parseDate(date);if(!d||d.now)return;var id="p"+Math.round(d.y);if(seen[id]||hid.indexOf(id)>=0||near(d.y))return;seen[id]=1;out.push({id:id,date:String(date),name:name,from:from,src:src,why:why})};
  (o.places||[]).forEach(function(p){(p.built||[]).forEach(function(y){add(String(y),p.name,"built",p.id,"Built")})});
  (o.events||[]).forEach(function(e){add(e.date,e.text,"timeline",e.src||"","a Timeline block")});
  (o.media||[]).forEach(function(r){var d=depictsOf(r);if(d&&r.kind==="picture")add(d.date,T(r.name,r.name),"media",r.id,"what the picture depicts")});
  return out.sort(function(a,b){return parseDate(a.date).y-parseDate(b.date).y})}
/* a proposal accepted: a new stop of importance 3 (Expert's) in the axis's time order; returns its id */
function timeAccept(axis,p){var A=typeof axis==="string"?axisOf(axis):axis,y=parseDate(p.date).y,id="y"+Math.round(y),st={id:id,date:p.date,name:JSON.parse(JSON.stringify(p.name)),imp:3,from:p.from+":"+p.src};
  var i=A.stops.filter(function(s){var d=parseDate(s.date);return d&&d.y<y}).length;A.stops.splice(i,0,st);return id}

/* the acts' fixed rules: Quick's three acts in 40 s; the time control's quiet time after the scene before the tour goes on by itself (the acts'
   stops are the Years axis's: actStops) */
var ACT_RULES={quick_s:40,quick_acts:["c1700","quake","rebuild"],slider_idle_s:25,reveal:0.6,cross_s:2.5};
/* the scene's acts (Places › The wall › On the wall › the scene's Acts): each its seconds per visit length (the quake: the scene's own),
   its shortest, its line, its still's key (stillKey: Calm and Reduce Motion), its slider stop's word, whether it plays on the region, its record (the
   label and How we know), its file (media: a picture record, H7's drafts; none: the code twin) and its forms in words */
(D.wall.scenes||[]).filter(function(s){return s.id==="quake1755"}).forEach(function(sc){sc.actsOn=true;
  sc.acts=[{key:"c1700",name:T("c. 1700 · the wall as it is","c. 1700 · a parede como é"),stop:"ws_stop_1700",at:{quick:4,classic:6,deep:8},min_s:3,line:"ws_act_1700",stillKey:"before",record:"",
      full:"the wall as it is, the panel's own date at the top and act 1's line",fun:"the same, Fun's line",calm:"still 1: the wall c. 1700",reduced:"still 1",still:"the wall as it is"},
    {key:"quake",name:T("The earthquake · 1755","O terramoto · 1755"),stop:"ws_stop_1755",quake:true,stillKey:"cracks",record:"scene_quake1755",
      full:"the earthquake's parts at their own seconds (its rows above)",fun:"Fun's gentle version",calm:"still 2: the cracks and the fall",reduced:"still 2",still:"the cracks and the fall"},
    {key:"rebuild",name:T("The rebuilding · 1758","A reconstrução · 1758"),stop:"ws_stop_1758",at:{quick:16,classic:16,deep:20},min_s:8,region:true,line:"ws_quake_rebuild",stillKey:"arcades",record:"scene_rebuild1758",media:"media:h7_act3_ai_take1",twin:"arcades",grid:true,
      full:"the Praça do Comércio's arcades rise where the palace stood, tile by tile along the grid (its code twin a tinted repaint; a picture record, an engraving recoloured or an AI repaint, in its place)",fun:"the same, Fun's line: built again, stronger",calm:"still 3: the arcades standing",reduced:"still 3",still:"the arcades standing"},
    {key:"today",name:T("Today","Hoje"),stop:"ws_stop_today",at:{classic:12,deep:16},min_s:8,region:true,line:"ws_act_today",stillKey:"today",record:"scene_today",media:"media:h7_act4_today",twin:"today",shows:"both",
      full:"today's river front crossfades in over the region (a photo with its credit; its code twin the square's colours today)",fun:"the same, Fun's line",calm:"still 4: today",reduced:"still 4",still:"today's river front"}]});
var ACT_FORMS=["full","fun","calm","reduced","still"];
/* an act by its key */
function actOf(sc,key){return(sc&&sc.acts||[]).filter(function(a){return a.key===key})[0]||null}
/* the scene with its acts for a visitor (ActsRule): qp the earthquake's own plan (scenePlan); ctx as scenePlan's. Returns a new plan:
   the quake's parts, sounds and quiet shifted after act 1, acts [{key, t0, t1, region, line, record}], dropped acts {key, why}, the
   rebuilding's second (rebuild_s), its length, and Calm's and Reduce Motion's stills (one an act) */
function actsPlan(sc,qp,ctx){if(!sc||!sc.acts||!sc.acts.length||sc.actsOn===false)return qp;var p=JSON.parse(JSON.stringify(qp)),lk=ctx.len==="quick"||ctx.len==="deep"?ctx.len:"classic",acts=[],dropped=[],t=0;
  sc.acts.forEach(function(a){if(lk==="quick"&&ACT_RULES.quick_acts.indexOf(a.key)<0){dropped.push({key:a.key,why:"a Quick visit plays acts 1-3 only"});return}
    var d=a.quake?qp.len_s:+(a.at||{})[lk];if(!a.quake&&!(d>0)){dropped.push({key:a.key,why:"no time at a "+lk+" visit"});return}
    // Quick: act 3 takes what is left of the 40 s (never under its shortest)
    if(lk==="quick"&&a.key==="rebuild")d=Math.max(+a.min_s||0,ACT_RULES.quick_s-t);
    acts.push({key:a.key,t0:Math.round(t*10)/10,t1:Math.round((t+d)*10)/10,region:!!a.region,line:a.line||"",record:a.record||"",quake:!!a.quake});t+=d});
  var q=acts.filter(function(a){return a.quake})[0],off=q?q.t0:0;
  p.parts.forEach(function(x){x.t0+=off;x.t1+=off});p.quietAt+=off;p.sounds.forEach(function(x){if(x.t>=0)x.t+=off});
  p.acts=acts;p.actsDropped=dropped;p.len_s=Math.round(t*10)/10;p.quake_s=[off,off+qp.len_s];var rb=acts.filter(function(a){return a.key==="rebuild"})[0];p.rebuild_s=rb?rb.t0:p.len_s;
  // Calm and Reduce Motion: one still an act, each for its act's span; the quake's sounds fitted into its still's span
  if(p.form!=="full"){var L=p.len_s;p.stills=acts.map(function(a){var A=actOf(sc,a.key);return{key:A.stillKey,act:a.key,t0:a.t0,t1:a.t1}});var qs=p.stills.filter(function(s){return s.act==="quake"})[0];
    p.sounds=qp.sounds.map(function(x){var y=Object.assign({},x);if(y.t>=0&&qs)y.t=qs.t0+(qp.len_s?x.t/qp.len_s:0)*(qs.t1-qs.t0);return y});p.len_s=L}
  return p}
/* the act playing at t (s): its index in plan.acts, else -1 */
function actAt(plan,t){var k=-1;(plan.acts||[]).forEach(function(a,i){if(t>=a.t0)k=i});return k}
/* an act's progress at t: 0 before it, 1 once its reveal is done (act 3: the first reveal share of its span; act 4: its crossfade) */
function actK(plan,key,t){var a=(plan.acts||[]).filter(function(x){return x.key===key})[0];if(!a)return 0;var span=key==="today"?ACT_RULES.cross_s:(a.t1-a.t0)*ACT_RULES.reveal;return Math.max(0,Math.min(1,(t-a.t0)/Math.max(0.01,span)))}
/* the acts' stops: the scene's acts, which are stops of the Years axis, in the axis's order (the time control's ticks after the scene) */
function actStops(sc){var A=axisOf("years");if(!A||!sc||!sc.acts)return[];var keys=sc.acts.map(function(a){return a.key});return A.stops.filter(function(s){return keys.indexOf(s.id)>=0}).map(function(s){return s.id})}

/* ----- the build's check (TimeValidator): every axis has stops, its home among them, each stop a date that reads (a years axis), in
   time order, an importance 1-3 and a name; the scene's acts are stops of the Years axis in its order, each with its forms, its still,
   its tick's word, a time for Classic and Deep (the quake its own) and a region act's record, and Quick's acts 1-3 fit 40 s; a picture
   labelled Today (a Before and After's After) never depicts a year before TIME_RULES.today_from. o {scenes, qlen (the quake's Quick
   length), cards [{where, blocks}], media}. Returns the problems, one line each ----- */
function timeProblems(o){o=o||{};var out=[],T0=D.wall.time||{axes:[]},ids={};
  T0.axes.forEach(function(A){var n="The wall's time › "+(A.name&&A.name.en||A.id);if(ids[A.id])out.push(n+": two axes named "+A.id);ids[A.id]=1;
    if(!A.stops||A.stops.length<2){out.push(n+": fewer than two stops");return}if(stopIndex(A,A.home)<0)out.push(n+": its home ("+A.home+") is not one of its stops");
    var last=-1e9,sid={};A.stops.forEach(function(s){var m=n+" › "+s.id;if(sid[s.id])out.push(m+": two stops with this id");sid[s.id]=1;
      if(!(+s.imp>=1&&+s.imp<=3))out.push(m+": its importance is not 1-3");if(!s.name||!s.name.en||!s.name.pt)out.push(m+": no name in every language");
      if(A.kind==="years"){var d=parseDate(s.date);if(!d){out.push(m+": its date (“"+s.date+"”) has no year");return}if(d.y<last)out.push(m+": out of time order ("+s.date+")");last=d.y}})});
  // (80 → 100 %) one dial per wall: the day is one axis of kind day (a second would ask for a second dial and a second clock of the light)
  if(T0.axes.filter(function(A){return A.kind==="day"}).length>1)out.push("The wall's time: more than one Day axis (a wall has one day, one dial)");
  T0.axes.forEach(function(A){(A.highlights||[]).forEach(function(h){var n="The wall's time › "+(A.name&&A.name.en||A.id)+" › the highlight "+h.id,f=parseDate(h.span&&h.span.from),t=parseDate(h.span&&(h.span.to||h.span.from));
    if(!f||!t){out.push(n+": its span has no year");return}var ys=A.stops.map(stopYear).filter(function(y){return y!=null});if(ys.length&&(f.lo<Math.min.apply(null,ys)||t.hi>Math.max.apply(null,ys)))out.push(n+": its span is off the axis");
    if(!h.name||!h.name.en||!h.name.pt)out.push(n+": no name in every language");var Z=h.zoom;if(!Z||!(Z.stops||[]).length)return;if(Z.stops.length<2)out.push(n+": its zoom has fewer than two stops");
    Z.stops.forEach(function(z){if(!z.at||!z.day||!z.name||!z.name.en||!z.name.pt)out.push(n+" › "+z.id+": no time, day or name in every language");if(!z.still)out.push(n+" › "+z.id+": no still")})})});
  var Y=axisOf("years");(o.scenes||[]).forEach(function(sc){if(!sc.acts)return;var n=(sc.name||sc.id)+" (its acts)",keys=sc.acts.map(function(a){return a.key});
    keys.forEach(function(k){if(!Y||stopIndex(Y,k)<0)out.push(n+" › "+k+": not a stop of the Years axis")});
    if(Y&&actStops(sc).join()!==keys.join())out.push(n+": the acts are not in the Years axis's order ("+keys.join(", ")+")");
    sc.acts.forEach(function(a){ACT_FORMS.forEach(function(f){if(!a[f]||typeof a[f]!=="string")out.push(n+" › "+a.key+": no "+f+" form")});if(!a.stillKey)out.push(n+" › "+a.key+": no still");if(!a.stop)out.push(n+" › "+a.key+": no tick word");
      if(!a.quake)["classic","deep"].forEach(function(k){if(!(+(a.at||{})[k]>=+a.min_s))out.push(n+" › "+a.key+": no "+k+" time of at least "+a.min_s+" s")});if(a.region&&!a.record)out.push(n+" › "+a.key+": no record (its label)")});
    var a1=actOf(sc,"c1700"),rb=actOf(sc,"rebuild");if(a1&&rb&&o.qlen!=null&&+a1.at.quick+o.qlen+(+rb.min_s)>ACT_RULES.quick_s)out.push(n+": Quick's acts 1-3 do not fit "+ACT_RULES.quick_s+" s")});
  return out.concat(timeLabelProblems(o.cards,o.media))}
/* the Depicts label check: a Before and After whose After is labelled Today (or Now) shows a record that depicts the present, never a
   year before TIME_RULES.today_from (the palace's Today was a 1757 engraving of the ruins) */
function timeLabelProblems(cards,media){var out=[],rec=function(ref){var id=String(ref||"").replace(/^media:/,"");return(media||[]).filter(function(r){return r.id===id})[0]||null};
  (cards||[]).forEach(function(c){(c.blocks||[]).forEach(function(b){if(b.kind!=="before_after"||!b.c||!b.c.alabel)return;var lb=b.c.alabel,today=/^(today|now)$/i.test(String(lb.en||"").trim())||/^(hoje|agora)$/i.test(String(lb.pt||"").trim());if(!today)return;
    var r=rec(b.c.after),d=depictsOf(r);if(!r){out.push(c.where+" › "+b.id+": its After (Today) names no record ("+b.c.after+")");return}
    if(!d||!d.span)out.push(c.where+" › "+b.id+": its After is labelled Today, and “"+r.name+"” says no year it depicts (5.1 › Depicts)");
    else if(!d.span.now&&d.span.hi<TIME_RULES.today_from)out.push(c.where+" › "+b.id+": its After is labelled Today, and “"+r.name+"” depicts "+d.date+" (before "+TIME_RULES.today_from+")")})});return out}

/* ===== round Time 80 % (calls 178, 184, 193; study _4.8 A2-A5, L1, W4, C1-C4, J4): the pure rules of the zoom's hours, the day, the
   visitor's real hour and the card's time (Node-tested by tests/test14n; Unity PROPOSED TimeRule.ZoomHour, DayLookRule, SolarRule,
   TimeOfferRule, PlaceTimeRule.LifeLine) ===== */
/* the zoom's hour at v (between two of its stops' hours by the blend): the clock face's hour (Expert's) */
function zoomHour(h,v){var za=zoomAt(h,v),a=zoomStop(h,za.a),b=zoomStop(h,za.b);if(!a||a.h==null)return null;return b&&b.h!=null?Math.round((a.h+(b.h-a.h)*za.k)*1000)/1000:a.h}
/* a clock's hands at an hour (degrees from 12, clockwise): the hour hand and the minute hand */
function clockHands(h){var x=((+h%24)+24)%24;return{h:Math.round((x%12)/12*3600)/10,m:Math.round((x%1)*3600)/10}}
/* the zoom stop playing now ({h (the highlight), stop, i}) or null (no zoom open) */
function zoomNow(TS){TS=TS||timeState();var Z=TS.zoom,H=Z?hlOf(Z.id):null;if(!H)return null;var za=zoomAt(H,Z.v);return{h:H,stop:H.zoom.stops[za.i],i:za.i}}

/* ----- the day's looks (L1; one look system since 80 → 100 % · The wall and Time, _4.11 §9 q9): Dawn, Dusk and Night are looks of the
   effects library's kind "time of day" (core/effects.js D.effects.looks; Library › 5.2 › Looks by kind › Time of day looks), each a grade
   on the wall's copy (blend, its tint (Color32) and strength), a floor (the painting's own darkest blue: the grade never takes the
   painting below it) and its painted parts (the windows' and the lanterns' glows, a mist on the river (Dawn), stars (Night) and a painted
   region patch (Night's: the palace at night, a draft)). Unity DayLookVolume, a URP Volume profile on the wall copy's material, never the
   camera feed. Read only through the resolver (effectResolve: its form decided by the gate, as every look's) ----- */
/* the context the pure rules resolve a look in: the page's (the motion as resolved now), else (Node) the full form */
function dayLookCtx(){return typeof motionNow==="function"&&typeof effectCtxNow==="function"?effectCtxNow():{motion:{},reduced:"fade",fadeMs:0}}
/* the day's fixed rules: a glide's seconds a stop (at least the shortest; Calm slower; Reduce Motion a cut) keep the light under 3
   changes a second; the light a stop changes at most once (a blend between two looks) */
var DAY_RULES={stop_s:0.45,min_s:0.6,calm_x:2,max_hz:3};
/* a time of day look as the wall draws it: its knobs resolved ({id, name, words, grade, floor, glows, mist, stars, patch, fx}), null for
   an id the library lacks or a look of another kind */
function dayLookOf(id){var r=id&&typeof effectResolve==="function"?effectResolve({look:id,cue:"time"},dayLookCtx()):null;if(!r||r.kind!=="time of day")return null;return Object.assign({id:r.id,name:r.name,words:r.words,fx:r.fx},r.o)}
/* the Day axis at v as two looks and a blend: {a, b (the looks, null for the morning: as painted), ka, kb (their strengths), sa, sb} */
function dayBlend(v){var A=axisOf("day");if(!A)return{a:null,b:null,ka:0,kb:0};var t=timeAt(A,v),sa=stopOf(A,t.a),sb=stopOf(A,t.b);
  return{a:sa&&sa.look?dayLookOf(sa.look):null,b:sb&&sb.look?dayLookOf(sb.look):null,ka:Math.round((1-t.k)*1000)/1000,kb:t.k,sa:t.a,sb:t.b}}
/* one painting's pixel under a look at strength k (0..1): the grade (multiply or screen by the tint), then the floor (Night: the
   painting's own darkest blue; the canvas draws it as a lighten with the floor colour at k: max(x, floor)). The rule the wall's drawing
   follows, per pixel; Unity's shader does the same max() */
function dayPixel(p,look,k){if(!look||!(k>0))return p.slice();var g=look.grade,t=g.tint,s=g.k*k,out=p.map(function(c,i){return g.blend==="multiply"?c*(1-s+s*t[i]/255):255-(255-c)*(255-t[i]*s)/255});
  if(look.floor)out=out.map(function(x,i){return x+(Math.max(x,look.floor[i])-x)*k});return out.map(function(x){return Math.round(Math.max(0,Math.min(255,x)))})}
/* a glide on the Day axis from one position to another: its seconds and its light changes a second (each stop passed is one change):
   o {calm, reduce}. Reduce Motion: a cut (one change, 0 s) */
function dayGlidePlan(from,to,o){o=o||{};var n=Math.abs(to-from),ch=Math.max(1,Math.ceil(n-0.001));if(n<0.001)return{dur_s:0,changes:0,hz:0};if(o.reduce)return{dur_s:0,changes:1,hz:0};
  var d=Math.max(DAY_RULES.min_s,n*DAY_RULES.stop_s)*(o.calm?DAY_RULES.calm_x:1);return{dur_s:Math.round(d*100)/100,changes:ch,hz:Math.round(ch/d*100)/100}}

/* ----- the sun (A4; Unity SolarRule): Lisbon's sun at a moment, a NOAA-style formula (the sun's declination and hour angle from the
   days since J2000). -> {elev (degrees), morning, phase: "dawn" | "day" | "dusk" | "night"} ----- */
var SUN_RULES={lisbon:[38.7077,-9.1365],day_deg:6,night_deg:-6};
function sunPhase(date,lat,lon){var r=Math.PI/180,d=date.getTime()/864e5-10957.5,g=(357.529+0.98560028*d)*r,q=280.459+0.98564736*d,Lr=(q+1.915*Math.sin(g)+0.02*Math.sin(2*g))*r,e=(23.439-0.00000036*d)*r,
    ra=Math.atan2(Math.cos(e)*Math.sin(Lr),Math.cos(Lr))/r,dec=Math.asin(Math.sin(e)*Math.sin(Lr)),gmst=((18.697374558+24.06570982441908*d)%24+24)%24,ha=((gmst*15+lon-ra)%360+540)%360-180,
    el=Math.asin(Math.sin(lat*r)*Math.sin(dec)+Math.cos(lat*r)*Math.cos(dec)*Math.cos(ha*r))/r,R=SUN_RULES;
  return{elev:Math.round(el*10)/10,morning:ha<0,phase:el>=R.day_deg?"day":el<R.night_deg?"night":ha<0?"dawn":"dusk"}}
/* (Time, part 2, Lit like now) today's sunset in minutes of the local day (the sun's centre 0.833° under the horizon, the almanac's
   sunset), searched minute by minute from noon; off the local offset from UTC in hours; null when the sun does not set (never here) */
function sunsetMin(date,lat,lon,off){var base=Date.UTC(date.getUTCFullYear(),date.getUTCMonth(),date.getUTCDate())-(off||0)*3600000;
  for(var m=12*60;m<23*60+59;m++){var p=sunPhase(new Date(base+m*60000),lat,lon);if(!p.morning&&p.elev<-0.833)return m}return null}
/* minutes of the day as 17:23 */
function hhmm(m){m=((Math.round(m)%1440)+1440)%1440;return("0"+Math.floor(m/60)).slice(-2)+":"+("0"+m%60).slice(-2)}
/* the venue open at a minute of the day (its Opening hours {open, close}: "10:00", "18:00") */
function venueOpen(min,H){var t=function(s){var q=/^(\d{1,2}):(\d{2})$/.exec(String(s||""));return q?+q[1]*60+ +q[2]:null},a=t(H&&H.open),b=t(H&&H.close);return a!=null&&b!=null&&min>=a&&min<b}
/* the Day axis's stop for a phase of the sun */
function dayStopOfPhase(ph){return{dawn:"dawn",day:"morning",dusk:"dusk",night:"night"}[ph]||"morning"}

/* ----- the offers (A4, A5; Unity TimeOfferRule): never automatic, once a visit, at the one pace (world/time-day.js asks offerPace) ----- */
/* the dates the wall marks (A5): 1 November, the earthquake's anniversary (Expert only, Solemn: sober, once), its stop and its line */
var TIME_OFFERS={real:["dusk","night"],dates:[{md:"11-01",stop:"quake",aud:["expert"],solemn:true,line:"tm_offer_1nov"}]};
/* the visitor's real hour: the Day stop to offer (dusk or night outside, the wall not there already, not offered yet), else null */
function realHourOffer(phase,dayV,said){var st=dayStopOfPhase(phase);if(said||TIME_OFFERS.real.indexOf(st)<0)return null;return timeStop("day",+dayV)===stopIndex("day",st)?null:st}
/* the date's offer (MM-DD, the audience): the day the wall marks, else null; Fun never the anniversary */
function dateOfferOf(md,aud){return TIME_OFFERS.dates.filter(function(x){return x.md===md&&x.aud.indexOf(aud)>=0})[0]||null}

/* ----- time in the card (C1, C4; Unity TimelineEventYearField, QuickFactsLifeLine) ----- */
/* the Years stop an event's date matches (C1's See it on the wall): its span meets the stop's, or the nearest within TIME_RULES.near
   years; "" when none (1875: the markers only) */
function timeStopOfDate(date){var d=parseDate(date),A=axisOf("years");if(!d||!A)return"";var best="",bd=1e9;
  A.stops.forEach(function(s){var p=parseDate(s.date);if(!p||!!p.now!==!!d.now)return;var gap=d.now?0:Math.max(0,p.lo-d.hi,d.lo-p.hi),dy=Math.abs(p.y-d.y);if(gap<=TIME_RULES.near&&dy<bd){bd=dy;best=s.id}});return best}
/* the place's life line (C4): built · lost · today, each a dot with its year (Built's first, Lost's own or proposed); today its state */
function placeLifeLine(p){var b=(p.built||[]).filter(function(y){return isFinite(+y)}),L0=placeLost(p),out=[];if(b.length)out.push({k:"built",y:Math.min.apply(null,b)});
  if(L0)out.push({k:"fall",y:L0.y,proposed:L0.proposed});out.push({k:"today",y:TIME_NOW_Y,state:typeof placeToday==="function"?placeToday(p):""});return out}
/* a guide step's Go to a time (J4: 3.3.8 › a step › On the wall): its own, else its point's tour's by the step's ref (times); since
   80 → 100 % each step its own: the k-th step on one block (k from 0) is kept as ref#k (the first as the ref), and one with none of its
   own takes its block's; its Years stop's id, "" with none */
function stepTimeKey(st,k){return st&&st.ref?(k>0?st.ref+"#"+k:st.ref):""}
function stepTimeOf(st,times,k){var t=st&&(st.onWallTime||times&&(times[stepTimeKey(st,k)]||(k>0?times[st.ref]:null)));t=t?String(t).replace(/^stop:/,""):"";return t&&stopIndex("years",t)>=0?t:""}
