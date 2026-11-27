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
   Round P10.1 (call 121, study _4.5.1 §4, §8): the flexible route. rtStart plans from where the visitor stands (visitorAlongWall: the
   nearest stop, the nearer end, then the other end on a long wall; the author's order on a short one), never posing the camera; each
   stop's end goes to the plan's next (routeNext, planned again from where the visitor stands), a jump (the Mini's Stops, a tap on a
   stop's marker) plans again with that stop next; the start line says where it starts and what is behind, with "From the beginning"
   on the balloon. It never plans in the middle of a stop and never says "recalculating": the line and the pointer simply change.
   A detour, Stop, a long pause and a walk-off hold the route (world/route-resume.js); the line on the wall (world/route-way.js).
   Unity, PROPOSED: RouteRunner holds a RouteState and asks RoutePlanner at those moments only.
   Round P10.2 (calls 121 c, f, 123 d; study _4.5.1 §4.2 rule 6, §5): Deep plays at its own pace; each visit length's telling at most is
   App › 1.1's row (D.app.times.<len>.stopS); Classic and Deep fill a stop with the card's deeper parts (Tell me more) up to that budget;
   each time it plans, the plan is made to fit the time left (routeFit: the visit length's minutes less the minutes since the visit's
   first route began, and its stops at most): the stops shrink first, then named stops are dropped and OFFERED (world/route-choices.js),
   never silently; the start line, Explore and the strip say the plan's honest minutes; the walk is timed at the visitor's measured pace
   (their real walks between stops, never a setting); a stop's end goes through route.afterStop (the choices, Skip, Later, the drop
   offer, a crowd: world/route-choices.js, world/route-crowd.js); the route's events are written in the Lab's log.
   State: D.wall.routes (the author's: type, each stop's role), ui.route (what plays: {id, len, plan, stops, i, phase stop | link | end,
   next, keep, cut, entry, exit, state (the planner's RouteState: done, partial, order, at, why, plans)}). */
/* type: List (flexible) or Story (kept; T7, a later round); roles: a stop's Role by its place (Opens, Finale, Opens and ends; none) */
D.wall.routes=[{id:"wall_tour",from:"places",who:"azu",type:"list",roles:{},lengths:["quick","classic","deep"],name:T("A tour of the wall","Uma volta à parede")}];
ui.route=null;
/* the Lab's clock for the route's timeouts (the preview bar's +2 min while a route plays or is held; Lab only): ms added to the phone's */
LAB.rtClock=0;
/* the route's spoken lines: Fun's the row's, Expert's a calmer guide's (core/words.js TXAUD: Language · Audience cells) */
["rt_start","rt_arrive","rt_link_right","rt_link_left","rt_link_up","rt_link_down","rt_end","rt_start_here","rt_start_on","rt_from_start","rt_back","rt_late"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP["exp:route"]=["Experiences","Routes"];
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routes\\.|"));

/* ----- the record and its plan ----- */
function rtRoute(id){return byId(D.wall.routes,id)}
/* a route's stops: the automatic one's from the places (the cards the Lab has), a written one's its own */
function rtStops(r){return!r?[]:r.from==="places"?routeFromPlaces(D.wall.pois,function(c){return!!POINTS[c]}):(r.stops||[])}
/* the visit length a route plays at: the visitor's (round P10.2: Deep at its own pace) */
function rtLen(){var l=scopeNow().length;return ROUTE_PACE[l]?l:"classic"}
/* a visit length's pace: its telling at most (App › 1.1's row, else the token) and its link's walk token */
function rtPace(len){var t=D.app.times[len]||{},p=ROUTE_PACE[len]||ROUTE_PACE.classic;return{stop:+t.stopS>0?+t.stopS:p.stop,walk:p.walk}}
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
  return{id:st.id,act:st.act,secs:rtSecs(t),cuts:ss.map(function(x,i){return rtSecs(ss.slice(0,i+1).join(" "))}),ss:ss,show:rtShow(st,pt,place),ask:st.kind==="request"||st.kind==="quiz",deep:rtDeepSecs(st,ctx)}})}
/* a step's deeper part (Tell me more, guide/tell-more.js: a written step's More, else what the card's tour left out), in seconds */
function rtDeepSecs(st,ctx){if(!D.guide.tmOn||typeof tmDeepOf!=="function")return 0;var d=tmDeepOf(st,ctx&&ctx.lang);return d&&d.text?rtSecs(d.text):0}
/* the route planned for a visit length, at the phone's language and audience (each plan is made once for what it is made from) */
var RT_MEMO={};
function rtPlan(r,len){var stops=rtStops(r),ctx=Object.assign(scopeNow(),{length:len}),key;
  try{key=JSON.stringify([r.id,len,ctx.lang,ctx.audience,guideSpeed(),stops,ui.m&&ui.m.poi,D.tour.tours,D.tour.guideSteps,ui.fullSteps,D.words.tx.rt_start,rtWall(),r.roles,D.words.tx.rt_arrive,D.wall.pois.map(function(p){return[p.id,p.summary,p.name]}),D.app.times,D.guide.tmOn,rtPaceNow()])}catch(e){key=""}
  if(key&&RT_MEMO[key])return RT_MEMO[key];
  // round P10.1: the walk between two stops from the measured metres at 0.5 m/s once the wall's scale is verified, else the token
  var w=rtWall(),ps=rtPS(r,stops),pc=rtPaceNow(),walk=function(i){return w.verified&&ps[i+1]?routeWalkSecs(ps[i+1].m-ps[i].m,pc):null};
  var mk=function(min){return routePlan(stops,len,{pace:rtPace(len),steps:function(st){return rtInfos(st.card,placeById(st.place),ctx)},entry:function(i){return rtSecs(rtEntryLine(stops,i,min))},link:function(i){return rtSecs(rtExitLine(stops,i,i+1))},walk:walk})};
  // the start line says the minutes: planned once with a guess, then with the minutes it came to
  var p=mk(1);if(!p.later)p=mk(p.min);p.stops&&p.stops.forEach(function(s,i){s.ctx=ctx;s.i=i});if(key){if(Object.keys(RT_MEMO).length>40)RT_MEMO={};RT_MEMO[key]=p}return p}
/* a stop's cut lines (its first sentences kept), by step id */
function rtCuts(card,place,ctx,trim){var inf=rtInfos(card,place,ctx),out={};Object.keys(trim.cut).forEach(function(id){var x=inf.filter(function(s){return s.id===id})[0];if(x)out[id]=x.ss.slice(0,trim.cut[id]).join(" ")});return out}

/* ----- the flexible plan (round P10.1): the planner's stops, where the visitor stands, the words that say the plan ----- */
function rtNow(){return Date.now()+(+LAB.rtClock||0)}
function rtRole(r,place){var v=(r&&r.roles||{})[place];return v==="opens"||v==="finale"||v==="both"?v:""}
/* the planner's stops: each place's metres along the wall (world/route-way.js rtWall: the scale), its author's index and its Role; with
   secs (o.secs), each visit length's planned telling and the stop's value (round P10.2: what the time-left fit reads) */
function rtPS(r,stops,o){var w=rtWall(),SS=stops||rtStops(r),P={};if(o&&o.secs)(r.lengths||[]).forEach(function(len){P[len]=rtPlan(r,len)});
  return SS.map(function(s,i){var p=placeById(s.place),x={id:s.place,idx:i,m:routeMetres(p.pos,w),role:rtRole(r,s.place)};
    if(o&&o.secs){x.secs={};ROUTE_LENS.forEach(function(len){var q=P[len]||P.classic||P.quick,st=q&&q.stops?q.stops[i]:null;x.secs[len]=st?st.secs:0});x.value=rtValue(p)}return x})}
/* a place's worth for the time-left drop (routeValue): its level, one of the visitor's interests (its category), never seen on an
   earlier visit (the place's saved tour place) */
function rtValue(p){var m=/(\d)/.exec(String(p.level||"")),ints=(P.profile&&P.profile.interests)||[];return routeValue(m?+m[1]:2,!!p.category&&ints.indexOf(p.category)>=0,false)}
/* ----- the time left and the measured pace (round P10.2) ----- */
/* the visit's clock: round P10.4, it starts at the wall's welcome (world/wall-welcome.js, visitClock); a route starts it only when no welcome
   has (a page opened mid-visit, the welcome Off); the Lab's +2 min moves it */
ui.rtVisitT0=0;ui.rtWalks=[];
/* the time left (s) for a visit length: its minutes less the minutes since the visit began */
function rtLeft(len){var t=D.app.times[len]||{},m=+t.minutes||0;if(!m)return null;var used=ui.rtVisitT0?(rtNow()-ui.rtVisitT0)/1000:0;return Math.max(0,m*60-used)}
function rtCap(len){var n=+(D.app.times[len]||{}).stops;return n>0?n:null}
/* the visitor's walking pace (m/s): measured from their real walks between stops (routePace), 0.5 m/s until one is measured */
function rtPaceNow(){return routePace(ui.rtWalks)}
/* the fit's context for a route (routeReduce's ctx.fit): the visit length, the time left, its stops at most, a link line's seconds and
   the walk (metres at the measured pace once the scale is verified, else the length's token) */
function rtFitCtx(R){var w=rtWall(),r=rtRoute(R.id),st=R.stops,one=st.length>1?rtSecs(rtLinkLine(st[0].place,st[1].place)):0;
  return{len:R.len,left:rtLeft(R.len),cap:rtCap(R.len),linkS:one,walkTok:w.verified?null:rtPace(R.len).walk,floor:rtFloor(r)}}
/* the time left's floor (call 126 b): the route's Quick plan (about 4 min on the Lab's wall); however late, a short, whole route is offered */
function rtFloor(r){var q=r&&ROUTE_PACE.quick?rtPlan(r,"quick"):null;return q&&q.secs>0?q.secs:0}
/* where the visitor stands (m along the wall), or null without the camera (the rest view: the author's order) */
function rtHere(){var v=visitorAlongWall();return v==null?null:v*rtWall().lengthM}
/* lite: without each length's seconds and the fit (the every-half-second check of a walk past the next stop only asks whether to plan) */
function rtCtx(R,here,lite){var r=rtRoute(R.id),ps=rtPS(r,R.stops,lite?null:{secs:true}),hub=ps.filter(function(s){return s.role==="both"})[0];return{stops:ps,kind:routeKind(r),here:here,now:rtNow(),hubM:hub?hub.m:null,pace:rtPaceNow(),fit:lite?null:rtFitCtx(R)}}
function rtIdx(R,place){for(var i=0;i<R.stops.length;i++)if(R.stops[i].place===place)return i;return-1}
/* a route's version: its Type and its stops (a saved place of another version starts again) */
function rtVer(r,stops){return JSON.stringify([r.type||"list",(stops||rtStops(r)).map(function(s){return s.place})])}
/* the side a place lies on from another along the wall, and its word ("right" / "left"; in PT "para a direita") */
function rtSide(ps,a,b){var x=ps.filter(function(s){return s.id===a})[0],y=ps.filter(function(s){return s.id===b})[0];return x&&y&&y.m<x.m?-1:1}
function rtDirWord(d){return TXT(d<0?"rt_dir_left":"rt_dir_right")}
/* the start line for a plan (order: the places in turn): From the beginning's own; the author's order from its first place, the P10.0 line;
   else "You're right by {first}, so let's begin here" and, with places on both sides, "{second} is just behind you, then we'll walk {way}" */
function rtStartWords(r,stops,order,why,min,fromStart){var n=fmtNum(stops.length),m=fmtNum(min||1),ps=rtPS(r,stops),f=order[0];if(!f)return"";
  if(fromStart)return rtFill(TXT("rt_from_start"),[null,null,rtName(f)],{0:n,1:m});
  if(order.length<2||f===stops[0].place&&why==="in order")return rtFill(TXT("rt_start"),[null,null,rtName(f)],{0:n,1:m});
  var d1=rtSide(ps,f,order[1]),both=order.slice(2).some(function(id){return rtSide(ps,f,id)!==d1});
  return both?rtFill(TXT("rt_start_here"),[null,null,rtName(f),rtName(order[1])],{0:n,1:m,4:rtDirWord(-d1)}):rtFill(TXT("rt_start_on"),[null,null,rtName(f)],{0:n,1:m,3:rtDirWord(d1)})}
/* round P10.4 (study _4.5.1 §4.2 "Late joiner"): a visitor starting late in the visit (under half its minutes left, routeLate) hears the time
   left honestly, with the fitted plan's places: "We've got about 8 minutes left, so let's make them count! 4 places, and the first is …" */
function rtStartLine(R,min){var lt=R.from||R.notice?null:routeLate(rtLeft(R.len),+(D.app.times[R.len]||{}).minutes),o=R.state.order;
  if(lt&&o.length)return rtFill(TXT("rt_late"),[null,null,rtName(o[0])],{0:fmtNum(lt.min),1:fmtNum(o.length)});
  return(R.notice?TXT("sv_changed")+" ":"")+rtStartWords(rtRoute(R.id),R.stops,R.state.order,R.state.why,min,R.from==="start")}
/* the plan's honest minutes (round P10.2): what the fit came to (the stops left at their budgets, the links, the walks), else the plan's */
function rtMinNow(R){return R&&R.state&&R.state.secs>0?Math.max(1,Math.round(R.state.secs/60)):R&&R.plan&&R.plan.min||1}
/* the arrival after Continue (a stop not cut): "Welcome back! On we go: {place}. {summary}" */
function rtBackLine(place){var p=placeById(place);return rtFill(TXT("rt_back"),[rtName(place)],{1:p?L(p.summary):""})}
/* the stop's exit: the link to the plan's next place, or the route's end */
function rtExitTo(from,to,n){return to?rtLinkLine(from,to):rtFill(TXT("rt_end"),null,{0:fmtNum(n)})}

/* ----- the runner ----- */
function rtOn(){return!!ui.route}
/* the stop's tour is the one playing now (its point open) */
function rtStopNow(){var R=ui.route;return!!R&&R.i>=0&&(ui.m&&ui.m.poi||"painting")===R.stops[R.i].card}
/* start a route (Explore › Tours, the Editor's demo, the console): planned from where the visitor stands (round P10.1: no pose); o.from
   "start" From the beginning (planned from its first place); o.at a stop to start at (a jump); o.pose the camera turned to the first stop
   (the Editor's Play it on the wall only: the Lab's stand-in for walking there) */
function rtStart(id,o){o=o||{};var r=rtRoute(id);if(!r)return false;var stops=rtStops(r);if(!stops.length)return false;var notice=rtChangedNotice(id);rtEndRoute("a new route");if(G.on)stopTour();tapClose();rtListClose(true);
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});var len=rtLen();ui.rtVisitT0=visitClock(ui.rtVisitT0,"route",rtNow());
  ui.route={id:id,len:len,plan:rtPlan(r,len),stops:stops,i:-1,phase:"stop",why:o.why||"",from:o.from||"",notice:notice};var R=ui.route;
  var ctx=rtCtx(R,o.from==="start"?rtPS(r,stops)[0].m:rtHere());R.state=routeReduce({id:id,ver:rtVer(r,stops),len:len},{type:"start"},ctx);
  if(o.at!=null){R.state=routeReduce(R.state,{type:"jump",id:stops[Math.max(0,Math.min(stops.length-1,+o.at))].place},ctx);R.state.phase="stop"}
  var k=rtIdx(R,R.state.at);if(o.pose&&cameraOn())rtPoseAt(stops[k].place);emit("route.started",id);rtLog("route_started",R,rtName(stops[k].place)+", about "+rtMinNow(R)+" min");
  // round P10.3: the visitor leads, or a story starts away from its first stop: route.begin (world/route-lead.js) answers; else Azu's first stop
  if(o.at!=null||firstAnswer("route.begin",R,k,o)!==true)rtGo(k);return true}
