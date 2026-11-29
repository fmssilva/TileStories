/* The story route (round P10.11, _4.9 P3, §5.9 S5; _4.5 T7, T4; Unity PROPOSED: WallRoute with a StoryDefinition reference, told by
   StoryRunner on the wall): a route whose Type is Story and which names its story (6.1 › the route › Type: Story › Its story, a picker
   into 6.4). It has no words of its own: its stops are its story's beats' links (storyStops, world/story-plan.js), so Quick, Classic and
   Deep walk the stops their beats reach; its name is its story's.
   - It plays as its story on the wall (world/story-show.js's wall host: each beat lit, the guide on the ledge walking to each link's stop,
     the stop's marker pulsing, the cameo with its prop, the one dilemma); without the camera, like a film.
   - Held: a detour (another story, a card, another screen), × or a switch to another route (the Butterfly, world/route-stack.js) keeps
     its place on the route stack (the stop it was at); Explore's row and the ✦ menu say Continue the tour (stop n of m); Continue tells it
     again from that stop's first beat (its hook was heard). Look up ends it walked: its stamp (route.completed).
   - Reached from Explore › Tours (as a route) and from its places' cards and 6.4 (as a story, world/story-show.js). */
/* the story a route tells (Type: Story with its story), or null */
function rtStoryOf(r){return r&&r.type==="story"&&r.story?storyOf(r.story):null}
/* the route's name: its story's (a story route has no words of its own) */
function srName(r){var s=rtStoryOf(r);return s?L(s.name):""}
/* a story route's stops at a length (the visitor's): its plan's stops, each with its place's card */
function srPlan(r,len){var s=rtStoryOf(r);return s?storyPlan(s,Object.assign(stCtx(),{len:len||rtLen()})):null}
function srStops(r,len){var p=srPlan(r,len);return p?p.stops.map(function(id){var pl=placeById(id);return{place:id,card:pl?pl.card:""}}):[]}
/* the way it plays: on the wall with the camera, else like a film */
function srWay(){return cameraOn()?"wall":"film"}
/* start it (Explore, the welcome, the Editor's Try): its story told on the wall as the route; o.stop a stop to start at (Continue) */
function srStart(r,o){o=o||{};if(rtOn())rtEndRoute("a new route");else if(ui.routeHeld&&ui.routeHeld.id===r.id)rtEndRoute("a new route");if(G.on)stopTour();tapClose();if(LAB.wall!=="lisbon")setWall("lisbon");
  ui.rtVisitT0=visitClock(ui.rtVisitT0,"route",rtNow());
  // (the story playing before ends first, and may put its own route on the stack: this route leaves the stack once it plays)
  var ok=storyPlay(r.story,{way:o.way||srWay(),by:o.why||"the route",route:r.id,stop:o.stop||0});ui.routeStack=routeStackTake(ui.routeStack,r.id).rest;if(ok){emit("route.started",r.id);rtLog("route_started",{id:r.id},(o.stop?"at stop "+(o.stop+1)+", ":"")+srStops(r).length+" stops")}return ok}
on("route.start",function(r,o){if(rtStoryOf(r))return srStart(r,o)});
/* its minutes before it starts: its story's plan at the visitor's length */
on("route.min",function(r){var p=srPlan(r);if(p)return Math.max(1,Math.round(p.len_s/60))});
/* held (not walked to its end): its place on the route stack; walked to Look up: its stamp */
on("story.ended",function(last){var r=last&&last.route?rtRoute(last.route):null;if(!r)return;var walked=(last.log||[]).some(function(x){return/^look up/.test(x)});
  if(walked){ui.routeStack=routeStackTake(ui.routeStack,r.id).rest;rtLog("route_completed",{id:r.id},fmtNum(last.stops.length)+" stops");emit("route.completed",r.id,last.stops.length);return}
  var k=Math.max(0,last.stop);ui.routeStack=routeStackPush(ui.routeStack,{id:r.id,kind:"story",story:last.id,stop:k,t:rtNow(),why:last.why,state:{done:(last.stops||[]).slice(0,k)}},ROUTE_FLEX.stack_max);
  rtLog("route_abandoned",{id:r.id},"held at stop "+(k+1)+" · "+last.why);emit("route.held","story")});
/* Continue: told again from the stop it was at */
on("route.continue",function(id){var r=rtRoute(id);if(!rtStoryOf(r))return;var t=routeStackTake(ui.routeStack,id),rec=t.rec;srStart(r,{why:"continue",stop:rec?rec.stop:0});emit("route.continued",id);return true});

/* ----- the Editor: 6.1 › a story route (its rows in place: Who leads, Type, Its story, the stops from its links, Plays at, Try) ----- */
function srStopsLine(r){return["quick","classic","deep"].map(function(len){var st=srStops(r,len);return(LENGTH_NAMES[len]||len)+": "+st.map(function(s){return nameMid(rtName(s.place),"en")}).join(" → ")}).join(" · ")}
function srPlaysAt(r){return["quick","classic","deep"].map(function(len){var p=srPlan(r,len);return(LENGTH_NAMES[len]||len)+" about "+Math.max(1,Math.round(p.len_s/60))+" min"}).join(" · ")}
on("expRoute.other",function(r){if(r.type!=="story")return;var i=D.wall.routes.indexOf(r),b="D.wall.routes."+i,sto=rtStoryOf(r),list=(D.wall.stories||[]).map(function(x){return[x.id,L(x.name)]});
  return row("Type",pseg(b+".type",["list","story"],["List","Story"]),"Story: the route tells one story across the wall; its stops are the story's links (each beat's Link, in 6.4), in the story's order, never typed here. List: a route of its own stops, the order flexible.")+
    row("Its story",psel(b+".story",[["","None (the route's own stops, kept in order)"]].concat(list)),"The story it tells (Experiences › 6.4): its words, its cameo and its dilemma are the story's; edit them in the story, in place.",true)+
    (sto?refRow("Edit the story",L(sto.name)+" · "+TXT("st_kind_"+sto.kind)+" · "+sto.beats.length+" beats",'data-gonode="6.4|sty:'+esc(sto.id)+'"',"Open in 6.4","Its links are edited in the story (a beat's Link names the stop it walks to)."):"")+
    rowRo("Its stops",sto?srStopsLine(r):"none: pick its story","Derived from the story's links at each length (Quick within Classic within Deep): a beat's length tag decides whether its link, and so its stop, is walked.")+
    rowRo("Plays at",sto?srPlaysAt(r)+" ("+langNameEn(scopeBarAt().lang)+" · "+scopeOptName("audience",scopeBarAt().audience)+")":"—","The story's plan at the guide's pace, for the scope bar's visitor.")+
    pipe("expRoute.rows","",r)+
    row("Try",'<button class="del" type="button" data-rttry="'+esc(r.id)+'">Play it on the wall</button>',"Plays it now on the preview phone (as Explore › Tours starts it).")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routes\\.\\d+\\.story$|"));
