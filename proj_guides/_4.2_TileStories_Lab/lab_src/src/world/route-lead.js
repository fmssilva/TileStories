/* The visitor leads (round P10.3, call 126 c; study _4.5.1 §4.1, §4.2 rule 8, §5; _4.5 C4, T7; Unity, all PROPOSED: RouteLeadRule and
   OpenCircuitRule over RouteRunner, the wake read from the tracked wall's central place, RouteStoryStart for rule 8).
   - Who leads (Experiences › 6.1 › the route): Azu (the tour: the balloon and Azu walk ahead, world/wall-route.js's link); You, in
     order (a circuit: between two stops the balloon folds away and the visitor walks at their own pace; the line on the wall and the
     edge pointer lead to the plan's next, with its distance; the stop wakes on arrival, its place held in the view's central band for
     1.2 s, and its tour begins with the wake line); You, open (C4: every place not yet seen may wake, in any order; the plan, the
     pointer and the line go to the nearest one not yet seen; the strip and the line tick the places seen).
   - The lead (ui.route.phase "lead"): no tour plays; Main AR's chrome, the line and the strip show the plan; a tap on a stop's marker
     (or its bead, or the Mini's Stops) wakes it at once; a tap on another place is a detour (the route held, as during a stop);
     guidance stays quiet as in a tour (guidance/service.js gdContext's route).
   - Type: Story (T7, rule 8): a story keeps its order and nothing is ever cut from it. Away from its first stop it
     offers Walk there (the lead to that stop, whoever leads: the line and the pointer lead, the stop wakes on arrival) or Start here
     on the picture (the first stops play on the rest view's photo, the links gliding it, until the story reaches the visitor's part
     of the wall, then live). It never starts mid-story. */
["rt_you_start","rt_open_start","rt_wake","rt_lead_next","rt_open_next","rt_story_away"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var LEAD={t:0};
/* the visitor leads this route (You, in order or You, open) */
function rtYouLead(R){var r=R&&rtRoute(R.id);return!!r&&(r.who==="ordered"||r.who==="open")}
/* a route the visitor is leading now (guidance stays quiet: as during a tour) */
function rtLeading(){return!!ui.route&&ui.route.phase==="lead"}
/* the way from the stop just told (or from where the visitor stands) to stop k, as its word ("right" / "left") */
function rtLeadWay(R,k){var ps=rtPS(rtRoute(R.id),R.stops),to=ps[k],from=R.i>=0?ps[R.i].m:rtHere();return rtDirWord(to&&from!=null&&to.m<from?-1:1)}
/* the line that hands the lead to the visitor: You, open names the nearest place not yet seen; else the next place and the way */
function rtLeadLine(R,k){var r=rtRoute(R.id),nm=rtName(R.stops[k].place);if(r.who==="open")return rtFill(TXT("rt_open_next"),[nm]);return rtFill(TXT("rt_lead_next"),[nm],{1:rtLeadWay(R,k)})}

/* ----- the lead: the balloon folds away, the visitor walks; line: said now (undefined: the lead's own line, null: nothing, the stop's
   last line said it) ----- */
function rtLeadStart(k,line){var R=ui.route;if(!R||k<0)return;R.phase="lead";R.next=k;R.leadT0=performance.now();R.wakeW=null;R.played=true;clearTimeout(G.nextT);
  R.walk0={here:rtHere(),t:rtNow(),rest:!cameraOn()};
  if(G.on)stopTour();if(ui.wt){ui.wt.link=null;wtEnd()}
  if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderPhone(false);
  var say0=line===undefined?rtLeadLine(R,k):line;if(say0)rtLeadSay(say0);
  // without the camera (the rest view) the photo walks there by itself, as Azu's link does
  if(!cameraOn())rtGlide(R.stops[k].place);
  emit("route.lead",k);if(typeof worldKick==="function")worldKick()}
/* the lead's words: Azu says them, and the Stop toast's Message by Azu shows them (with the story's chips, which wait for an answer;
   a line alone folds away after the offer's 8 s) */
function rtLeadSay(line,acts){stopSpeech();say(line,function(){},function(){});rtLeadToast(line,acts)}
function rtLeadToast(line,acts){rtLeadHide();var w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"status",hook:"rt-offer rt-lead",actions:acts||[]});var d=w.firstChild;ph.appendChild(d);placeStopUi(d);
  clearTimeout(LEAD.t);if(!acts||!acts.length)LEAD.t=setTimeout(rtLeadHide,ROUTE_FLEX.offer_s*1000)}