/* a stop begins: its place's tour, as On tap's Tour starts it */
function rtGo(k){var R=ui.route,st=R.stops[k],pt=R.state.partial[st.place],from=null;R.i=k;R.phase="stop";R.next=null;R.starting=true;R.cutRun=null;R.resumed=null;R.state.at=st.place;R.state.phase="stop";
  // a stop cut earlier (routeCutState: partial): within 2 min back to its sentence (guide/controls.js's G.startWord), later "Where we were: …" first
  if(pt&&pt.step){var within=rtNow()-pt.t<=ROUTE_FLEX.sentence_s*1000;from={id:pt.step};R.resumed=within?"sentence":"recap";if(within)G.startWord=pt.k||0;else G.svRecap={id:pt.step,text:svRecapOf(st.card,pt.step)}}
  try{doAction("tour",st.card,"route",st.place,from)}finally{R.starting=false}rtSave(R);emit("route.stop",k);rtLog("route_stop",R,rtName(st.place)+" ("+((R.state.budget||{})[st.place]||R.len)+")")}
/* the trim, the entry and the exit of the stop starting now (before guide/audiences.js filters its steps: the latest joiner runs first) */
on("startTour.before",function(){var R=ui.route;if(!R)return;if(!R.starting){rtSuspend("detour","another tour");return}
  // round P10.1: the first stop says the start (where it starts, what is behind), a stop after Continue the welcome back, else the arrival;
  // its exit names the plan's next (planned again at its end, never in its middle)
  var st=R.stops[R.i],pl=placeById(st.place),ctx=Object.assign(scopeNow(),{length:R.len}),min=rtMinNow(R);R.entry=firstAnswer("route.entry",R,st.place)||(!R.played?rtStartLine(R,min):R.back?rtBackLine(st.place):rtEntryLine(R.stops,R.i,min));
  // the exit: the link to the plan's next, or the end; a feature may say another (the choices, Later at the end: route.exit)
  R.saidNext=R.state.order[1]||null;R.exitKind=R.saidNext?"link":"end";R.exit=rtExitTo(st.place,R.saidNext,R.stops.length);var ex=firstAnswer("route.exit",R,st.place,R.saidNext);if(ex){R.exit=ex.line;R.exitKind=ex.kind}R.played=true;R.back=false;
  // round P10.2: the stop's budget is its visit length's telling, or a shorter one when the time left shrank it (routeFit); Classic and
  // Deep fill it with the deeper parts (R.deep: said after their step's line, guide/tell-more.js tm.auto)
  var bl=(R.state.budget||{})[st.place]||R.len,inf=rtInfos(st.card,pl,ctx);R.budgetLen=bl;R.trim=routeStopTrim(inf,rtPace(bl).stop,{entry:rtSecs(R.entry),deep:bl!=="quick"});R.keep={};R.trim.keep.forEach(function(id){R.keep[id]=true});R.deep={};(R.trim.deep||[]).forEach(function(id){R.deep[id]=true});R.cut=rtCuts(st.card,pl,ctx,R.trim);
  // what the cut rule reads (routeCutState): each kept step's seconds, the entry's, the stop's show
  R.secs={};inf.forEach(function(s){R.secs[s.id]=s.secs});R.entrySecs=rtSecs(R.entry);R.showId=(inf.filter(function(s){return s.show&&R.keep[s.id]&&s.act!=="teaser"&&s.act!=="end"})[0]||{}).id||null});
