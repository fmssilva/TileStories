/* A route across the wall, played (round P10.0, call 118; study _4.5 §4 T1, T2, T4, §5.1-5.2; Unity, all PROPOSED: RouteRunner over
   WorldTourController, RouteLink, WallRoute's asset in the wall's folder; its pure rules are world/route-plan.js).
   - The routes: D.wall.routes, one record shape (world/route-plan.js): the automatic "A tour of the wall" first (made from the places:
     its stops are never stored, so a new place with a card joins it; the Editor refines it, never writes it first).
   - A stop is the place's own tour on the wall (world/world-tour.js, rounds P9.0-P9.2), started as On tap's Tour starts it, with three
     changes and no second script: its steps trimmed to the stop's budget (the planner, by the visit length's tags, then the budget:
     stepFits.ok), its teaser's words the route's entry (the start, or the arrival at a next stop) and its last line the route's exit
     (the link to the next stop, or the route's end): stepText.answer. The card stays one tap away (the balloon's ⤢ at the same step,
     Back to the wall).
   - The link (T4): the told place becomes the next one while the tour holds at its last line (ui.wt.link): the balloon glides to it on
     its spring, or docks at the screen's edge with its arrow, named "Next along the wall: …" (the ordinary pointer to it steps aside,
     pointers.list); Azu walks along the ledge to it (mascot/walk.js; Reduce Motion: he appears there). Once the next place is in
     view (on the screen, the balloon tied to it) and Azu has arrived, its stop begins. The visitor turns the phone (the Lab's drag, a tap on
     the edge pointer); without the camera the rest view's photo walks there by itself. The Mini's Next goes on at once.
   - A jump to any stop: the Mini's Stops opens the route's list (each stop's picture, name and minutes, Here on the current one); a tap
     goes there by a link.
   - The end: the last stop's last line is the route's end, then the balloon becomes What next? (world/world-tour.js). The route's
     stamps join it in a later round (call 118 b).
   State: D.wall.routes (the author's), ui.route (what plays: {id, len, plan, stops, i, phase stop | link | end, next, keep, cut, entry,
   exit}). */
