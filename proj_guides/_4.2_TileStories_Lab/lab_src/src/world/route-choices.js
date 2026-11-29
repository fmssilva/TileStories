/* The moments at a stop's end, and Skip (round P10.2, calls 121 c, e, 123 d; study _4.5 T6, _4.5.1 §4.2 Skip and rule 6, §5; Unity, all
   PROPOSED: GuideTourEnd in route mode, RouteChoices over RouteRunner, the chips a UI Toolkit row in the TourBalloon).
   - At each stop (Experiences › 6.0 Shared rules › Routes, by visit length with the scope bar): Go on by itself (Quick's default: the link
     starts at once), Ask (the stop's last line asks, "Ready for the next one?": Next along the wall, End here) or Choices (Classic's and
     Deep's: Next along the wall, the default and highlighted; Skip the next place; Expert also another stop first and End here; Fun gets
     two big choices). Without a choice the route goes on after the ladder's Closer time (Guide › The mascot speaks up). Guided, never trapped.
   - Skip: the Mini's Next at a stop's start, or Skip in the choices, asks "Skip the palace?" with two answers: Seen it (done, a filled
     bead, never offered again) or Later (a hollow bead): a stop kept for later is offered once when the route passes within one section
     of it ("On our way: …") and once at the end ("Before we finish: …").
   - Round P10.7t (call 143 h): nothing is dropped for time; the drop offer retired (the visitor's time is theirs: P10.7d's controls).
   - End here: the route's end line for a route ended early, then What next?.
   Each moment is a few chips on the tour balloon (wt.balloon), its line said by Azu; it answers route.afterStop once, then the route goes
   on (wall-route.js rtAfterStop). */