/* a route's stop starting is never the POI tour's own saved place: the route keeps its own (world/route-resume.js) */
on("sv.noSave",function(){var R=ui.route;return R&&R.starting?true:undefined});
on("stepFits.ok",function(ok,st){var R=ui.route;return ok&&R&&R.starting&&R.keep?!!R.keep[st.id]:ok});
on("stepText.answer",function(st){var R=ui.route;if(!R||!G.on||!st||!rtStopNow())return;if(st.act==="teaser")return R.entry;if(st.act==="end")return R.exit;if(R.cut&&R.cut[st.id]!=null)return R.cut[st.id]});
/* a kept step's deeper part follows its line by itself (Classic and Deep filled to their budget) */
on("tm.auto",function(st){var R=ui.route;if(R&&G.on&&st&&R.deep&&R.deep[st.id]&&rtStopNow())return true});
/* the stop's last line said: the link to the next stop, or (the last stop) the end: What next? */
on("tourEnd.answer",function(){var R=ui.route;if(!R)return;if(R.phase==="link")return true;if(R.phase!=="stop"||!rtStopNow())return;
  // the stop done: planned again from where the visitor stands; the link to the plan's next (its own line when the plan changed)
  var st=R.stops[R.i];R.state=routeReduce(R.state,{type:"stopEnded",id:st.place},rtCtx(R,rtHere()));rtSave(R);return rtAfterStop(R)||undefined});