function rtLeadHide(){clearTimeout(LEAD.t);ph.querySelectorAll(".rt-lead").forEach(function(x){x.remove()})}
on("route.stop",rtLeadHide);on("route.ended",rtLeadHide);on("route.held",rtLeadHide);

/* ----- the wake: a place that may wake, held in the view's central band for 1.2 s (routeBandPick, routeWake), begins its stop ----- */
function rtLeadTick(){var R=ui.route;if(!R||R.phase!=="lead")return;
  // only on the wall with nothing over it, and a beat after the lead began (the place just told never wakes again at once)
  if(!rtFree()||performance.now()-R.leadT0<rtLinkBeat()){R.wakeW=null;return}
  // the place held in the view's central band (routeBandPick), not only its middle: high or low on the long wall it wakes too
  var r=rtRoute(R.id),ok=routeWakeable(R.state,routeKind(r),rtPS(r,R.stops)),id=ui.view==="main"&&ui.stop==="closed"?routeBandPick(ok.map(function(pid){var p=placeById(pid),s=p?worldToScreen(p.pos.x,p.pos.y):null;
    return{id:pid,x:s?s.x:-1,y:s?s.y:-1,on:!!s&&!s.behind}}),ph.offsetWidth,ph.offsetHeight):null;
  R.wakeW=routeWake(R.wakeW,id,performance.now());if(R.wakeW.woke)rtWake(rtIdx(R,R.wakeW.woke))}
setInterval(rtLeadTick,100);
/* the place a point of the view stands for (the wall's points are the places, named by their card's point when they have one) */
function rtPlaceOfPoint(id){var p=D.wall.pois.filter(function(q){return(q.point||q.id)===id})[0];return p?p.id:null}
/* a stop wakes: the visitor reached it (or tapped it); another than the plan's next becomes the next (the visitor's choice), then its
   tour begins with the wake line */
function rtWake(k){var R=ui.route;if(!R||k<0)return;var id=R.stops[k].place;rtLeadHide();
  if(id!==routeNext(R.state))R.state=routeReduce(R.state,{type:"jump",id:id},rtCtx(R,rtHere()));
  R.woke=!R.picture;R.wakeW=null;rtWalkMeasured(R);emit("route.wake",id);rtGo(k);
  // the story started on the picture: its first stop plays on the rest view's photo
  if(R.picture&&ui.wt&&!ui.wt.rest){ui.wt.restBtn=true;if(typeof wtRestOn==="function")wtRestOn("story")}}
/* the woken stop's first words: the wake line instead of the place's teaser */
on("route.entry",function(R,place){if(!R.woke)return;R.woke=false;var p=placeById(place);return rtFill(TXT("rt_wake"),[rtName(place)],{1:p?L(p.summary):""})});

/* ----- where the visitor leads: the start, a stop's end, Continue ----- */
/* the start: a story away from its first stop asks (rule 8); the visitor leading starts with the lead to the plan's first */
on("route.begin",function(R,k,o){var r=rtRoute(R.id);R.picture=null;
  if(routeKind(r)==="kept"&&o.from!=="start"){var ks=routeKeptStart(routeLeft(rtPS(r,R.stops),R.state),rtHere(),rtSectionM());if(ks){rtStoryAsk(R,rtIdx(R,ks.walkTo));return true}}
  if(!rtYouLead(R))return;var n=fmtNum(R.stops.length),first=rtName(R.stops[k].place);
  rtLeadStart(k,rtFill(TXT(r.who==="open"?"rt_open_start":"rt_you_start"),[null,null,first],{0:n,1:fmtNum(rtMinNow(R))}));return true});