D.wall.routeRules.atStop="";
scopeDeclare("D.wall.routeRules.atStop",["length"]);D.wall.routeRules.atStop=scopeFull("D.wall.routeRules.atStop",function(c){return c.length==="quick"?"go":"choices"});
["rt_choose","rt_ask","rt_skip_q","rt_later_near","rt_later_end","rt_end_here"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.routeRules\\.|"));
var RT_AT_STOP=[["go","Go on by itself"],["ask","Ask"],["choices","Choices"]];

/* At each stop for the route's visit length (the scope's cell for its length and the phone's audience) */
function rtAtStopRule(R){var v=pv("D.wall.routeRules.atStop",Object.assign(scopeNow(),{length:R.len}));return v==="ask"||v==="choices"?v:"go"}
/* how long a choice waits before the route goes on by itself: the ladder's Closer time */
function rtChooseWait(){return(+pv("D.guide.ladder.closer_s")||15)*1000}
/* one section of the wall, in the wall's metres (the real wall's 2.8 m of 22.5 m, the same share of a shorter stand-in) */
function rtSectionM(){return rtWall().lengthM*ROUTE_FLEX.section_m/ROUTE_FLEX.real_m}
/* the first stop kept for later and not yet played */
function rtLaterLeft(R){var st=R.state;return(st.skipped||[]).filter(function(id){return st.done.indexOf(id)<0})[0]||null}
/* a list of places in a sentence: "the gate and the twin-tower church" */
function rtNames(ids){var n=ids.map(function(id){return nameMid(rtName(id))});return n.length<2?n.join(""):n.slice(0,-1).join(", ")+" "+TXT("rt_and")+" "+n[n.length-1]}

/* ----- the stop's last line: the choices ask, Later at the end ----- */
on("route.exit",function(R,place,nx){if(nx){var k=rtAtStopRule(R);if(k!=="go")return{kind:k,line:rtFill(TXT(k==="ask"?"rt_ask":"rt_choose"),[rtName(nx)])};return}
  var sk=rtLaterLeft(R);if(sk)return{kind:"later",line:rtFill(TXT("rt_later_end"),[rtName(sk)])}});
/* ----- after the stop: Later on the way, Later at the end, the choices (each once) ----- */
on("route.afterStop",function(R,nx){var st=R.state,cur=R.stops[R.i].place;
  if(nx){var ps=rtPS(rtRoute(R.id),R.stops),near=routeLaterNear(st,ps,ps[R.i].m,rtSectionM());if(near){R.state=routeReduce(st,{type:"laterOffered",id:near},{now:rtNow()});rtChoose(R,{kind:"near",id:near});return true}}
  if(!nx){var sk=rtLaterLeft(R);if(sk&&!R.laterEndAsked){R.laterEndAsked=true;rtChoose(R,{kind:"end",id:sk,say:R.exitKind!=="later"});return true}return}
  if(R.choseAt!==cur&&(R.exitKind==="ask"||R.exitKind==="choices")){R.choseAt=cur;var c={kind:R.exitKind,id:nx,say:false};
    // round P10.7g (_4.7 W1): Choices offer a related place not on the route (world/suggest-moments.js route.suggest), its line said
    if(c.kind==="choices"){c.add=firstAnswer("route.suggest",R)||null;if(c.add&&c.add.line)c.say=true}rtChoose(R,c);return true}});

/* a moment shown: its line said (the stop's last line already said the choices'), its chips on the balloon; without a choice the route
   goes on after the ladder's time (Skip waits: the tour is paused) */
function rtChoose(R,c){R.choose=c;var line=rtChooseLine(R,c);if(ui.wt){ui.wt.size="caption";ui.wt.key=""}
  clearTimeout(R.chooseT);if(c.kind!=="skip")R.chooseT=setTimeout(function(){if(ui.route===R&&R.choose===c)rtPick(R,RT_CHOOSE_DEF[c.kind])},rtChooseWait());
  emit("route.choose",c.kind);if(c.say!==false&&line)rtSay(line);else renderGuide();if(typeof wtKick==="function")wtKick()}
var RT_CHOOSE_DEF={choices:"next",ask:"next",near:"notnow",end:"endtour"};
function rtChooseLine(R,c){if(c.add)return c.add.line;if(c.kind==="skip")return rtFill(TXT("rt_skip_q"),[rtName(c.id)]);if(c.kind==="near")return rtFill(TXT("rt_later_near"),[rtName(c.id)]);if(c.kind==="end")return rtFill(TXT("rt_later_end"),[rtName(c.id)]);
  // round P10.4 (call 129 b): the minutes of the plan Azu offers (the fitted plan's honest minutes), not the visit's clock
  return""}
/* Azu says a line now (the teleprompter and the balloon show it) */
function rtSay(line,then){stopSpeech();G.tpText=line;renderGuide(line);var done=false,go=function(){if(done)return;done=true;if(then)then()};say(line,function(i){markWord(i,null)},go);if(then)setTimeout(go,rtSecs(line)*1000+1500)}
/* the answers of the moment asked, the default first (highlighted): [key, label, main]; a title for the time-short offer */
function rtChoiceList(R){var c=R.choose,fun=audienceNow()==="fun",it=[],t="";
  if(c.kind==="choices"){var alt=rtJumpTo(R);it=[["next",rtFill(TXT("rt_next"),[rtName(c.id)]),1],["skip",rtFill(TXT("rt_c_skip"),[rtName(c.id)])]];if(!fun&&alt&&alt!==c.id)it.push(["jump",rtFill(TXT("rt_c_jump"),[rtName(alt)])]);
    // round P10.7g: Add a related place (the honest minutes on the chip; Expert its reason as the title line); Fun one big chip in two
    if(c.add){var ad=["add",rtFill(TXT("sg_add"),[rtName(c.add.id)],{1:fmtNum(c.add.min)})];if(fun)it=[it[0],ad];else{it.splice(1,0,ad);t=c.add.reason||""}}if(!fun)it.push(["end",TXT("rt_c_end")])}
  else if(c.kind==="ask")it=[["next",rtFill(TXT("rt_next"),[rtName(c.id)]),1],["end",TXT("rt_c_end")]];
  else if(c.kind==="skip")it=[["seen",TXT("rt_seen")],["later",TXT("rt_later")]];
  else if(c.kind==="near")it=[["hear",TXT("rt_hear_now"),1],["notnow",TXT("rt_not_now")]];
  else if(c.kind==="end")it=[["hear",TXT("rt_hear_now"),1],["endtour",TXT("rt_end_tour")]];
  return{title:t,items:it,fun:fun}}
/* "another stop first": the most related stop still ahead (round P10.7g, _4.7 W1: world/suggest-moments.js route.jumpTo), else the
   plan's second */
function rtJumpTo(R){return firstAnswer("route.jumpTo",R)||R.state.order[1]||null}
/* the chips on the balloon */
function rtChoiceChips(R){var l=rtChoiceList(R);return'<span class="rt-choices'+(l.fun?" rt-choices--big":"")+'" role="group" data-rtchoose="'+R.choose.kind+'">'+(l.title?'<small class="rt-ctitle">'+esc(l.title)+'</small>':"")+
  l.items.map(function(x){return compHtml("chip",{label:x[1],on:!!x[2],attrs:' data-rtc="'+x[0]+'"'})}).join("")+'</span>'}
on("wt.balloon",function(){var R=ui.route;if(!R||!R.choose||!G.on)return;return rtChoiceChips(R)});
/* the balloon docked at the screen's edge (its place out of view, Away) shows no chips: the same chips come in the Stop toast's Message
   by Azu instead, so a choice is never hidden (Unity: the same chip row in a UI Toolkit toast); checked every half second while asked */
function rtChooseToastSync(){var R=ui.route,c=R&&R.choose,shown=!!ph.querySelector(".wt-ball [data-rtchoose]"),t=ph.querySelector(".rt-ctoast");
  if(!c||!G.on||shown||ui.route!==R){if(t)t.remove();return}if(t&&t.dataset.k===c.kind)return;if(t)t.remove();var w=document.createElement("div");
  var l=rtChoiceList(R);w.innerHTML=compHtml("message",{form:"toast",stack:true,text:G.tpText||"",sub:l.title,role:"status",hook:"rt-offer rt-ctoast",attrs:' data-k="'+c.kind+'" data-rtchoose="'+c.kind+'"',
    actions:l.items.map(function(x){return{label:x[1],kind:x[2]?"main":"soft",size:"s",width:"full",attrs:' data-rtc="'+x[0]+'"'}})});var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
setInterval(rtChooseToastSync,500);on("route.choose",function(){setTimeout(rtChooseToastSync,0)});
/* while the chips show, the balloon gives them its whole width (no picture beside them) */
on("wt.pic",function(){var R=ui.route;if(R&&R.choose&&G.on)return false});

/* ----- a choice made (a tap, the Mini's Next for the default, or the wait) ----- */
function rtPick(R,k){var c=R.choose;if(!c||ui.route!==R||!k)return;clearTimeout(R.chooseT);R.choose=null;var cur=R.stops[R.i].place,ctx=function(){return rtCtx(R,rtHere())},go=function(){if(!rtAfterStop(R))rtTourEnd()};
  if(c.kind==="choices"||c.kind==="ask"){if(k==="next")return go();if(k==="skip")return rtChoose(R,{kind:"skip",id:c.id,after:true});if(k==="end")return rtEndHere(R);
    if(k==="jump"){var alt=rtJumpTo(R);if(alt)R.state=routeReduce(R.state,{type:"jump",id:alt},ctx());rtSave(R);return go()}
    if(k==="add"&&c.add){var said=sgAddToRoute(R,c.add);emit("suggest.answered","add",c.add.id);if(said)return rtSay(said,go);return go()}}
  if(c.kind==="skip"&&(k==="seen"||k==="later")){R.state=routeReduce(R.state,{type:"skip",id:c.id,how:k},ctx());rtSave(R);rtLog("route_skipped",R,rtName(c.id)+" ("+(k==="seen"?"Seen it":"Later")+")");emit("route.skipped",c.id,k);
    if(c.after)return go();
    // the stop playing now skipped at its start: on to the plan's next, else the route's end
    R.choseAt=cur;if(G.paused)G.paused=false;var nx=routeNext(R.state);if(nx){rtLinkStart(rtIdx(R,nx),rtLinkLine(cur,nx));return}
    return rtSay(rtFill(TXT("rt_end"),null,{0:fmtNum(R.stops.length)}),rtTourEnd)}
  if(c.kind==="near"||c.kind==="end"){if(k==="hear"){R.state=routeReduce(R.state,{type:"jump",id:c.id},ctx());R.choseAt=cur;rtSave(R);return go()}if(k==="notnow")return go();if(k==="endtour")return rtTourEnd()}}
/* End here: the route ends early, said warmly, then What next? (logged as abandoned at its stop) */
function rtEndHere(R){R.abandon=true;R.endWhy="End here at "+rtName(R.stops[R.i].place);rtSay(rtFill(TXT("rt_end_here"),null,{0:fmtNum(R.state.done.length),1:fmtNum(R.stops.length)}),rtTourEnd)}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rtc]");if(!t||!ui.route)return;e.stopPropagation();e.preventDefault();feedback("tap");rtPick(ui.route,t.dataset.rtc)},true);
/* the Mini's Next: at a stop's start it asks Skip; while a choice shows it takes the default */
on("next.answer",function(how){var R=ui.route;if(!R||how!=="skip"||!G.on||R.phase!=="stop"||!rtStopNow())return;if(R.choose){if(R.choose.kind!=="skip")rtPick(R,RT_CHOOSE_DEF[R.choose.kind]);return true}
  var st=D.tour.guideSteps[G.i];if(!st||st.act!=="teaser")return;pauseTour();rtChoose(R,{kind:"skip",id:R.stops[R.i].place,start:true});return true});
/* Play while Skip asks: the stop goes on, the question goes */
on("resumeTour.answer",function(){var R=ui.route;if(R&&R.choose&&R.choose.kind==="skip"&&R.choose.start){R.choose=null;renderGuide()}});
/* a link or a new stop clears what was asked */
on("route.link",function(){var R=ui.route;if(R){clearTimeout(R.chooseT);R.choose=null}});
on("route.stop",function(){var R=ui.route;if(R){clearTimeout(R.chooseT);R.choose=null;R.choseAt=null}});

/* ----- the Editor: Experiences › 6.0 Shared rules › Routes (the defaults every route starts with; a crowd's row: route-crowd.js) ----- */
edPart("exp:shared",function(){return fo("exp:shared",'Routes <span class="sub">· the defaults every route starts with</span>',null,function(){
  return row("At each stop",pseg("D.wall.routeRules.atStop",RT_AT_STOP.map(function(x){return x[0]}),RT_AT_STOP.map(function(x){return x[1]})),"What the visitor sees at each stop's end (T6), by visit length (pick it on the scope bar: Quick's default is Go on by itself, Classic's and Deep's Choices). Go on by itself: the link to the next place starts at once. Ask: Azu asks “Ready for the next one?” with Next along the wall and End here. Choices: Next along the wall (the default, highlighted), Skip the next place (Seen it or Later), another stop first and End here (Fun sees the two big ones). Without a choice the route goes on after the ladder's Closer time. Skip at a stop's start (the Mini's Next) is always offered. Unity: RouteRules (PROPOSED), read by RouteRunner.")+
    pipe("expShared.rows","")},2)});
rowDemos({"D.wall.routeRules.atStop":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",from:"start",pose:true})},ring:".wtour|.gdock"}});

/* ----- the voice registry: the lines of this round (the choices and Ask with each next place, Skip and Later for each place, the
   time-short offer with each place for a plan of 3, 4 and 5 minutes (round P10.4, call 129 b), End here, a crowd's three answers for each place) ----- */
on("voice.lines",function(V){D.wall.routes.forEach(function(r){if(rtStoryOf(r))return;var stops=rtStops(r).map(function(s){return s.place}),nm=L(r.name),O="world/route-choices";V.auds(function(a){var who=AUDN[a]||a,at=" ("+who+")";
  stops.forEach(function(id){var n=rtName(id);V.add(O,"Routes · "+nm+" · the choices, next "+n+at,rtFill(TXT("rt_choose"),[n]));V.add(O,"Routes · "+nm+" · Ask, next "+n+at,rtFill(TXT("rt_ask"),[n]));
    V.add(O,"Routes · "+nm+" · Skip "+n+"?"+at,rtFill(TXT("rt_skip_q"),[n]));V.add(O,"Routes · "+nm+" · Later on the way: "+n+at,rtFill(TXT("rt_later_near"),[n]));V.add(O,"Routes · "+nm+" · Later at the end: "+n+at,rtFill(TXT("rt_later_end"),[n]));
    V.add(O,"Routes · "+nm+" · busy, on the picture: "+n+at,rtFill(TXT("rt_busy_picture"),[n]));V.add(O,"Routes · "+nm+" · busy, wait: "+n+at,rtFill(TXT("rt_busy_wait"),[n]));
    stops.forEach(function(o){if(o!==id)V.add(O,"Routes · "+nm+" · busy by "+n+", "+rtName(o)+" first"+at,rtFill(TXT("rt_busy_other"),[n,rtName(o)]))})});
  for(var k=0;k<stops.length;k++)V.add(O,"Routes · "+nm+" · End here, "+k+" seen"+at,rtFill(TXT("rt_end_here"),null,{0:fmtNum(k),1:fmtNum(stops.length)}))})})});