D.wall.routes=[{id:"wall_tour",from:"places",who:"azu",lengths:["quick","classic"],name:T("A tour of the wall","Uma volta à parede")}];
ui.route=null;
/* the route's spoken lines: Fun's the row's, Expert's a calmer guide's (core/words.js TXAUD: Language · Audience cells) */
["rt_start","rt_arrive","rt_link_right","rt_link_left","rt_link_up","rt_link_down","rt_end"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP["exp:route"]=["Experiences","Routes"];
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routes\\.|"));

/* ----- the record and its plan ----- */
function rtRoute(id){return byId(D.wall.routes,id)}
/* a route's stops: the automatic one's from the places (the cards the Lab has), a written one's its own */
function rtStops(r){return!r?[]:r.from==="places"?routeFromPlaces(D.wall.pois,function(c){return!!POINTS[c]}):(r.stops||[])}
/* the visit length a route plays at: the visitor's; Deep plays Classic's plan until the full planner (P10.2; the Editor's line says so) */
function rtLen(){var l=scopeNow().length;return ROUTE_PACE[l]?l:"classic"}
function rtName(id){var p=placeById(id);return p?L(p.name):id}
/* a line's slots: a name mid-sentence takes its article (core/words.js nameIn), a number as it is */
function rtFill(t,names,nums){(names||[]).forEach(function(n,i){if(n!=null)t=nameIn(t,"{"+i+"}",n)});Object.keys(nums||{}).forEach(function(k){t=t.split("{"+k+"}").join(String(nums[k]))});return String(t).replace(/\s+/g," ").trim()}
/* the seconds a line takes at the voice's speed (guide/autotour.js atSecs: 170 words a minute, 0.7 s between lines) */
function rtSecs(t){return t?atSecs([t],typeof guideSpeed==="function"?guideSpeed():1):0}
/* the entry at stop i (the route's start at the first, else the arrival), the exit after it (the link to `to`, else the route's end) */
function rtEntryLine(stops,i,min){var p=placeById(stops[i].place);if(!i)return rtFill(TXT("rt_start"),[null,null,rtName(stops[0].place)],{0:fmtNum(stops.length),1:fmtNum(min||1)});
  return rtFill(TXT("rt_arrive"),[rtName(p.id)],{1:p?L(p.summary):""})}
function rtLinkLine(from,to){var a=placeById(from),b=placeById(to);return rtFill(TXT("rt_link_"+routeLinkDir(a,b)),[rtName(to)])}
function rtExitLine(stops,i,to){return to!=null&&to<stops.length?rtLinkLine(stops[i].place,stops[to].place):rtFill(TXT("rt_end"),null,{0:fmtNum(stops.length)})}
/* a stop's steps as the planner takes them, for the options ctx (its visit length and audience): the steps a stop plays (the open
   point's tour as it is, another's written tour or the one made from its card), after the visit length's tags, each with its seconds,
   its sentences' seconds, its show (the step the wall acts: its On the wall row, or a stage on the wall its place can carry) and whether
   it asks */
function rtStepsOf(card){var open=ui.m&&ui.m.poi||"painting";if(card===open)return ui.fullSteps||D.tour.guideSteps;var t=atTour(card);return t.src==="written"&&t.written?t.written:atSteps(card)}
function rtItem(st,pt){var m=/^(b|r):(.+)$/.exec(String(st.ref||""));return m?byId(m[1]==="b"?pt.card||[]:pt.story||[],m[2]):null}
function rtText(st,pt){if(st.text)return L(st.text);var r=byId(pt.story||[],String(st.ref||"").slice(2));return r&&r.c?L(r.c.text):""}
function rtShow(st,pt,place){if(st.onWall&&st.onWall!=="none")return true;var it=rtItem(st,pt);if(!it)return false;
  var kind=/^b:/.test(st.ref)?it.kind:(it.slots||[]).some(function(s){return s&&s.before})?"before_after":(it.slots||[]).some(function(s){return s&&s.model})?"model_3d":"",k=BLOCK_KIND[kind],d=k&&k.stage;if(!d)return false;
  var stage=st.where||(D.card.blockDefs[kind]||{}).stage||d.def;if(!stageNeedsWall(stage))return false;
  if(d.needs==="parts")return(place.world.parts||[]).some(function(q){return q.fact!=null});if(d.needs==="model")return!!modelWallOf(place.id);
  if(d.needs==="tile")return!!wsTileOf(place)&&!!(kindWords(it,"inline")||{}).back;return true}
function rtInfos(card,place,ctx){var pt=pointOf(card);return rtStepsOf(card).filter(function(st){return scopeShown(st,ctx)&&scopeShown(rtItem(st,pt),ctx)}).map(function(st){var t=rtText(st,pt),ss=atSentences(t);
  return{id:st.id,act:st.act,secs:rtSecs(t),cuts:ss.map(function(x,i){return rtSecs(ss.slice(0,i+1).join(" "))}),ss:ss,show:rtShow(st,pt,place),ask:st.kind==="request"||st.kind==="quiz"}})}
/* the route planned for a visit length, at the phone's language and audience (each plan is made once for what it is made from) */
var RT_MEMO={};
function rtPlan(r,len){var stops=rtStops(r),ctx=Object.assign(scopeNow(),{length:len}),key;
  try{key=JSON.stringify([r.id,len,ctx.lang,ctx.audience,guideSpeed(),stops,ui.m&&ui.m.poi,D.tour.tours,D.tour.guideSteps,ui.fullSteps,D.words.tx.rt_start,D.words.tx.rt_arrive,D.wall.pois.map(function(p){return[p.id,p.summary,p.name]})])}catch(e){key=""}
  if(key&&RT_MEMO[key])return RT_MEMO[key];
  var mk=function(min){return routePlan(stops,len,{steps:function(st){return rtInfos(st.card,placeById(st.place),ctx)},entry:function(i){return rtSecs(rtEntryLine(stops,i,min))},link:function(i){return rtSecs(rtExitLine(stops,i,i+1))}})};
  // the start line says the minutes: planned once with a guess, then with the minutes it came to
  var p=mk(1);if(!p.later)p=mk(p.min);p.stops&&p.stops.forEach(function(s,i){s.ctx=ctx;s.i=i});if(key){if(Object.keys(RT_MEMO).length>40)RT_MEMO={};RT_MEMO[key]=p}return p}
/* a stop's cut lines (its first sentences kept), by step id */
function rtCuts(card,place,ctx,trim){var inf=rtInfos(card,place,ctx),out={};Object.keys(trim.cut).forEach(function(id){var x=inf.filter(function(s){return s.id===id})[0];if(x)out[id]=x.ss.slice(0,trim.cut[id]).join(" ")});return out}

/* ----- the runner ----- */
function rtOn(){return!!ui.route}
/* the stop's tour is the one playing now (its point open) */
function rtStopNow(){var R=ui.route;return!!R&&R.i>=0&&(ui.m&&ui.m.poi||"painting")===R.stops[R.i].card}
/* start a route (Explore › Tours, the Editor's demo, the console): o.at a stop to start from, o.pose the camera turned to it (the Lab's
   stand-in for walking to the wall's start) */
function rtStart(id,o){o=o||{};var r=rtRoute(id);if(!r)return false;var stops=rtStops(r);if(!stops.length)return false;rtEndRoute("a new route");if(G.on)stopTour();tapClose();rtListClose(true);
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});var len=rtLen();
  ui.route={id:id,len:len,plan:rtPlan(r,len),stops:stops,i:-1,phase:"stop",why:o.why||""};var k=Math.max(0,Math.min(stops.length-1,+o.at||0));
  if(o.pose&&cameraOn())rtPoseAt(stops[k].place);emit("route.started",id);rtGo(k);return true}