/* a stop's last line, when the visitor leads and the route goes on by itself: the lead's own line (the choices and Ask keep theirs) */
on("route.exit",function(R,place,nx){if(!nx||!rtYouLead(R)||R.picture)return;return{kind:"link",line:rtLeadLine(R,rtIdx(R,nx))}});
/* the link to the next stop: the visitor leads instead (a line given is said as the lead's own line); a story on the picture keeps
   Azu's links, the photo gliding */
on("route.link",function(R,k,line){if(!rtYouLead(R)||R.picture)return;rtLeadStart(k,line===null?null:rtLeadLine(R,k));return true});

/* ----- rule 8: a story away from its first stop ----- */
function rtStoryAsk(R,k){var line=rtFill(TXT("rt_story_away"),[rtName(R.stops[k].place)],{1:rtLeadWay(R,k)});R.storyAsk=true;rtLeadStart(k,null);
  rtLeadSay(line,[{label:TXT("rt_story_walk"),kind:"main",size:"s",width:"full",attrs:' data-rtstory="walk"'},{label:TXT("rt_story_picture"),kind:"soft",size:"s",width:"full",attrs:' data-rtstory="picture"'}]);emit("route.storyAsk",R.stops[k].place)}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rtstory]"),R=ui.route;if(!b||!R)return;e.stopPropagation();e.preventDefault();feedback("tap");R.storyAsk=false;rtLeadHide();
  if(b.dataset.rtstory==="picture"&&R.phase==="lead"){R.picture={here:rtHere()};R.played=false;rtWake(R.next)}},true);
/* the story on the picture reaches the visitor's part of the wall: live again (the camera's own view) */
on("route.stop",function(){var R=ui.route;if(!R||!R.picture||R.picture.here==null||R.i<0)return;var m=rtPS(rtRoute(R.id),R.stops)[R.i].m;
  if(Math.abs(m-R.picture.here)<=rtSectionM()){R.picture=null;if(ui.wt&&ui.wt.rest&&cameraOn()){ui.wt.restBtn=false;wtRestOff()}}});
/* ----- the voice registry: this round's lines, each audience (the start when the visitor leads, from each stop and at each visit length;
   You, open's start and its nearest; the wake at each place; the lead to each place from either side; a story's start away from its
   first stop, from either side) ----- */
on("voice.lines",function(V){D.wall.routes.forEach(function(r){if(rtStoryOf(r))return;var stops=rtStops(r),nm=L(r.name),O="world/route-lead",n=fmtNum(stops.length);if(!stops.length)return;V.auds(function(a){var who=AUDN[a]||a,at=" ("+who+")";
  r.lengths.forEach(function(len){if(!DEPTH_LEVELS[len])return;var mn=fmtNum(rtPlan(r,{level:len}).min),al=" ("+(LENGTH_NAMES[len]||len)+", "+who+")";
    stops.forEach(function(s){var f=rtName(s.place);V.add(O,"Routes · "+nm+" · You lead: the start by "+f+al,rtFill(TXT("rt_you_start"),[null,null,f],{0:n,1:mn}))})});
  stops.forEach(function(s){var f=rtName(s.place),p=placeById(s.place);
    V.add(O,"Routes · "+nm+" · You, open: the start by "+f+at,rtFill(TXT("rt_open_start"),[null,null,f],{0:n}));
    V.add(O,"Routes · "+nm+" · the wake at "+f+at,rtFill(TXT("rt_wake"),[f],{1:p?L(p.summary):""}));
    V.add(O,"Routes · "+nm+" · You, open: the nearest is "+f+at,rtFill(TXT("rt_open_next"),[f]));
    [-1,1].forEach(function(dd){V.add(O,"Routes · "+nm+" · You lead: next "+f+", "+(dd<0?"left":"right")+at,rtFill(TXT("rt_lead_next"),[f],{1:rtDirWord(dd)}))})});
  var s0=rtName(stops[0].place);[-1,1].forEach(function(dd){V.add(O,"Routes · "+nm+" · a story's start away from "+s0+", "+(dd<0?"left":"right")+at,rtFill(TXT("rt_story_away"),[s0],{1:rtDirWord(dd)}))})})})});