/* after a stop (its end, or a choice made there): a feature may hold the route there first (route.afterStop: the drop offer, Later on
   the way, the choices, a crowd; each answers once and calls this again), then the link to the plan's next, else the end (false: the
   caller ends the tour: rtTourEnd) */
function rtAfterStop(R){if(ui.route!==R)return true;var nx=routeNext(R.state);if(firstAnswer("route.afterStop",R,nx)===true)return true;if(!nx){R.phase="end";return false}
  var cur=R.stops[R.i].place,line=R.linkLine||(R.exitKind!=="link"||nx!==R.saidNext?rtLinkLine(cur,nx):null);R.linkLine=null;rtLinkStart(rtIdx(R,nx),line);return true}
/* the tour's end reached from a choice (End here, the last stop skipped): the route's end, then What next? (world/world-tour.js) */
function rtTourEnd(){var R=ui.route;if(R)R.phase="end";var st=D.tour.guideSteps[D.tour.guideSteps.length-1];if(G.on)firstAnswer("tourEnd.answer",st)}
/* the link: the told place becomes the next stop's, the tour holding at its last line (line: a jump's own link line, said now) */
function rtLinkStart(k,line){var R=ui.route,to=R.stops[k];if(firstAnswer("route.link",R,k,line)===true)return;R.phase="link";R.next=k;R.t0=performance.now();clearTimeout(G.nextT);G.run=(G.run||0)+1;G.waiting=true;
  // the walk measured from here (round P10.2): where the visitor stands and when, read again on arrival
  R.walk0={here:rtHere(),t:rtNow(),rest:!!(ui.wt&&ui.wt.rest)||!cameraOn()};
  if(!ui.wt){rtArrive();return}
  // the card open at the stop's end: the wall again, the tour going on there
  if(ui.wt.where==="card"){ui.wt.where="wall";ui.wt.s=null;ui.wt.hop=true;goScreen("main",{stop:"closed"});renderPhone(false)}
  var w=ui.wt;w.link={to:to.place,name:rtFill(TXT("rt_next"),[rtName(to.place)]),lead:TXT("rt_next").split("{0}")[0].replace(/[\s:,·]+$/,""),far:wallFar(to.place)};w.link.title=w.link.name+(w.link.far?" "+w.link.far:"");w.place=to.place;w.home=null;w.size="caption";w.key="";w.held=false;w.stage=null;w.spotT0=0;w.up=0;wsClear();
  if(line){stopSpeech();G.tpText=line;renderGuide(line);say(line,function(i){markWord(i,null)},function(){})}
  if(w.rest||!cameraOn())rtGlide(to.place);emit("route.link",k);if(!R.tickOn){R.tickOn=true;rtTick(R)}wtKick()}
/* each frame of a link: the next place in view (on the screen, the balloon tied to it), Azu arrived, the photo still, the link's beat
   (the long duration) past: its stop begins */
function rtLinkBeat(){return themeMs("--ts-duration-long")||1100}
/* one frame loop per route (round P10.2: a link started again, by a crowd, a skip or a walk past the next stop, never adds a second
   loop: loops that multiplied with each new link slowed the page until it stopped answering) */
function rtTick(R0){var R=ui.route;if(!R||R!==R0||R.phase!=="link"){if(R0)R0.tickOn=false;return}requestAnimationFrame(function(){rtTick(R0)});if(!ui.wt)return;rtLinkMoved(R);if(ui.route!==R||R.phase!=="link")return;var p=placeById(R.stops[R.next].place),P=worldToScreen(p.pos.x,p.pos.y),W=ph.offsetWidth,H=ph.offsetHeight,
    az=ph.querySelector(".azwalker.az-wall"),st=ui.wt.look.state;
  // the next place in view: on the screen with its balloon tied to it (in view or edging: the tour plays there), or on the rest view
  R.seen={mid:!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H&&ui.wt.where==="wall"&&(lookAwayTied(st)||st==="lowered"||!!ui.wt.rest),walking:!!(az&&az._walking),glide:!!R.glide};
  if(R.seen.mid&&!R.seen.walking&&!R.seen.glide&&!G.paused&&!R.list&&performance.now()-R.t0>=rtLinkBeat())rtArrive()}
/* during a link: the pointer's distance follows the visitor; a walk past the next stop on its far side (1.5 m) plans again and the link
   turns to the new next, with its own line (routeReduce's moved; every half second) */