/* a stop begins: its place's tour, as On tap's Tour starts it */
function rtGo(k){var R=ui.route,st=R.stops[k];R.i=k;R.phase="stop";R.next=null;R.starting=true;try{doAction("tour",st.card,"route",st.place)}finally{R.starting=false}emit("route.stop",k)}
/* the trim, the entry and the exit of the stop starting now (before guide/audiences.js filters its steps: the latest joiner runs first) */
on("startTour.before",function(){var R=ui.route;if(!R)return;if(!R.starting){rtEndRoute("another tour started");return}
  var st=R.stops[R.i],pl=placeById(st.place),ctx=Object.assign(scopeNow(),{length:R.len}),min=R.plan.min||1;R.entry=rtEntryLine(R.stops,R.i,min);R.exit=rtExitLine(R.stops,R.i,R.i+1);
  R.trim=routeStopTrim(rtInfos(st.card,pl,ctx),ROUTE_PACE[R.len].stop,{entry:rtSecs(R.entry)});R.keep={};R.trim.keep.forEach(function(id){R.keep[id]=true});R.cut=rtCuts(st.card,pl,ctx,R.trim)});
on("stepFits.ok",function(ok,st){var R=ui.route;return ok&&R&&R.starting&&R.keep?!!R.keep[st.id]:ok});
on("stepText.answer",function(st){var R=ui.route;if(!R||!G.on||!st||!rtStopNow())return;if(st.act==="teaser")return R.entry;if(st.act==="end")return R.exit;if(R.cut&&R.cut[st.id]!=null)return R.cut[st.id]});
/* the stop's last line said: the link to the next stop, or (the last stop) the end: What next? */
on("tourEnd.answer",function(){var R=ui.route;if(!R)return;if(R.phase==="link")return true;if(R.phase!=="stop"||!rtStopNow())return;
  if(R.i>=R.stops.length-1){R.phase="end";return}rtLinkStart(R.i+1);return true});
/* the link: the told place becomes the next stop's, the tour holding at its last line (line: a jump's own link line, said now) */
function rtLinkStart(k,line){var R=ui.route,to=R.stops[k];R.phase="link";R.next=k;R.t0=performance.now();clearTimeout(G.nextT);G.run=(G.run||0)+1;G.waiting=true;
  if(!ui.wt){rtArrive();return}
  // the card open at the stop's end: the wall again, the tour going on there
  if(ui.wt.where==="card"){ui.wt.where="wall";ui.wt.s=null;ui.wt.hop=true;goScreen("main",{stop:"closed"});renderPhone(false)}
  var w=ui.wt;w.link={to:to.place,title:rtFill(TXT("rt_next"),[rtName(to.place)]),lead:TXT("rt_next").split("{0}")[0].replace(/[\s:,·]+$/,"")};w.place=to.place;w.home=null;w.size="caption";w.key="";w.held=false;w.stage=null;w.spotT0=0;w.up=0;wsClear();
  if(line){stopSpeech();G.tpText=line;renderGuide(line);say(line,function(i){markWord(i,null)},function(){})}
  if(w.rest||!cameraOn())rtGlide(to.place);emit("route.link",k);rtTick();wtKick()}
/* each frame of a link: the next place in view (on the screen, the balloon tied to it), Azu arrived, the photo still, the link's beat
   (the long duration) past: its stop begins */
