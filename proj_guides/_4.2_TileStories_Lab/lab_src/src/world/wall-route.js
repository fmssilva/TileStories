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
   Round P10.2 (calls 121 c, f, 123 d): the walk is timed at the visitor's measured pace (their real walks between stops, never a
   setting); a stop's end goes through route.afterStop (the choices, Skip, Later, a crowd: world/route-choices.js, world/route-crowd.js);
   the route's events are written in the Lab's log.
   Round P10.7t (calls 143, 145; study _4.6.1 V4, V7, §6.4): the visitor's time, filled block by block (world/route-plan.js routePlan): the
   route plays at a Depth level (a reference: its real time) or a target; each stop keeps its blocks of the fill and its Tell me more parts,
   in the author's order; nothing is shrunk, cut at a sentence or dropped for time (the late joiner, the floor, the budgets and the drop
   offer retired); the times said are the plan's real ones.
   State: D.wall.routes (the author's: type, each stop's role), ui.route (what plays: {id, len, plan, stops, i, phase stop | link | end,
   next, keep, cut, entry, exit, state (the planner's RouteState: done, partial, order, at, why, plans)}). */
/* type: List (flexible) or Story (kept; T7, a later round); roles: a stop's Role by its place (Opens, Finale, Opens and ends; none) */
/* round P10.11 (_4.9 P3, §5.9 S5): the story route "A ship comes in" (Type: Story, its story S5 on 6.4: its stops are the story's links, its
   name the story's: world/story-route.js); its icon (6.1 › Icon) the story's book */
D.wall.routes=[{id:"wall_tour",from:"places",who:"azu",type:"list",roles:{},lengths:["quick","classic","deep"],name:T("A tour of the wall","Uma volta à parede")},
  {id:"ship_route",from:"story",story:"s5_ship",who:"azu",type:"story",roles:{},lengths:["quick","classic","deep"],icon:"bookOpen",topics:["sea","daily"]}];
ui.route=null;
/* the Lab's clock for the route's timeouts (the preview bar's +2 min while a route plays or is held; Lab only): ms added to the phone's */
LAB.rtClock=0;
/* the route's spoken lines: Fun's the row's, Expert's a calmer guide's (core/words.js TXAUD: Language · Audience cells) */
["rt_start","rt_arrive","rt_link_right","rt_link_left","rt_link_up","rt_link_down","rt_end","rt_start_here","rt_start_on","rt_from_start","rt_back"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP["exp:route"]=["Experiences","Routes"];
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routes\\.|"));

/* ----- the record and its plan ----- */
/* round P10.7d: the visitor's own route is not the author's: it joins through routes.visitor (world/route-mine.js), so rtRoute("mine") works
   everywhere a route is read */
/* round P10.11: the automatic topic routes (T3) join through routes.auto (world/route-themes.js) */
function rtRoute(id){return byId(D.wall.routes,id)||firstAnswer("routes.auto",id)||firstAnswer("routes.visitor",id)||null}
/* a route's name: its own words, a story route's its story's (world/story-route.js) */
function rtRouteName(r){return!r?"":r.type==="story"&&r.story&&rtStoryOf(r)?srName(r):L(r.name)}
/* a route's stops: the automatic one's from the places (the cards the Lab has), a written one's its own */
/* (round P10.11: a story route's, its story's links at the visitor's length: world/story-route.js srStops; a topic route's, the places of its
   topic: world/route-themes.js) */
function rtStops(r){return!r?[]:r.from==="places"?routeFromPlaces(D.wall.pois,function(c){return!!POINTS[c]}):rtStoryOf(r)?srStops(r):r.from==="topic"?rthStops(r):(r.stops||[])}
/* the Depth level a route plays at: the visitor's */
function rtLen(){var l=scopeNow().length;return DEPTH_LEVELS[l]?l:"classic"}
function rtName(id){var p=placeById(id);return p?L(p.name):id}
/* a line's slots: a name mid-sentence takes its article (core/words.js nameIn), a number as it is */
function rtFill(t,names,nums){(names||[]).forEach(function(n,i){if(n!=null)t=nameIn(t,"{"+i+"}",n)});Object.keys(nums||{}).forEach(function(k){t=t.split("{"+k+"}").join(String(nums[k]))});return String(t).replace(/\s+/g," ").trim()}
/* the seconds a line takes at the voice's speed (the one estimator, services/voice.js lineSecs) */
function rtSecs(t){return t?lineSecs(t,guideSpeed()):0}
/* the entry at stop i (the route's start at the first, else the arrival), the exit after it (the link to `to`, else the route's end) */
function rtEntryLine(stops,i,min,n){var p=placeById(stops[i].place);if(!i)return rtFill(TXT("rt_start"),[null,null,rtName(stops[0].place)],{0:fmtNum(n||stops.length),1:fmtNum(min||1)});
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
/* a stop's told steps for the planner (routeUnits' shape) at ctx (its Depth level, language and audience): each step's importance (its
   own, else its block's or row's), its line's seconds (the one estimator), whether it asks, its after-gesture line or a flipped card's
   back, its scene (the scene's length at each level) and its Tell me more (its importance and seconds) */
function rtInfos(card,place,ctx){var pt=pointOf(card);return rtStepsOf(card).filter(function(st){return stepShown(st,rtItem(st,pt),ctx)}).map(function(st){var t=rtText(st,pt),it=rtItem(st,pt),
    sc=st.onWall&&st.onWall!=="none"?byId(D.wall.scenes||[],st.onWall):null,dp=rtDeepSecs(st,ctx),ft=st.kind==="request"&&st.request&&st.request.on==="flip"&&it?L((kindWords(it,"inline")||{}).back||""):"";
  return{id:st.id,act:st.act,imp:stepImp(st,it),secs:rtSecs(t),show:rtShow(st,pt,place),ask:st.kind==="request"||st.kind==="quiz",after:rtSecs(st.after?L(st.after):"")+rtSecs(ft),
    scene:sc&&sc.len?{quick:+sc.len.quick||0,classic:+sc.len.classic||0,deep:+sc.len.deep||0}:null,more:dp>0?{imp:scopeMoreImp(/^b:/.test(st.ref||"")&&it&&!st.more?it:st),secs:dp}:null}})}
/* a step's deeper part (Tell me more, guide/tell-more.js: a written step's More, else what the card's tour left out), in seconds */
function rtDeepSecs(st,ctx){if(!D.guide.tmOn||typeof tmDeepOf!=="function")return 0;var d=tmDeepOf(st,ctx&&ctx.lang);return d&&d.text?rtSecs(d.text):0}
/* the route planned for what the visitor wants (want: {level}, {target} s or {notch}; a level's name alone is {level}; round P10.7d: want.out
   the places the visitor took out with the place bar, which tell nothing and walk nothing), at the phone's language and audience; each plan
   is made once for what it is made from. The stops' worth for the fill: each place's rank and value */
var RT_MEMO={};
function rtPlan(r,want,own){if(typeof want==="string"||want==null)want={level:want||rtLen()};var stops=own||rtStops(r),ctx=Object.assign(scopeNow(),{length:"deep"}),key;
  try{key=JSON.stringify([r.id,want,ctx.lang,ctx.audience,guideSpeed(),stops,ui.m&&ui.m.poi,D.tour.tours,D.tour.guideSteps,ui.fullSteps,D.words.tx.rt_start,rtWall(),r.roles,D.words.tx.rt_arrive,D.wall.pois.map(function(p){return[p.id,p.summary,p.name,p.level]}),D.wall.levels,D.guide.tmOn,rtPaceNow(),cameraOn(),P.profile.interests,D.wall.tags])}catch(e){key=""}
  if(key&&RT_MEMO[key])return RT_MEMO[key];
  var mk=function(min){return routePlan(stops,want,rtPlanOpts(r,stops,want.out,min,ctx))};
  // the start line says the minutes: planned once with a guess, then with the minutes it came to
  var p=mk(1);p=mk(p.min);p.stops.forEach(function(s,i){s.ctx=ctx;s.i=i});if(key){if(Object.keys(RT_MEMO).length>40)RT_MEMO={};RT_MEMO[key]=p}return p}
/* the planner's options for stops in a given order (rtPlan's, and round P10.7d's refill of the places to come in the order they play):
   each stop's told steps, its entry and exit lines, its walk, its worth; out the places taken out (they tell and walk nothing); min the
   minutes the start line says */
function rtPlanOpts(r,stops,out,min,ctx){ctx=ctx||Object.assign(scopeNow(),{length:"deep"});out=out||[];
  // the walk: the measured metres at the visitor's pace once the wall's scale is verified, else 12 s a link (ROUTE_FLEX.walk_s); no camera: none
  var w=rtWall(),ps=rtPS(r,stops),pc=rtPaceNow(),cam=cameraOn(),walk=function(i){return!cam?0:w.verified&&ps[i+1]?routeWalkSecs(ps[i+1].m-ps[i].m,pc):null},vals={};
  stops.forEach(function(s){var p=placeById(s.place);vals[s.place]={rank:levelRank(p),value:rtValue(p)}});
  var isOut=function(i){return out.indexOf(stops[i].place)>=0},nIn=stops.length-stops.filter(function(s,i){return isOut(i)}).length;
  return{th:DEPTH_LEVELS,vals:vals,steps:function(st,i){return isOut(i)?[]:rtInfos(st.card,placeById(st.place),ctx)},entry:function(i){return isOut(i)?0:rtSecs(rtEntryLine(stops,i,min,nIn))},
    link:function(i){return isOut(i)?0:rtSecs(rtExitLine(stops,i,i+1))},walk:function(i){return isOut(i)?0:walk(i)}}}

/* ----- the flexible plan (round P10.1): the planner's stops, where the visitor stands, the words that say the plan ----- */
function rtNow(){return Date.now()+(+LAB.rtClock||0)}
function rtRole(r,place){var v=(r&&r.roles||{})[place];return v==="opens"||v==="finale"||v==="both"?v:""}
/* the planner's stops: each place's metres along the wall (world/route-way.js rtWall: the scale), its author's index and its Role */
function rtPS(r,stops){var w=rtWall(),SS=stops||rtStops(r);
  return SS.map(function(s,i){var p=placeById(s.place);return{id:s.place,idx:i,m:routeMetres(p.pos,w),role:rtRole(r,s.place)}})}
/* a place's worth inside one importance number (routeValue; its level's rank sorts first, world/places.js levelRank): one of the visitor's
   interests (round P10.7t, the fix of _4.7 §6.6: the place's interests, the roll-up of its blocks', never its category), never seen */
function rtValue(p){var ints=(P.profile&&P.profile.interests)||[];return routeValue(levelRank(p),placeInterests(p).some(function(i){return ints.indexOf(i)>=0}),false)}
/* ----- the time left and the measured pace (round P10.2) ----- */
/* the visit's clock: round P10.4, it starts at the wall's welcome (world/wall-welcome.js, visitClock); a route starts it only when no welcome
   has (a page opened mid-visit, the welcome Off); the Lab's +2 min moves it */
ui.rtVisitT0=0;ui.rtWalks=[];
/* the visitor's walking pace (m/s): measured from their real walks between stops (routePace), 0.5 m/s until one is measured */
function rtPaceNow(){return routePace(ui.rtWalks)}
/* where the visitor stands (m along the wall), or null without the camera (the rest view: the author's order) */
function rtHere(){var v=visitorAlongWall();return v==null?null:v*rtWall().lengthM}
/* call 177 c: spot, the metres of the spot to watch the show from when the route's finale is a show (route.showSpot: world/show-watch.js),
   for the planner's soft rule (the tour ends by it) */
function rtCtx(R,here){var r=rtRoute(R.id),ps=rtPS(r,R.stops),hub=ps.filter(function(s){return s.role==="both"})[0],sp=firstAnswer("route.showSpot",R);return{stops:ps,kind:routeKind(r),here:here,now:rtNow(),hubM:hub?hub.m:null,pace:rtPaceNow(),spot:sp==null?null:sp}}
function rtIdx(R,place){for(var i=0;i<R.stops.length;i++)if(R.stops[i].place===place)return i;return-1}
/* a route's version: its Type and its stops (a saved place of another version starts again) */
function rtVer(r,stops){return JSON.stringify([r.type||"list",(stops||rtStops(r)).map(function(s){return s.place})])}
/* the side a place lies on from another along the wall, and its word ("right" / "left"; in PT "para a direita") */
function rtSide(ps,a,b){var x=ps.filter(function(s){return s.id===a})[0],y=ps.filter(function(s){return s.id===b})[0];return x&&y&&y.m<x.m?-1:1}
function rtDirWord(d){return TXT(d<0?"rt_dir_left":"rt_dir_right")}
/* the start line for a plan (order: the places in turn): From the beginning's own; the author's order from its first place, the P10.0 line;
   else "You're right by {first}, so let's begin here" and, with places on both sides, "{second} is just behind you, then we'll walk {way}" */
function rtStartWords(r,stops,order,why,min,fromStart){var n=fmtNum(order.length||stops.length),m=fmtNum(min||1),ps=rtPS(r,stops),f=order[0];if(!f)return"";
  if(fromStart)return rtFill(TXT("rt_from_start"),[null,null,rtName(f)],{0:n,1:m});
  if(order.length<2||f===stops[0].place&&why==="in order")return rtFill(TXT("rt_start"),[null,null,rtName(f)],{0:n,1:m});
  var d1=rtSide(ps,f,order[1]),both=order.slice(2).some(function(id){return rtSide(ps,f,id)!==d1});
  return both?rtFill(TXT("rt_start_here"),[null,null,rtName(f),rtName(order[1])],{0:n,1:m,4:rtDirWord(-d1)}):rtFill(TXT("rt_start_on"),[null,null,rtName(f)],{0:n,1:m,3:rtDirWord(d1)})}
/* the start line (round P10.7t: the late joiner retired; the plan's real minutes) */
function rtStartLine(R,min){return(R.notice?TXT("sv_changed")+" ":"")+rtStartWords(rtRoute(R.id),R.stops,R.state.order,R.state.why,min,R.from==="start")}
/* the plan's real minutes */
function rtMinNow(R){return R&&R.plan&&R.plan.min||1}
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
/* round P10.11: another route playing asks the Butterfly first (route.switch: world/route-stack.js); a story route is told by its story
   (route.start: world/story-route.js) */
function rtStart(id,o){o=o||{};var r=rtRoute(id);if(!r)return false;if(firstAnswer("route.switch",r,o)===true)return true;var hs=firstAnswer("route.start",r,o);if(hs!==undefined)return hs;var stops=rtStops(r);if(!stops.length)return false;var notice=rtChangedNotice(id);rtEndRoute("a new route");if(G.on)stopTour();tapClose();rtListClose(true);
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});var len=rtLen();ui.rtVisitT0=visitClock(ui.rtVisitT0,"route",rtNow());
  // round P10.7d: what the visitor picked for this route (its time and the places taken out: world/time-panel.js), else its Depth level
  var want=rtWant(id,len);
  ui.route={id:id,len:len,plan:rtPlan(r,want),want:want,stops:stops,i:-1,phase:"stop",why:o.why||"",from:o.from||"",notice:notice};var R=ui.route;
  var ctx=rtCtx(R,o.from==="start"?rtPS(r,stops)[0].m:rtHere());R.state=routeReduce({id:id,ver:rtVer(r,stops),len:len,out:(want.out||[]).slice()},{type:"start"},ctx);
  if(o.at!=null){R.state=routeReduce(R.state,{type:"jump",id:stops[Math.max(0,Math.min(stops.length-1,+o.at))].place},ctx);R.state.phase="stop"}
  var k=rtIdx(R,R.state.at);if(o.pose&&cameraOn())rtPoseAt(stops[k].place);emit("route.started",id);rtLog("route_started",R,rtName(stops[k].place)+", about "+rtMinNow(R)+" min");
  // round P10.3: the visitor leads, or a story starts away from its first stop: route.begin (world/route-lead.js) answers; else Azu's first stop
  if(o.at!=null||firstAnswer("route.begin",R,k,o)!==true)rtGo(k);return true}
/* what the visitor wants of a route (round P10.7d): the time panel's pick (route.want: a target and the places out), else the Depth level */
function rtWant(id,len){return pipe("route.want",{level:len||rtLen()},id)}
/* a stop begins: its place's tour, as On tap's Tour starts it */
function rtGo(k){var R=ui.route,st=R.stops[k],pt=R.state.partial[st.place],from=null;R.i=k;R.saidLink=null;R.phase="stop";R.next=null;R.starting=true;R.cutRun=null;R.resumed=null;R.state.at=st.place;R.state.phase="stop";
  // a stop cut earlier (routeCutState: partial): within 2 min back to its sentence (guide/controls.js's G.startWord), later "Where we were: …" first
  if(pt&&pt.step){var within=rtNow()-pt.t<=ROUTE_FLEX.sentence_s*1000;from={id:pt.step};R.resumed=within?"sentence":"recap";if(within)G.startWord=pt.k||0;else G.svRecap={id:pt.step,text:svRecapOf(st.card,pt.step)}}
  // round P10.10 (E7): the path as walked (the visit card draws it): this stop arrived at
  R.state=routeReduce(R.state,{type:"arrived",id:st.place},rtCtx(R,rtHere()));
  try{doAction("tour",st.card,"route",st.place,from)}finally{R.starting=false}rtSave(R);emit("route.stop",k);rtLog("route_stop",R,rtName(st.place)+" ("+R.len+", notch "+R.plan.notch+")")}
/* the trim, the entry and the exit of the stop starting now (before guide/audiences.js filters its steps: the latest joiner runs first) */
on("startTour.before",function(){var R=ui.route;if(!R)return;if(!R.starting){rtSuspend("detour","another tour");return}
  // round P10.1: the first stop says the start (where it starts, what is behind), a stop after Continue the welcome back, else the arrival;
  // its exit names the plan's next (planned again at its end, never in its middle)
  var st=R.stops[R.i],pl=placeById(st.place),ctx=Object.assign(scopeNow(),{length:R.len}),min=rtMinNow(R);R.entry=firstAnswer("route.entry",R,st.place)||(!R.played?rtStartLine(R,min):R.back?rtBackLine(st.place):rtEntryLine(R.stops,R.i,min));
  // the exit: the link to the plan's next, or the end; a feature may say another (the choices, Later at the end: route.exit)
  R.saidNext=R.state.order[1]||null;R.exitKind=R.saidNext?"link":"end";R.exit=rtExitTo(st.place,R.saidNext,R.stops.length);var ex=firstAnswer("route.exit",R,st.place,R.saidNext);if(ex){R.exit=ex.line;R.exitKind=ex.kind}R.played=true;R.back=false;
  // round P10.7t: the stop keeps the plan's blocks (the fill at the route's level or target) and their Tell me more parts (R.deep: said
  // after their step's line, guide/tell-more.js tm.auto); the entry and the exit are the route's
  var inf=rtInfos(st.card,pl,Object.assign({},ctx,{length:"deep"})),ps=R.plan.stops[R.i]||{keep:[],more:[]};R.keep={};inf.forEach(function(s){if(s.act==="teaser"||s.act==="end")R.keep[s.id]=true});ps.keep.forEach(function(id){R.keep[id]=true});R.deep={};ps.more.forEach(function(id){R.deep[id]=true});
  R.trim={secs:ps.secs};
  // round 80 % Stories: the stop's opening and closing lines may carry the visit's story thread (world/story-weave.js: the hook, a teaser's
  // payoff, the end's payoff and callback)
  R.entry=pipe("route.entryLine",R.entry,R,st.place);R.exit=pipe("route.exitLine",R.exit,R,st.place);
  // what the cut rule reads (routeCutState): each kept step's seconds, the entry's, the stop's show
  R.secs={};inf.forEach(function(s){R.secs[s.id]=s.secs});R.entrySecs=rtSecs(R.entry);R.showId=(inf.filter(function(s){return s.show&&R.keep[s.id]&&s.act!=="teaser"&&s.act!=="end"})[0]||{}).id||null});
/* a route's stop starting is never the POI tour's own saved place: the route keeps its own (world/route-resume.js) */
on("sv.noSave",function(){var R=ui.route;return R&&R.starting?true:undefined});
on("stepFits.ok",function(ok,st){var R=ui.route;return ok&&R&&R.starting&&R.keep?!!R.keep[st.id]:ok});
on("stepText.answer",function(st){var R=ui.route;if(!R||!G.on||!st||!rtStopNow())return;
  // during a link the guide's words are the link's line said (a redraw of the panel, e.g. the guidance's skipped quiz, must not bring back the stop's own step)
  if(R.phase==="link"&&R.saidLink&&st===D.tour.guideSteps[G.i])return R.saidLink;if(st.act==="teaser")return R.entry;if(st.act==="end")return R.exit});
/* a kept step's deeper part follows its line by itself (the plan kept it) */
on("tm.auto",function(st){var R=ui.route;if(R&&G.on&&st&&R.deep&&R.deep[st.id]&&rtStopNow())return true});
/* the stop's last line said: the link to the next stop, or (the last stop) the end: What next? */
on("tourEnd.answer",function(){var R=ui.route;if(!R)return;if(R.phase==="link")return true;if(R.phase!=="stop"||!rtStopNow())return;
  // the stop done: planned again from where the visitor stands; the link to the plan's next (its own line when the plan changed)
  var st=R.stops[R.i];R.state=routeReduce(R.state,{type:"stopEnded",id:st.place},rtCtx(R,rtHere()));rtSave(R);return rtAfterStop(R)||undefined});
/* after a stop (its end, or a choice made there): an in-tour ask first (route.ask: world/tour-asks.js, paced, before any choice), then a
   feature may hold the route there (route.afterStop: the drop offer, Later on
   the way, the choices, a crowd, a game's finale; each answers once and calls this again), then the link to the plan's next, else the
   route's finale moment (route.finale, once) and the end (false: the caller ends the tour: rtTourEnd) */
function rtAfterStop(R){if(ui.route!==R)return true;var nx=routeNext(R.state);if(firstAnswer("route.ask",R,nx)===true||firstAnswer("route.afterStop",R,nx)===true)return true;
  // round P10.8 (_4.5 §5.1): the route's end, nothing else holding it: its finale moment may (route.finale: world/wall-show.js)
  if(!nx){if(firstAnswer("route.finale",R)===true)return true;R.phase="end";return false}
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
  R.saidLink=line||null;if(line){stopSpeech();G.tpText=line;renderGuide(line);say(line,function(i){markWord(i,null)},function(){})}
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
on("stopTour.after",function(){var R=ui.route;if(!R||R.arriving||R.starting||R.phase==="lead")return;if(R.phase==="end"){ui.route=null;rtDrop(R.id);emit("route.ended","end",R);var done=!R.abandon&&R.state.done.length>0;rtLog(done?"route_completed":"route_abandoned",R,R.endWhy||fmtNum(R.state.done.length)+" of "+fmtNum(R.stops.length)+" stops");
  // round P10.7 (G7): a route walked to its end gives its stamp (screen/album.js)
  if(done)emit("route.completed",R.id,R.state.done.length);return}rtSuspend(R.holdKind||"detour",R.holdWhy||"the tour stopped",R.holdPlace)});
/* the route's end for good: End, its last stop, a new route (round P10.1: a detour, Stop, a long pause or a walk-off hold it instead);
   its saved place goes */
function rtEndRoute(why){var R=ui.route,H=ui.routeHeld;ui.routeHeld=null;rtOfferHide();if(R||H)rtDrop((R||H).id);if(R||H)rtLog("route_abandoned",R||H,"at "+rtName(rtAtStop(R||H))+" · "+why);if(!R){if(H)emit("route.ended",why);return}ui.route=null;rtListClose(true);if(ui.wt&&ui.wt.link){ui.wt.link=null;wtEnd()}emit("route.ended",why)}
/* ----- the route's events in the Lab's log (round P10.2; the work plan's RQ3: circuit completion, logged passively): route_started,
   route_stop, route_skipped, route_completed, route_abandoned with its stop. The Lab writes them in the guidance's log (Guide › 7.6 ›
   Log); Unity, PROPOSED: the analytics logger's events of the same names ----- */
function rtAtStop(R){var st=R.state||{};return R.i>=0&&R.stops[R.i]?R.stops[R.i].place:st.at||st.last||(R.stops[0]||{}).place}
function rtLog(name,R,what){if(typeof gdLog!=="function")return;var r=rtRoute(R.id);gdLog("route",name+" · "+(r?rtRouteName(r):R.id)+(what?" · "+what:""))}
/* the photo walks to the next place (the rest view, no camera): the pose glides there, as the visitor walking would */
function rtPoseOf(id){var p=placeById(id),g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;return{x:sx>0?Math.max(0,Math.min(1,(p.pos.x/D.wall.plane.w*g.dw-g.W/2)/sx)):ui.camX,y:sy>0?Math.max(0,Math.min(1,(p.pos.y/D.wall.plane.h*g.dh-g.H*0.42)/sy)):ui.camY}}
function rtPoseAt(id){var q=rtPoseOf(id);ui.camX=q.x;ui.camY=q.y;camTurn(0,0,0)}
function rtGlide(id){var R=ui.route,a={x:ui.camX,y:ui.camY},b=rtPoseOf(id),t0=performance.now(),d=2*(themeMs("--ts-duration-long")||1100);if(motionOf("travel")!=="play"){rtPoseAt(id);return}R.glide=true;
  (function f(now){if(ui.route!==R||R.phase!=="link"&&R.phase!=="lead"){R.glide=false;return}var t=Math.min(1,(now-t0)/d),e=t<.5?2*t*t:1-Math.pow(-2*t+2,2)/2;ui.camX=a.x+(b.x-a.x)*e;ui.camY=a.y+(b.y-a.y)*e;camTurn(0,0,0);if(t<1)requestAnimationFrame(f);else R.glide=false})(t0)}
/* the ordinary pointer to the next stop steps aside: the tour's own edge pointer names it */
on("pointers.list",function(out){var w=ui.wt;if(!w||!w.link)return out;return out.filter(function(o){return o.p.id!==w.link.to})});

/* ----- a jump to any stop: the Mini's Stops, the route's list ----- */
on("dock.miniCtl",function(h,o){if(!rtOn()||!G.on)return h;return h+dkIB("gd-mc rt-listb"+(o||""),{icon:"route",aria:TXT("rt_stops"),attrs:' data-rt="list" aria-expanded="'+!!ui.route.list+'"'})});
/* each stop the one place row (world/places.js placeRow, round P10.7b): numbered, its minutes as its line, Here on the stop it is at; round
   P10.7d: a place the visitor took out says so and has no minutes; the time left heads the list (route.listHead, world/time-panel.js) */
function rtListHtml(){var R=ui.route,ot=(R.state&&R.state.out)||[],rows=R.stops.map(function(s,k){var p=placeById(s.place),nm=rtName(s.place),ps=R.plan.stops?R.plan.stops[k]:null,out=ot.indexOf(s.place)>=0;
    return placeRow(p,{num:k+1,line:out?TXT("vt_out_row"):ps?fmt(TXT("guide_duration"),fmtNum(Math.max(1,Math.round(ps.secs/60)))):"",badge:k===R.i?compHtml("badge",{text:TXT("rt_here")}):"",chev:k!==R.i&&!out,
      attrs:' data-rtjump="'+k+'" tabindex="0" aria-label="'+esc(rtFill(TXT("rt_go"),[nm]))+'"'+(out?' data-vtout="1"':"")})});
  return compHtml("panel",{kind:"solid",bare:true,hook:"rt-list",attrs:' role="dialog" aria-label="'+TXH("rt_stops")+'"',html:'<div class="rt-lh"><b class="'+compCls("type",["title"])+'">'+TXH("rt_stops")+'</b>'+
    compHtml("iconButton",{icon:"close",kind:"plain",aria:TXT("rt_close"),attrs:' data-rt="close"'})+'</div>'+pipe("route.listHead","",R)+compHtml("list",{rows:rows})})}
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
  if(R.phase==="lead"){if(k>=0){rtWake(k);return true}rtSuspend("detour","another place",p.id);tapOpen(p.id);return true}
  if(k>=0){if(!(k===R.i&&R.phase==="stop"))rtJump(k);return true}
  if(!G.on)return;R.holdKind="detour";R.holdWhy="another place";R.holdPlace=p.id;stopTour();tapOpen(p.id);return true});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rt],[data-rtjump]");if(!t)return;e.stopPropagation();e.preventDefault();
  if(t.dataset.rtjump!=null){feedback("tap");rtJump(+t.dataset.rtjump);return}var k=t.dataset.rt;if(k==="list"){feedback("tap");if(ui.route&&ui.route.list)rtListClose();else rtListOpen()}else if(k==="close")rtListClose()},true);