function rtLinkMoved(R){var w=ui.wt;if(w&&w.link){var f=wallFar(w.link.to);if(f!==w.link.far){w.link.far=f;w.link.title=(w.link.name||w.link.title)+(f?" "+f:"");w.key=""}}var t=performance.now();if(t-(R.movedT||0)<500)return;R.movedT=t;
  var h=rtHere(),s2=routeReduce(R.state,{type:"moved"},rtCtx(R,h,true));if(s2.plans===R.state.plans)return;s2=routeReduce(R.state,{type:"moved"},rtCtx(R,h));R.state=s2;var nx=routeNext(s2);if(nx&&nx!==R.stops[R.next].place)rtLinkStart(rtIdx(R,nx),rtLinkLine(R.stops[R.i].place,nx))}
function rtArrive(){var R=ui.route;if(!R||R.phase!=="link")return;var k=R.next;rtWalkMeasured(R);R.arriving=true;try{if(G.on)stopTour()}finally{R.arriving=false}rtGo(k)}
/* a real walk between two stops (the camera live, the scale verified, at least 1 m, the photo not gliding): metres and seconds, kept
   for the visit (routePace reads them) */
function rtWalkMeasured(R){var w0=R.walk0,h=rtHere();R.walk0=null;if(!w0||w0.rest||w0.here==null||h==null||!rtWall().verified||R.glide||!cameraOn()||ui.wt&&ui.wt.rest)return;var m=h-w0.here,s=(rtNow()-w0.t)/1000;
  if(Math.abs(m)>=ROUTE_FLEX.walk_min_m&&s>0){ui.rtWalks.push({m:m,s:s});if(ui.rtWalks.length>20)ui.rtWalks.shift()}}
/* the Mini's Next during a link goes on at once; the tour's own move-on waits for the link */
on("next.answer",function(how){var R=ui.route;if(!R||R.phase!=="link")return;if(how==="skip")rtArrive();return true});
/* Previous during a link: back into the stop it left */
on("runStep.before",function(){var R=ui.route;if(!R||R.phase!=="link"||R.arriving||R.starting||!ui.wt)return;var w=ui.wt;w.link=null;w.place=R.stops[R.i].place;w.home=null;w.key="";R.phase="stop";R.next=null});
/* a stop that ends the route: the end's What next? closed, the tour stopped, another tour started, the wall changed */
on("stopTour.after",function(){var R=ui.route;if(!R||R.arriving||R.starting||R.phase==="lead")return;if(R.phase==="end"){ui.route=null;rtDrop(R.id);emit("route.ended","end");var done=!R.abandon&&R.state.done.length>0;rtLog(done?"route_completed":"route_abandoned",R,R.endWhy||fmtNum(R.state.done.length)+" of "+fmtNum(R.stops.length)+" stops");
  // round P10.7 (G7): a route walked to its end gives its stamp (screen/album.js)
  if(done)emit("route.completed",R.id,R.state.done.length);return}rtSuspend(R.holdKind||"detour",R.holdWhy||"the tour stopped")});
/* the route's end for good: End, its last stop, a new route (round P10.1: a detour, Stop, a long pause or a walk-off hold it instead);
   its saved place goes */
function rtEndRoute(why){var R=ui.route,H=ui.routeHeld;ui.routeHeld=null;rtOfferHide();if(R||H)rtDrop((R||H).id);if(R||H)rtLog("route_abandoned",R||H,"at "+rtName(rtAtStop(R||H))+" · "+why);if(!R){if(H)emit("route.ended",why);return}ui.route=null;rtListClose(true);if(ui.wt&&ui.wt.link){ui.wt.link=null;wtEnd()}emit("route.ended",why)}
/* ----- the route's events in the Lab's log (round P10.2; the work plan's RQ3: circuit completion, logged passively): route_started,
   route_stop, route_skipped, route_completed, route_abandoned with its stop. The Lab writes them in the guidance's log (Guide › 7.6 ›
   Log); Unity, PROPOSED: the analytics logger's events of the same names ----- */
function rtAtStop(R){var st=R.state||{};return R.i>=0&&R.stops[R.i]?R.stops[R.i].place:st.at||st.last||(R.stops[0]||{}).place}
function rtLog(name,R,what){if(typeof gdLog!=="function")return;var r=rtRoute(R.id);gdLog("route",name+" · "+(r?L(r.name):R.id)+(what?" · "+what:""))}
/* the photo walks to the next place (the rest view, no camera): the pose glides there, as the visitor walking would */
function rtPoseOf(id){var p=placeById(id),g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;return{x:sx>0?Math.max(0,Math.min(1,(p.pos.x/D.wall.plane.w*g.dw-g.W/2)/sx)):ui.camX,y:sy>0?Math.max(0,Math.min(1,(p.pos.y/D.wall.plane.h*g.dh-g.H*0.42)/sy)):ui.camY}}
function rtPoseAt(id){var q=rtPoseOf(id);ui.camX=q.x;ui.camY=q.y;camTurn(0,0,0)}
function rtGlide(id){var R=ui.route,a={x:ui.camX,y:ui.camY},b=rtPoseOf(id),t0=performance.now(),d=2*(themeMs("--ts-duration-long")||1100);if(motionOf("travel")!=="play"){rtPoseAt(id);return}R.glide=true;
  (function f(now){if(ui.route!==R||R.phase!=="link"&&R.phase!=="lead"){R.glide=false;return}var t=Math.min(1,(now-t0)/d),e=t<.5?2*t*t:1-Math.pow(-2*t+2,2)/2;ui.camX=a.x+(b.x-a.x)*e;ui.camY=a.y+(b.y-a.y)*e;camTurn(0,0,0);if(t<1)requestAnimationFrame(f);else R.glide=false})(t0)}
/* the ordinary pointer to the next stop steps aside: the tour's own edge pointer names it */
on("pointers.list",function(out){var w=ui.wt;if(!w||!w.link)return out;return out.filter(function(o){return o.p.id!==w.link.to})});