function rtLinkBeat(){return themeMs("--ts-duration-long")||1100}
function rtTick(){var R=ui.route;if(!R||R.phase!=="link")return;requestAnimationFrame(rtTick);if(!ui.wt)return;var p=placeById(R.stops[R.next].place),P=worldToScreen(p.pos.x,p.pos.y),W=ph.offsetWidth,H=ph.offsetHeight,
    az=ph.querySelector(".azwalker.az-wall"),st=ui.wt.look.state;
  // the next place in view: on the screen with its balloon tied to it (in view or edging: the tour plays there), or on the rest view
  R.seen={mid:!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H&&ui.wt.where==="wall"&&(lookAwayTied(st)||st==="lowered"||!!ui.wt.rest),walking:!!(az&&az._walking),glide:!!R.glide};
  if(R.seen.mid&&!R.seen.walking&&!R.seen.glide&&!G.paused&&!R.list&&performance.now()-R.t0>=rtLinkBeat())rtArrive()}
function rtArrive(){var R=ui.route;if(!R||R.phase!=="link")return;var k=R.next;R.arriving=true;try{if(G.on)stopTour()}finally{R.arriving=false}rtGo(k)}
/* the Mini's Next during a link goes on at once; the tour's own move-on waits for the link */
on("next.answer",function(how){var R=ui.route;if(!R||R.phase!=="link")return;if(how==="skip")rtArrive();return true});
/* Previous during a link: back into the stop it left */
on("runStep.before",function(){var R=ui.route;if(!R||R.phase!=="link"||R.arriving||R.starting||!ui.wt)return;var w=ui.wt;w.link=null;w.place=R.stops[R.i].place;w.home=null;w.key="";R.phase="stop";R.next=null});
/* a stop that ends the route: the end's What next? closed, the tour stopped, another tour started, the wall changed */
on("stopTour.after",function(){var R=ui.route;if(!R||R.arriving||R.starting)return;if(R.phase==="end"){ui.route=null;emit("route.ended","end");return}rtEndRoute("the tour stopped")});
function rtEndRoute(why){var R=ui.route;if(!R)return;ui.route=null;rtListClose(true);if(ui.wt&&ui.wt.link){ui.wt.link=null;wtEnd()}emit("route.ended",why)}
/* the photo walks to the next place (the rest view, no camera): the pose glides there, as the visitor walking would */
function rtPoseOf(id){var p=placeById(id),g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;return{x:sx>0?Math.max(0,Math.min(1,(p.pos.x/D.wall.plane.w*g.dw-g.W/2)/sx)):ui.camX,y:sy>0?Math.max(0,Math.min(1,(p.pos.y/D.wall.plane.h*g.dh-g.H*0.42)/sy)):ui.camY}}
function rtPoseAt(id){var q=rtPoseOf(id);ui.camX=q.x;ui.camY=q.y;camTurn(0,0,0)}
function rtGlide(id){var R=ui.route,a={x:ui.camX,y:ui.camY},b=rtPoseOf(id),t0=performance.now(),d=2*(themeMs("--ts-duration-long")||1100);if(motionOf("travel")!=="play"){rtPoseAt(id);return}R.glide=true;
  (function f(now){if(ui.route!==R||R.phase!=="link"){R.glide=false;return}var t=Math.min(1,(now-t0)/d),e=t<.5?2*t*t:1-Math.pow(-2*t+2,2)/2;ui.camX=a.x+(b.x-a.x)*e;ui.camY=a.y+(b.y-a.y)*e;camTurn(0,0,0);if(t<1)requestAnimationFrame(f);else R.glide=false})(t0)}
/* the ordinary pointer to the next stop steps aside: the tour's own edge pointer names it */
on("pointers.list",function(out){var w=ui.wt;if(!w||!w.link)return out;return out.filter(function(o){return o.p.id!==w.link.to})});