/* ----- Explore › Tours: the route first (screen/explore.js) ----- */
on("explore.tourRows",function(rows){return D.wall.routes.map(function(r){var nm=rtRouteName(r),n=rtStops(r).length,of=rtHeldOffer(r.id);
  return{lead:{icon:r.icon||"route"},title:nm,line:of?of.label:rtFill(TXT("rt_explore_line"),null,{0:fmtNum(n),1:fmtNum(rtHonestMin(r))}),trail:{sw:pipe("route.rowTools","",r),chev:1},attrs:' data-xproute="'+esc(r.id)+'"'+(of?' data-xpcont="1"':"")+' tabindex="0"'}}).filter(Boolean).concat(rows)});
/* round P10.1: no pose (the route starts where the visitor stands); a held route's row continues it; round P10.7d: the row's own tools (its
   time panel's button, world/time-panel.js) answer for themselves */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xproute]");if(!t||e.target.closest("[data-vtopen]"))return;e.stopPropagation();findReset();if(t.dataset.xpcont){rtContinue(t.dataset.xproute);return}rtStart(t.dataset.xproute,{why:"explore"})},true);

/* ----- the voice registry: the route's lines, each audience and visit length it plays at (the start, each arrival, each link between
   two stops, a jump's included, the end, each stop's cut lines) ----- */