/* ----- a jump to any stop: the Mini's Stops, the route's list ----- */
on("dock.miniCtl",function(h,o){if(!rtOn()||!G.on)return h;return h+dkIB("gd-mc rt-listb"+(o||""),{icon:"route",aria:TXT("rt_stops"),attrs:' data-rt="list" aria-expanded="'+!!ui.route.list+'"'})});
/* each stop the one place row (world/places.js placeRow, round P10.7b): numbered, its minutes as its line, Here on the stop it is at */
function rtListHtml(){var R=ui.route,rows=R.stops.map(function(s,k){var p=placeById(s.place),nm=rtName(s.place),ps=R.plan.stops?R.plan.stops[k]:null;
    return placeRow(p,{num:k+1,line:ps?fmt(TXT("guide_duration"),fmtNum(Math.max(1,Math.round(ps.secs/60)))):"",badge:k===R.i?compHtml("badge",{text:TXT("rt_here")}):"",chev:k!==R.i,
      attrs:' data-rtjump="'+k+'" tabindex="0" aria-label="'+esc(rtFill(TXT("rt_go"),[nm]))+'"'})});
  return compHtml("panel",{kind:"solid",bare:true,hook:"rt-list",attrs:' role="dialog" aria-label="'+TXH("rt_stops")+'"',html:'<div class="rt-lh"><b class="'+compCls("type",["title"])+'">'+TXH("rt_stops")+'</b>'+
    compHtml("iconButton",{icon:"close",kind:"plain",aria:TXT("rt_close"),attrs:' data-rt="close"'})+'</div>'+compHtml("list",{rows:rows})})}
function rtListOpen(){var R=ui.route;if(!R)return;rtListClose(true);R.list=true;if(G.on&&!G.paused)pauseTour();var d=document.createElement("div");d.innerHTML=rtListHtml();ph.appendChild(d.firstChild);renderGuide()}
function rtListClose(quiet){var e=ph.querySelector(".rt-list");if(e)e.remove();var R=ui.route;if(!R||!R.list)return;R.list=false;if(!quiet&&G.on&&G.paused)resumeTour();if(!quiet)renderGuide()}
/* a jump: the link to that stop (from the stop the route is at), its own line said now */
function rtJump(k){var R=ui.route;if(!R)return;rtListClose(true);if(R.phase==="lead"){rtWake(k);return}if(k===R.i&&R.phase==="stop"){if(G.paused)resumeTour();renderGuide();return}
  if(!G.on||R.phase==="end"){rtStart(R.id,{at:k});return}var ctx=rtCtx(R,rtHere()),to=R.stops[k].place;
  if(R.phase==="stop"&&rtStopNow())R.state=routeReduce(R.state,{type:"stopCut",id:R.stops[R.i].place,run:rtRun(R)},ctx);R.state=routeReduce(R.state,{type:"jump",id:to},ctx);rtSave(R);
  G.paused=false;rtLinkStart(k,rtLinkLine(R.stops[R.i].place,to))}
/* what was heard of the stop playing now (routeCutState's run): the steps passed and the share of the line said, its show, its step and sentence */
function rtRun(R){var steps=D.tour.guideSteps,i=Math.max(0,G.i),w=(G.words||[]).length,hk=G.hl&&G.hl.k>=0?G.hl.k:-1,f=w?Math.min(1,(hk+1)/w):0,heard=0,showAt=-1,cur=steps[i];
  steps.forEach(function(s,j){var sec=s.act==="teaser"?R.entrySecs||0:(R.secs||{})[s.id]||0;if(j<i)heard+=sec;else if(j===i)heard+=sec*f;if(s.id===R.showId)showAt=j});
  var rec=cur&&/^(recap|intro)$/.test(cur.act),at=rec?steps[i+1]:cur;
  return{show:!R.showId||showAt>=0&&(showAt<i||showAt===i&&f>=0.9),heard:heard,kept:R.trim?R.trim.secs:0,entryOnly:!cur||cur.act==="teaser",step:at&&!/^(teaser|recap|intro)$/.test(at.act)?at.id:null,k:!rec&&hk>=0?sentenceStart(hk):0}}
/* a tap on the wall during a route (world.tap): a stop's marker is a jump, another place a detour (the route held, its On tap opens);
   the stop playing now, nothing */
on("world.tap",function(p){var R=ui.route;if(!R||!p||R.phase==="end")return;var k=rtIdx(R,p.id);
  if(R.phase==="lead"){if(k>=0){rtWake(k);return true}rtSuspend("detour","another place");tapOpen(p.id);return true}
  if(k>=0){if(!(k===R.i&&R.phase==="stop"))rtJump(k);return true}
  if(!G.on)return;R.holdKind="detour";R.holdWhy="another place";stopTour();tapOpen(p.id);return true});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rt],[data-rtjump]");if(!t)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.rtjump!=null){feedback("tap");rtJump(+t.dataset.rtjump);return}var k=t.dataset.rt;if(k==="list"){feedback("tap");if(ui.route&&ui.route.list)rtListClose();else rtListOpen()}else if(k==="close")rtListClose()},true);

/* ----- Explore › Tours: the route first (screen/explore.js) ----- */
on("explore.tourRows",function(rows){return D.wall.routes.map(function(r){var nm=L(r.name),n=rtStops(r).length,pl=rtPlan(r,rtLen()),of=rtHeldOffer(r.id);
  return{lead:{icon:"route"},title:nm,line:of?of.label:rtFill(TXT("rt_explore_line"),null,{0:fmtNum(n),1:fmtNum(rtHonestMin(r))}),trail:{chev:1},attrs:' data-xproute="'+esc(r.id)+'"'+(of?' data-xpcont="1"':"")+' tabindex="0"'}}).filter(Boolean).concat(rows)});
/* round P10.1: no pose (the route starts where the visitor stands); a held route's row continues it */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xproute]");if(!t)return;e.stopPropagation();findReset();if(t.dataset.xpcont){rtContinue(t.dataset.xproute);return}rtStart(t.dataset.xproute,{why:"explore"})},true);

/* ----- the voice registry: the route's lines, each audience and visit length it plays at (the start, each arrival, each link between
   two stops, a jump's included, the end, each stop's cut lines) ----- */
/* round P10.4: the late joiner's start, each place first, at 5, 8 and 10 minutes left, the route's places */
on("voice.lines",function(R){D.wall.routes.forEach(function(r){var stops=rtStops(r),nm=L(r.name),O="world/wall-route";R.auds(function(a){var who=AUDN[a]||a;
  stops.forEach(function(s){[5,8,10].forEach(function(m){R.add(O,"Routes · "+nm+" · a late joiner, "+m+" min left, first "+rtName(s.place)+" ("+who+")",rtFill(TXT("rt_late"),[null,null,rtName(s.place)],{0:fmtNum(m),1:fmtNum(stops.length)}))})})})})});