/* ----- a jump to any stop: the Mini's Stops, the route's list ----- */
on("dock.miniCtl",function(h,o){if(!rtOn()||!G.on)return h;return h+dkIB("gd-mc rt-listb"+(o||""),{icon:"route",aria:TXT("rt_stops"),attrs:' data-rt="list" aria-expanded="'+!!ui.route.list+'"'})});
function rtListHtml(){var R=ui.route,rows=R.stops.map(function(s,k){var p=placeById(s.place),nm=rtName(s.place),ps=R.plan.stops?R.plan.stops[k]:null;
    return{lead:{crop:tapPicture(p)},title:fmtNum(k+1)+". "+nm,line:ps?fmt(TXT("guide_duration"),fmtNum(Math.max(1,Math.round(ps.secs/60)))):"",trail:{badge:k===R.i?compHtml("badge",{text:TXT("rt_here")}):"",chev:k!==R.i?1:0},
      attrs:' data-rtjump="'+k+'" tabindex="0" aria-label="'+esc(rtFill(TXT("rt_go"),[nm]))+'"'}});
  return compHtml("panel",{kind:"solid",bare:true,hook:"rt-list",attrs:' role="dialog" aria-label="'+TXH("rt_stops")+'"',html:'<div class="rt-lh"><b class="'+compCls("type",["title"])+'">'+TXH("rt_stops")+'</b>'+
    compHtml("iconButton",{icon:"close",kind:"plain",aria:TXT("rt_close"),attrs:' data-rt="close"'})+'</div>'+compHtml("list",{rows:rows})})}
function rtListOpen(){var R=ui.route;if(!R)return;rtListClose(true);R.list=true;if(G.on&&!G.paused)pauseTour();var d=document.createElement("div");d.innerHTML=rtListHtml();ph.appendChild(d.firstChild);renderGuide()}
function rtListClose(quiet){var e=ph.querySelector(".rt-list");if(e)e.remove();var R=ui.route;if(!R||!R.list)return;R.list=false;if(!quiet&&G.on&&G.paused)resumeTour();if(!quiet)renderGuide()}
/* a jump: the link to that stop (from the stop the route is at), its own line said now */
function rtJump(k){var R=ui.route;if(!R)return;rtListClose(true);if(k===R.i&&R.phase==="stop"){if(G.paused)resumeTour();renderGuide();return}
  if(!G.on||R.phase==="end"){rtStart(R.id,{at:k});return}G.paused=false;rtLinkStart(k,rtLinkLine(R.stops[R.i].place,R.stops[k].place))}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rt],[data-rtjump]");if(!t)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.rtjump!=null){feedback("tap");rtJump(+t.dataset.rtjump);return}var k=t.dataset.rt;if(k==="list"){feedback("tap");if(ui.route&&ui.route.list)rtListClose();else rtListOpen()}else if(k==="close")rtListClose()},true);

/* ----- Explore › Tours: the route first (screen/explore.js) ----- */
on("explore.tourRows",function(rows,match){return D.wall.routes.map(function(r){var nm=L(r.name);if(match&&!match(nm))return null;var n=rtStops(r).length,pl=rtPlan(r,rtLen());
  return{lead:{icon:"route"},title:nm,line:rtFill(TXT("rt_explore_line"),null,{0:fmtNum(n),1:fmtNum(pl.min||1)}),trail:{chev:1},attrs:' data-xproute="'+esc(r.id)+'" tabindex="0"'}}).filter(Boolean).concat(rows)});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xproute]");if(!t)return;e.stopPropagation();ui.xpQ="";rtStart(t.dataset.xproute,{why:"explore",pose:true})},true);

/* ----- the voice registry: the route's lines, each audience and visit length it plays at (the start, each arrival, each link between
   two stops, a jump's included, the end, each stop's cut lines) ----- */
on("voice.lines",function(R){D.wall.routes.forEach(function(r){var stops=rtStops(r),nm=L(r.name),O="world/wall-route";R.auds(function(a){var who=AUDN[a]||a;
  r.lengths.forEach(function(len){if(!ROUTE_PACE[len])return;var pl=rtPlan(r,len),at=" ("+(LENGTH_NAMES[len]||len)+", "+who+")";R.add(O,"Routes · "+nm+" · the start"+at,rtEntryLine(stops,0,pl.min));
    pl.stops.forEach(function(s,k){Object.keys(s.trim.cut).length&&Object.values(rtCuts(s.card,placeById(s.place),s.ctx,s.trim)).forEach(function(t){R.add(O,"Routes · "+nm+" · "+rtName(s.place)+" cut to its budget"+at,t)})})});
  stops.forEach(function(s,k){if(k)R.add(O,"Routes · "+nm+" · the arrival at "+rtName(s.place)+" ("+who+")",rtEntryLine(stops,k,1));
    stops.forEach(function(b,j){if(j!==k)R.add(O,"Routes · "+nm+" · the link to "+rtName(b.place)+" ("+who+")",rtLinkLine(s.place,b.place))})});
  R.add(O,"Routes · "+nm+" · the end ("+who+")",rtExitLine(stops,stops.length-1,null))})})});