on("voice.lines",function(R){D.wall.routes.forEach(function(r){if(rtStoryOf(r))return;var stops=rtStops(r),nm=L(r.name),O="world/wall-route";R.auds(function(a){var who=AUDN[a]||a;
  r.lengths.forEach(function(len){if(!DEPTH_LEVELS[len])return;var pl=rtPlan(r,{level:len}),at=" ("+(LENGTH_NAMES[len]||len)+", "+who+")";R.add(O,"Routes · "+nm+" · the start"+at,rtEntryLine(stops,0,pl.min))});
  stops.forEach(function(s,k){if(k)R.add(O,"Routes · "+nm+" · the arrival at "+rtName(s.place)+" ("+who+")",rtEntryLine(stops,k,1));
    stops.forEach(function(b,j){if(j!==k)R.add(O,"Routes · "+nm+" · the link to "+rtName(b.place)+" ("+who+")",rtLinkLine(s.place,b.place))})});
  R.add(O,"Routes · "+nm+" · the end ("+who+")",rtExitLine(stops,stops.length-1,null));
  // round P10.1: the start from each stop on the real wall (where it starts, what is behind, the way), From the beginning, the welcome back
  r.lengths.forEach(function(len){if(!DEPTH_LEVELS[len])return;var pl=rtPlan(r,{level:len}),at=" ("+(LENGTH_NAMES[len]||len)+", "+who+")",ps=rtPS(r,stops).map(function(s){return Object.assign({},s,{m:s.m/rtWall().lengthM*ROUTE_FLEX.real_m})});
    R.add(O,"Routes · "+nm+" · From the beginning"+at,rtStartWords(r,stops,stops.map(function(s){return s.place}),"in order",pl.min,true));
    ps.forEach(function(s){var o=routeOrder(ps,{kind:routeKind(r),here:s.m});if(o.why!=="in order"||o.order[0]!==stops[0].place)R.add(O,"Routes · "+nm+" · the start by "+rtName(s.id)+at,rtStartWords(r,stops,o.order,o.why,pl.min,false))})});
  stops.forEach(function(s){R.add(O,"Routes · "+nm+" · back at "+rtName(s.place)+" ("+who+")",rtBackLine(s.place))})})})});