on("voice.lines",function(R){D.wall.routes.forEach(function(r){var stops=rtStops(r),nm=L(r.name),O="world/wall-route";R.auds(function(a){var who=AUDN[a]||a;
  r.lengths.forEach(function(len){if(!ROUTE_PACE[len])return;var pl=rtPlan(r,len),at=" ("+(LENGTH_NAMES[len]||len)+", "+who+")";R.add(O,"Routes · "+nm+" · the start"+at,rtEntryLine(stops,0,pl.min));
    pl.stops.forEach(function(s,k){Object.keys(s.trim.cut).length&&Object.values(rtCuts(s.card,placeById(s.place),s.ctx,s.trim)).forEach(function(t){R.add(O,"Routes · "+nm+" · "+rtName(s.place)+" cut to its budget"+at,t)})})});
  stops.forEach(function(s,k){if(k)R.add(O,"Routes · "+nm+" · the arrival at "+rtName(s.place)+" ("+who+")",rtEntryLine(stops,k,1));
    stops.forEach(function(b,j){if(j!==k)R.add(O,"Routes · "+nm+" · the link to "+rtName(b.place)+" ("+who+")",rtLinkLine(s.place,b.place))})});
  R.add(O,"Routes · "+nm+" · the end ("+who+")",rtExitLine(stops,stops.length-1,null));
  // round P10.1: the start from each stop on the real wall (where it starts, what is behind, the way), From the beginning, the welcome back
  r.lengths.forEach(function(len){if(!ROUTE_PACE[len])return;var pl=rtPlan(r,len),at=" ("+(LENGTH_NAMES[len]||len)+", "+who+")",ps=rtPS(r,stops).map(function(s){return Object.assign({},s,{m:s.m/rtWall().lengthM*ROUTE_FLEX.real_m})});
    R.add(O,"Routes · "+nm+" · From the beginning"+at,rtStartWords(r,stops,stops.map(function(s){return s.place}),"in order",pl.min,true));
    ps.forEach(function(s){var o=routeOrder(ps,{kind:routeKind(r),here:s.m});if(o.why!=="in order"||o.order[0]!==stops[0].place)R.add(O,"Routes · "+nm+" · the start by "+rtName(s.id)+at,rtStartWords(r,stops,o.order,o.why,pl.min,false))})});
  stops.forEach(function(s){R.add(O,"Routes · "+nm+" · back at "+rtName(s.place)+" ("+who+")",rtBackLine(s.place))})})})});

/* a route's honest minutes before it starts (round P10.2): its plan from where the visitor stands, made to fit the time left */
function rtHonestMin(r){var stops=rtStops(r);if(!stops.length)return 1;var R={id:r.id,len:rtLen(),stops:stops},s=routeReduce({id:r.id,len:R.len},{type:"start"},rtCtx(R,rtHere()));return Math.max(1,Math.round((s.secs||rtPlan(r,R.len).secs)/60))}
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
  var h=row("Who leads",pseg("D.wall.routes.0.who",whoK,whoN),"Azu: Azu leads from stop to stop, each stop the place's own tour on the wall, a link between them (Next along the wall, Azu walking ahead). You, in order (a circuit): between two stops the balloon folds away and the visitor walks at their own pace; the line on the wall and the edge pointer lead to the plan's next, and a stop wakes on arrival (its place held in the middle of the view for 1.2 s), then its tour plays. You, open (C4): every place not yet seen may wake, in any order; the pointer and the line go to the nearest one not yet seen and the strip ticks the places seen. Unity: RouteLeadRule, OpenCircuitRule (PROPOSED).")+
    row("Type",pseg("D.wall.routes.0.type",["list","story"],["List","Story"]),"List: the order is flexible (it starts where the visitor stands and may drop stops when time is short). Story (T7): the author's order is kept, nothing is ever dropped (when time is short its stops shrink and the plan says how far over it is), and it starts at its first stop: away from it, Azu offers Walk there (the line and the pointer lead, the stop wakes on arrival) or Start here on the picture (the first stops play on the wall's photo until the story reaches the visitor's part of the wall, then live). Unity: WallRoute.type (PROPOSED).")+(w&&!w.plays?rowRo("Plays now","Azu leads until "+w.name+" plays (a later round)","A leader still to come: the route plays with Azu leading meanwhile (no silent fallback)."):"")+
    rowRo("Made from",r.from==="places"?"the places with a card, one stop per card (its own place first), left to right along the wall":"its own stops","The automatic route is made from the places: a new place with a card joins it by itself. The author refines it; Make it mine (a written copy) comes with written routes.")+
    rowRo("Order",rtOrderLine(r),"Derived, never set (call 121, Q9 a): Type: Story keeps the author's order (a later round: T7); Who leads: You, open makes it free; otherwise flexible: each time it plans (the start, a stop's end, a jump, back from a detour) the stops left are ordered by the walking, plus 2 s a link against the author's order, plus a long first walk counted double. On the long wall the visitor starts at the nearest stop, goes to the nearer end, then the other end; on a short wall the author's order holds. For the report: "+(function(t){return"circuit_type "+t.circuit_type+", entry_point_strategy "+t.entry_point_strategy+", traversal_rule "+t.traversal_rule+", completion_rule "+t.completion_rule})(routeTaxonomy(r))+". Unity: RoutePlanner (PROPOSED).")+
    rowRo("From here",rtFromHere(r),"The plan for the scope bar's visitor standing where the preview's camera is (pan the wall to move them): its order, why, and its minutes. It changes as the preview moves; nothing is set here.")+
    rowRo("Plays at",rtPlaysAt(r),"Its length for each visit length, as planned for the scope bar's audience and language: each stop's telling (up to the visit length's telling at most, App › 1.1; Classic and Deep filled with the deeper parts, Tell me more) and its link. While it plays, the plan is made to fit the time left: the stops shrink first, then named stops are offered as dropped (a story never drops).");
  stops.forEach(function(s,k){var bits=r.lengths.map(function(len){var x=P[len].stops[k],tr=x.trim;return(LENGTH_NAMES[len]||len)+" about "+rtMin(x.secs)+" min ("+tr.keep.length+" steps"+(Object.keys(tr.cut).length?", one cut at a sentence end":"")+(tr.over?", its show alone over the budget":"")+")"});
    var rk=rtRole(r,s.place)||"none";
    h+=row(fmtNum(k+1)+". "+rtName(s.place),seg("@D.wall.routes.0.roles."+s.place,["none","opens","finale","both"],["—","Opens","Finale","Opens and ends"],rk)+'<span class="uses">'+esc(bits.join(" · "))+'</span>',"Its Role, in place (call 121, Q9 a): — the planner places it; Opens comes first, wherever the visitor stands; Finale comes last, even when it costs a walk back (the climax holds its place: Branch and Bottleneck); Opens and ends comes first and the route walks back to it at the end (Hub and Spoke). A pinned stop is never moved or dropped for time. Its minutes per visit length are a result, shown beside. Its budget is the visit length's (a stop's telling at most, App › 1.1: "+r.lengths.map(function(len){return(LENGTH_NAMES[len]||len)+" "+rtPace(len).stop+" s"}).join(", ")+"). The place's own tour shrinks to fit: the visit length's tags first, then its steps in order while they fit, the first that does not fit cut at a sentence end, the step the wall acts always kept. Shown as a result: nothing is set here; tag a step (Places › the POI › Guide script) to change what plays.")});
  return h+pipe("expRoute.rows","",r)+rowRo("The route's rules",rtRulesLine(),"Global tokens in code (call 121: no per-route override), shown so the author knows them: the walking pace, the story weight, the first walk's weight, when a cut stop counts as seen, and every timeout of a detour, a pause and a walk-off. Unity: RoutePlanner's constants.")+
    row("Try",'<button class="del" type="button" data-rttry="'+esc(r.id)+'">Play it on the wall</button> <button class="del" type="button" data-rttry="'+esc(r.id)+'" data-rthere="1">Try from here</button>',"Play it on the wall: from its first stop, the camera turned there. Try from here: as a visitor standing where the preview's camera is (the From here line).")+ownbar("exp:route")+ownPanels("exp:route")});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rttry]");if(!t)return;e.stopPropagation();if(t.dataset.rthere)rtStart(t.dataset.rttry,{why:"the Editor"});else rtStart(t.dataset.rttry,{why:"the Editor",from:"start",pose:true})},true);