/* ----- the Editor: Experiences › 6.1 Routes (a list: each route one line, its rows inside; the automatic one first) ----- */
function rtWhoName(k){var w=ROUTE_WHO.filter(function(x){return x.key===k})[0];return w?w.name:k}
/* who leads, as the route plays it now (a leader still to come: Azu leads until it plays, and the Editor says so) */
function rtWhoLine(k){var w=ROUTE_WHO.filter(function(x){return x.key===k})[0];return!w||w.plays?rtWhoName(k)+" leads":w.name+" (later: Azu leads until it plays)"}
function rtMin(s){return Math.max(1,Math.round(s/60))}
function rtPlaysAt(r){return r.lengths.map(function(len){var p=rtPlan(r,len);return(LENGTH_NAMES[len]||len)+" · about "+rtMin(p.secs)+" min"}).join(" · ")}
edList("exp:routes",function(){return D.wall.routes.map(function(r,i){var n=rtStops(r).length;
  return{fo:"route:"+r.id,title:L(r.name),sub:(r.from==="places"?"Automatic · from the places":"Written")+" · "+rtWhoLine(r.who)+" · "+rtPlaysAt(r),count:n+(n===1?" stop":" stops"),cur:i===0}})});
edPart("exp:route",function(){var r=D.wall.routes[0];if(!r)return"";var stops=rtStops(r),P={};r.lengths.forEach(function(len){P[len]=rtPlan(r,len)});
  var whoK=ROUTE_WHO.map(function(w){return w.key}),whoN=ROUTE_WHO.map(function(w){return w.name+(w.plays?"":" · later")}),w=ROUTE_WHO.filter(function(x){return x.key===r.who})[0];
  var h=row("Who leads",pseg("D.wall.routes.0.who",whoK,whoN),"Azu: Azu leads from stop to stop, each stop the place's own tour on the wall, a link between them (Next along the wall, Azu walking ahead). You, in order and You, open: the visitor walks at their own pace (circuits), in the route's order or in any order; they come in a later round, and until then the route plays with Azu leading.")+(w&&!w.plays?rowRo("Plays now","Azu leads until "+w.name+" plays (a later round)","A leader still to come: the route plays with Azu leading meanwhile (no silent fallback)."):"")+
    rowRo("Made from",r.from==="places"?"the places with a card, one stop per card (its own place first), left to right along the wall":"its own stops","The automatic route is made from the places: a new place with a card joins it by itself. The author refines it; Make it mine (a written copy) comes with written routes.")+
    rowRo("Plays at",rtPlaysAt(r)+" · Deep · Classic's plan until the full planner","Its length for each visit length, as planned for the scope bar's audience and language: each stop's telling and its link. Deep's own pace comes with the full planner.");
  stops.forEach(function(s,k){var bits=r.lengths.map(function(len){var x=P[len].stops[k],tr=x.trim;return(LENGTH_NAMES[len]||len)+" about "+rtMin(x.secs)+" min ("+tr.keep.length+" steps"+(Object.keys(tr.cut).length?", one cut at a sentence end":"")+(tr.over?", its show alone over the budget":"")+")"});
    h+=rowRo(fmtNum(k+1)+". "+rtName(s.place),bits.join(" · "),"Its budget is the visit length's (a stop's telling at most: "+r.lengths.map(function(len){return(LENGTH_NAMES[len]||len)+" "+ROUTE_PACE[len].stop+" s"}).join(", ")+"). The place's own tour shrinks to fit: the visit length's tags first, then its steps in order while they fit, the first that does not fit cut at a sentence end, the step the wall acts always kept. Shown as a result: nothing is set here; tag a step (Places › the POI › Guide script) to change what plays.")});
  return h+row("Try",'<button class="del" type="button" data-rttry="'+esc(r.id)+'">Play it on the wall</button>',"Plays the route on the wall at the scope bar's visit length, from its first stop.")+ownbar("exp:route")+ownPanels("exp:route")});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rttry]");if(!t)return;e.stopPropagation();rtStart(t.dataset.rttry,{why:"the Editor",pose:true})},true);
rowDemos({"D.wall.routes.0.who":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",pose:true})},ring:".wtour|.gdock"}});