/* a route's real minutes before it starts (round P10.7t): its plan at the visitor's Depth level, or (round P10.7d) the time they picked */
function rtHonestMin(r){var m=firstAnswer("route.min",r);if(m!=null)return m;return rtStops(r).length?rtPlan(r,rtWant(r.id)).min:1}
/* ----- the Editor: Experiences › 6.1 Routes (a list: each route one line, its rows inside; the automatic one first) ----- */
function rtWhoName(k){var w=ROUTE_WHO.filter(function(x){return x.key===k})[0];return w?w.name:k}
/* who leads, as the route plays it now (a leader still to come: Azu leads until it plays, and the Editor says so) */
function rtWhoLine(k){var w=ROUTE_WHO.filter(function(x){return x.key===k})[0];return!w||w.plays?rtWhoName(k)+" leads":w.name+" (later: Azu leads until it plays)"}
function rtMin(s){return Math.max(1,Math.round(s/60))}
/* a route's three references, real times (study V9: "Quick about 5 min · Normal 6 · Deep 7"), for the scope bar's language and audience */
function rtPlaysAt(r){var lv=rtPlan(r,{level:"classic"}).levels;return(LENGTH_NAMES.quick)+" about "+rtMin(lv.quick)+" min · "+LENGTH_NAMES.classic+" "+rtMin(lv.classic)+" · "+LENGTH_NAMES.deep+" "+rtMin(lv.deep)}
/* round P10.11: several routes (the story route, the topic routes, written ones): the one being edited is ui.routeEd (its foldout opened) */
ui.routeEd=null;
function rtEdCur(){return rtRoute(ui.routeEd)||D.wall.routes[0]}
function rtEdSub(r){return r.from==="places"?"Automatic · from the places":rtStoryOf(r)?"Story · tells "+srName(r)+" (its links are its stops)":r.from==="topic"?"Automatic · topic":"Written"}
edList("exp:routes",function(){var cur=rtEdCur();return D.wall.routes.map(function(r,i){var n=rtStops(r).length;
  return{fo:"route:"+r.id,title:rtRouteName(r),sub:rtEdSub(r)+" · "+rtWhoLine(r.who)+(r.from==="places"?" · "+rtPlaysAt(r):""),count:n+(n===1?" stop":" stops"),cur:cur===r}})
  // round P10.11: the topic routes (T3, world/route-themes.js), each Automatic · topic
  .concat(pipe("expRoutes.auto",[],cur))
  // round P10.7d: the visitor's own route, read only (world/route-mine.js: its rules are code, its words in place)
  .concat([{fo:"route:mine",title:"Your own route (the visitor's)",sub:"read only · My list, planned by the same planner",ro:true,html:mineEdRows()}])});
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("route:")!==0||id==="route:mine"||!d.open||edQuiet(d))return;var rid=id.slice(6);
  Object.keys(ui.op).forEach(function(k){if(k.indexOf("route:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;if(rtEdCur().id===rid)return;ui.routeEd=rid;renderAll(false)},true);
edPart("exp:route",function(){var r=D.wall.routes[0];if(!r)return"";var cur=rtEdCur();if(cur!==r)return firstAnswer("expRoute.other",cur)||"";var stops=rtStops(r),P={};r.lengths.forEach(function(len){P[len]=rtPlan(r,{level:len})});
  var whoK=ROUTE_WHO.map(function(w){return w.key}),whoN=ROUTE_WHO.map(function(w){return w.name+(w.plays?"":" · later")}),w=ROUTE_WHO.filter(function(x){return x.key===r.who})[0];
  var h=row("Who leads",pseg("D.wall.routes.0.who",whoK,whoN),"Azu: Azu leads from stop to stop, each stop the place's own tour on the wall, a link between them (Next along the wall, Azu walking ahead). You, in order (a circuit): between two stops the balloon folds away and the visitor walks at their own pace; the line on the wall and the edge pointer lead to the plan's next, and a stop wakes on arrival (its place held in the middle of the view for 1.2 s), then its tour plays. You, open (C4): every place not yet seen may wake, in any order; the pointer and the line go to the nearest one not yet seen and the strip ticks the places seen. Unity: RouteLeadRule, OpenCircuitRule (PROPOSED).")+
    row("Type",pseg("D.wall.routes.0.type",["list","story"],["List","Story"]),"List: the order is flexible (it starts where the visitor stands). Story (T7): the author's order is kept, and it starts at its first stop: away from it, Azu offers Walk there (the line and the pointer lead, the stop wakes on arrival) or Start here on the picture (the first stops play on the wall's photo until the story reaches the visitor's part of the wall, then live). Unity: WallRoute.type (PROPOSED).")+(w&&!w.plays?rowRo("Plays now","Azu leads until "+w.name+" plays (a later round)","A leader still to come: the route plays with Azu leading meanwhile (no silent fallback)."):"")+
    rowRo("Made from",r.from==="places"?"the places with a card, one stop per card (its own place first), left to right along the wall":"its own stops","The automatic route is made from the places: a new place with a card joins it by itself. The author refines it; Make it mine (a written copy) comes with written routes.")+
    rowRo("Order",rtOrderLine(r),"Derived, never set (call 121, Q9 a): Type: Story keeps the author's order (a later round: T7); Who leads: You, open makes it free; otherwise flexible: each time it plans (the start, a stop's end, a jump, back from a detour) the stops left are ordered by the walking, plus 2 s a link against the author's order, plus a long first walk counted double. On the long wall the visitor starts at the nearest stop, goes to the nearer end, then the other end; on a short wall the author's order holds. For the report: "+(function(t){return"circuit_type "+t.circuit_type+", entry_point_strategy "+t.entry_point_strategy+", traversal_rule "+t.traversal_rule+", completion_rule "+t.completion_rule})(routeTaxonomy(r))+". Unity: RoutePlanner (PROPOSED).")+
    rowRo("From here",rtFromHere(r),"The plan for the scope bar's visitor standing where the preview's camera is (pan the wall to move them): its order, why, and its minutes. It changes as the preview moves; nothing is set here.")+
    rowRo("Plays at",rtPlaysAt(r)+" ("+langNameEn(scopeBarAt().lang)+" · "+scopeOptName("audience",scopeBarAt().audience)+" · "+voiceSetName(currentSet())+" · "+guideSpeed()+"×)","The three references' real times (round P10.7t): Quick is every block of importance 1-3, Normal 1-6, Deep all, with the frame's lines and the walks, timed by the one estimator (the rendered lines, else 170 words a minute). The visitor sets the time; nothing is cut for them.")+
    rowRo("The notches",rtNotchLine(P.classic),"The time control's steps (P10.7d's slider): one block each, in the fill order (importance, then the place's level rank, then the visitor's interests, then the route's order); each stop plays its kept blocks in the author's order.")+rtChecksHtml(r,P.classic);
  stops.forEach(function(s,k){var bits=r.lengths.map(function(len){var x=P[len].stops[k];return(LENGTH_NAMES[len]||len)+" "+Math.round(x.secs)+" s ("+x.keep.length+" blocks"+(x.more.length?" + "+x.more.length+" Tell me more":"")+")"});
    var rk=rtRole(r,s.place)||"none";
    h+=row(fmtNum(k+1)+". "+rtName(s.place),seg("@D.wall.routes.0.roles."+s.place,["none","opens","finale","both"],["—","Opens","Finale","Opens and ends"],rk)+'<span class="uses">'+esc(bits.join(" · "))+'</span>',"Its Role, in place (call 121, Q9 a): — the planner places it; Opens comes first, wherever the visitor stands; Finale comes last, even when it costs a walk back (the climax holds its place: Branch and Bottleneck); Opens and ends comes first and the route walks back to it at the end (Hub and Spoke). A pinned stop is never moved. Its seconds at each reference are a result, shown beside: the blocks the fill keeps there, in the author's order. Nothing is set here: rank a block (its importance dropdown, Places › the POI › Card or Guide script) to change what plays.")});
  return h+pipe("expRoute.rows","",r)+rowRo("The route's rules",rtRulesLine(),"Global tokens in code (call 121: no per-route override), shown so the author knows them: the walking pace, the story weight, the first walk's weight, when a cut stop counts as seen, and every timeout of a detour, a pause and a walk-off. Unity: RoutePlanner's constants.")+
    row("Try",'<button class="del" type="button" data-rttry="'+esc(r.id)+'">Play it on the wall</button> <button class="del" type="button" data-rttry="'+esc(r.id)+'" data-rthere="1">Try from here</button>',"Play it on the wall: from its first stop, the camera turned there. Try from here: as a visitor standing where the preview's camera is (the From here line).")+ownbar("exp:route")+ownPanels("exp:route")});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rttry]");if(!t)return;e.stopPropagation();if(t.dataset.rthere)rtStart(t.dataset.rttry,{why:"the Editor"});else rtStart(t.dataset.rttry,{why:"the Editor",from:"start",pose:true})},true);
/* the Order row, the From here line and the rules line (round P10.1) */
function rtOrderLine(r){var k=routeKind(r);return k==="kept"?"Kept · from Type: Story; it starts at its first stop (away from it: Walk there, or Start here on the picture)":k==="free"?"Free · from Who leads: You, open; the nearest place not yet seen next":"Flexible · from Type: List; starts where the visitor stands"}
function rtFromHere(r){var stops=rtStops(r),here=rtHere(),w=rtWall(),len=rtLen(),R={id:r.id,len:len,stops:stops},s=routeReduce({id:r.id,len:len},{type:"start"},rtCtx(R,here));
  var names=s.order.map(function(id){return nameMid(rtName(id),"en")});
  return(here==null?"No camera (the rest view): the author's order: ":"From here ("+(w.verified?here.toFixed(1)+" m of "+w.lengthM.toFixed(1)+" m":"the scale not verified: no metres shown")+"): ")+names.join(", ")+" · "+s.why+" · about "+rtPlan(r,{level:len}).min+" min ("+(LENGTH_NAMES[len]||len)+")"}
function rtRulesLine(){var F=ROUTE_FLEX;return"pace "+F.pace+" m/s · "+F.story+" s a link against the author's order · the first walk counted double · seen at its show and "+Math.round(F.done*100)+" % heard, again from its start under "+Math.round(F.fresh*100)+" % · Continue offered "+F.offer_s+" s, the route dimmed "+F.kept_s/60+" min · a pause or a walk-off stops it after "+F.pause_s/60+" min · back at the sentence within "+F.sentence_s/60+" min · a dwell of "+F.pivot_s+" s turns to that stop · exact for "+F.exact+" stops or fewer"}
rowDemos({"D.wall.routes.0.who":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",from:"start",pose:true})},ring:".wtour|.rt-lead|.gdock"},
  "D.wall.routes.0.type":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".rt-lead|.wtour|.gdock"},
  "D.wall.routes.0.icon":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",from:"start",pose:true})},ring:".wtour|.rt-lead|.gdock"}});
/* each stop's Role: its demo plays the route from where the preview stands (the line on the wall shows the order) */
(function(){var d={};rtStops(D.wall.routes[0]).forEach(function(s){d["D.wall.routes.0.roles."+s.place]={wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".wtour|.gdock"}});rowDemos(d)})();
/* ----- From the beginning (round P10.1): while a route that started in its middle plays its first stop, a chip on the balloon replays
   the plan from its first place (one tap, no setting) ----- */
on("wt.pic",function(){if(rtFromStartOffered()&&!(ui.wt&&ui.wt.link))return false});
function rtFromStartOffered(){var R=ui.route;return!!R&&R.from!=="start"&&R.phase==="stop"&&!R.state.done.length&&!(R.state.why==="in order"&&R.state.at===R.stops[0].place)&&rtStopNow()}
/* during a link the balloon (the next place in view or at the edge) carries the pointer's distance too, "→ 2 m" (round P10.1, C3) */
on("wt.balloon",function(){var w=ui.wt;if(ui.route&&w&&w.link&&w.link.far)return'<small class="wt-ballfar">'+esc(w.link.far)+'</small>';if(!rtFromStartOffered()||w&&w.link)return;return compHtml("chip",{label:TXT("rt_from_start_chip"),attrs:' data-rt="fromstart"'})});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-rt="fromstart"]');if(!t||!ui.route)return;e.stopPropagation();e.preventDefault();feedback("tap");rtStart(ui.route.id,{why:"From the beginning",from:"start"})},true);
/* ----- 6.1's passive notches and checks (round P10.7t, study V9) ----- */
/* "27 steps, 2.0 to 7.2 min · Quick at 10, Normal at 20, Deep at 26" */
function rtNotchLine(pl){var lv=pl.levels;return lv.n+" steps, "+(lv.min/60).toFixed(1)+" to "+(lv.deep/60).toFixed(1)+" min · "+LENGTH_NAMES.quick+" at "+lv.notch.quick+", "+LENGTH_NAMES.classic+" at "+lv.notch.classic+", "+LENGTH_NAMES.deep+" at "+lv.notch.deep}
/* the passive checks: a stop with no heart (its shortest telling only its entry line), several hearts, a game before its answer, Deep
   adding little to Normal */
function rtChecks(r,pl){var out=[],lv=pl.levels;pl.order.length&&rtStops(r).forEach(function(s,k){var u=pl.order.filter(function(x){return x.i===k&&!x.of}),h=u.filter(function(x){return x.imp===1}).length,nm=rtName(s.place);
    if(!h)out.push(nm+" has no 1: its shortest telling is only its entry line");else if(h>2)out.push(nm+" has "+h+" hearts (importance 1): its shortest telling is long")});
  if(lv.deep-lv.classic<90)out.push(LENGTH_NAMES.deep+" adds only "+Math.round((lv.deep-lv.classic)/60*10)/10+" min to "+LENGTH_NAMES.classic+" on this route");return out}
function rtChecksHtml(r,pl){var c=rtChecks(r,pl);return rowRo("Checks",c.length?c.join(" · "):"Every stop has its heart; the levels are apart","Passive: a stop with no importance 1, several hearts, Deep close to Normal. A quiz before its answer is fixed by the migration's guard.")}