/* the Order row, the From here line and the rules line (round P10.1) */
function rtOrderLine(r){var k=routeKind(r);return k==="kept"?"Kept · from Type: Story; it starts at its first stop (away from it: Walk there, or Start here on the picture)":k==="free"?"Free · from Who leads: You, open; the nearest place not yet seen next":"Flexible · from Type: List; starts where the visitor stands"}
function rtFromHere(r){var stops=rtStops(r),here=rtHere(),w=rtWall(),len=rtLen(),R={id:r.id,len:len,stops:stops},s=routeReduce({id:r.id,len:len},{type:"start"},rtCtx(R,here));
  var names=s.order.map(function(id){return nameMid(rtName(id),"en")}),dr=(s.dropped||[]).map(function(id){return nameMid(rtName(id),"en")}),sh=Object.keys(s.budget||{}).filter(function(id){return s.budget[id]!==len}).length;
  // round P10.2: honest minutes: the plan made to fit the time left (the visit length's minutes less the visit's minutes so far)
  return(here==null?"No camera (the rest view): the author's order: ":"From here ("+(w.verified?here.toFixed(1)+" m of "+w.lengthM.toFixed(1)+" m":"the scale not verified: no metres shown")+"): ")+names.join(", ")+" · "+s.why+" · about "+rtMin(s.secs||0)+" min ("+(LENGTH_NAMES[len]||len)+", "+Math.round((rtLeft(len)||0)/60)+" min left"+(sh?", "+sh+" shortened":"")+(dr.length?", for next time: "+dr.join(", "):"")+")"}
function rtRulesLine(){var F=ROUTE_FLEX;return"pace "+F.pace+" m/s · "+F.story+" s a link against the author's order · the first walk counted double · seen at its show and "+Math.round(F.done*100)+" % heard, again from its start under "+Math.round(F.fresh*100)+" % · Continue offered "+F.offer_s+" s, the route dimmed "+F.kept_s/60+" min · a pause or a walk-off stops it after "+F.pause_s/60+" min · back at the sentence within "+F.sentence_s/60+" min · a dwell of "+F.pivot_s+" s turns to that stop · exact for "+F.exact+" stops or fewer"}
rowDemos({"D.wall.routes.0.who":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",from:"start",pose:true})},ring:".wtour|.rt-lead|.gdock"},
  "D.wall.routes.0.type":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".rt-lead|.wtour|.gdock"}});
/* each stop's Role: its demo plays the route from where the preview stands (the line on the wall shows the order) */
(function(){var d={};rtStops(D.wall.routes[0]).forEach(function(s){d["D.wall.routes.0.roles."+s.place]={wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".wtour|.gdock"}});rowDemos(d)})();
/* ----- From the beginning (round P10.1): while a route that started in its middle plays its first stop, a chip on the balloon replays
   the plan from its first place (one tap, no setting) ----- */
on("wt.pic",function(){if(rtFromStartOffered()&&!(ui.wt&&ui.wt.link))return false});
function rtFromStartOffered(){var R=ui.route;return!!R&&R.from!=="start"&&R.phase==="stop"&&!R.state.done.length&&!(R.state.why==="in order"&&R.state.at===R.stops[0].place)&&rtStopNow()}
/* during a link the balloon (the next place in view or at the edge) carries the pointer's distance too, "→ 2 m" (round P10.1, C3) */
on("wt.balloon",function(){var w=ui.wt;if(ui.route&&w&&w.link&&w.link.far)return'<small class="wt-ballfar">'+esc(w.link.far)+'</small>';if(!rtFromStartOffered()||w&&w.link)return;return compHtml("chip",{label:TXT("rt_from_start_chip"),attrs:' data-rt="fromstart"'})});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-rt="fromstart"]');if(!t||!ui.route)return;e.stopPropagation();e.preventDefault();feedback("tap");rtStart(ui.route.id,{why:"From the beginning",from:"start"})},true);
