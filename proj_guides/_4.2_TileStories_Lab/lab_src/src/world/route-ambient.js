/* The ambient pivot (round P10.3, call 126 c; study _4.5.1 §3 (Serrell: 10 s or more is engagement), §4.2 rule 9, §4.3's dwell token;
   Unity, PROPOSED: AmbientPivotRule over the tracked wall's central place, the offer a UI Toolkit toast by the mascot).
   - With no route playing (none led by Azu nor by the visitor) and no tour, a place with a card held in the view's central band
     (call 170 c: as a stop's wake, ambLookedAt) for 12 s (ROUTE_FLEX.pivot_s) makes Azu offer it, gently: "You've been looking at the palace for a while! Shall I tell you its story?",
     with Hear its story (its minutes beside it; the place's tour on the wall, as On tap's Tour starts it) and Not now, in the Stop
     toast's Message by Azu; it folds away after the offer's 8 s.
   - One offer per place, never twice for the same place in a visit; never over a card, a panel, On tap, a tip that is showing, the
     guide speaking or another offer.
   Round P10.4 (call 129 a): it stays a route rule with its own pace, outside Guidance's tip spacing, and gains the author's switch and its
   time in Experiences › 6.0 › Routes: The ambient offer (On / Off) and Look for (seconds, 12 by default; D.wall.routeRules.ambient).
   Unity: AmbientPivotRule (PROPOSED) reads RouteRules.ambient. */
scopeDeclare("D.words.tx.rt_ambient","words");
D.wall.routeRules.ambient={on:true,s:ROUTE_FLEX.pivot_s};
ui.amb={w:null,visit:null,seen:{}};
/* the author's rule (6.0): on, and the seconds a place is held in the middle before the offer (6-30, else the token) */
function ambRule(){var A=D.wall.routeRules.ambient||{},s=+A.s;return{on:A.on!==false&&A.on!=="false",s:s>=1?s:ROUTE_FLEX.pivot_s}}
/* the moment allows an offer: nothing playing, nothing over the wall, nothing being said; On tap's panel open holds it (round L2: the
   look starts again when it closes; the card that opens from it takes its place) */
/* the routes' own conditions over the one manager's free slot (services/unprompted.js unpromptedFree) */
function ambFree(){return!ui.route&&!G.on&&rtFree()&&!ph.querySelector(".rt-offer")&&unpromptedFree()}
/* every quarter second: the place in the middle (a place with a card, not offered this visit) held for 12 s */
function ambTick(){var A=ui.amb;if(A.visit!==G.svVisit){A.visit=G.svVisit;A.seen={}}var rule=ambRule();if(LAB.wall!=="lisbon"||!rule.on||!ambFree()){A.w=null;return}
  A.w=routeWake(A.w,ambLookedAt(),performance.now(),rule.s);if(!A.w.woke)return;
  // round P10.7g: the one pace (world/suggest-moments.js amb.woke): an ask due goes first, a place already heard offers its best linked
  // place, and the offer waits while the pace holds it (the look starts again)
  var wk=A.w.woke;if(firstAnswer("amb.woke",wk)===true){A.w=null;if(ph.querySelector(".rt-offer"))A.seen[wk]=true;return}ambOffer(wk)}
setInterval(ambTick,250);
/* the place the visitor is looking at (call 170 c): a place with a card, not offered this visit, held in the view's central band
   (routeBandPick, as a stop's wake: P10.7e), high or low on the picture, not only in its middle cell; null when none */
function ambLookedAt(){if(ui.view!=="main"||ui.stop!=="closed")return null;var A=ui.amb;
  return routeBandPick(D.wall.pois.filter(function(p){return p.card&&!p.soon&&!A.seen[p.id]}).map(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return{id:p.id,x:s.x,y:s.y,on:!s.behind}}),ph.offsetWidth,ph.offsetHeight)}
/* the offer: Azu's line said and shown, Hear its story and Not now */
function ambOffer(id){var A=ui.amb,p=placeById(id);A.seen[id]=true;A.w=null;var line=rtFill(TXT("rt_ambient"),[rtName(id)]),min=Math.max(1,Math.round(+tourMinutes(p.card)||1));
  ambHide();var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"status",hook:"rt-offer rt-amb",attrs:' data-ambid="'+esc(id)+'"',
    actions:[{label:TXT("rt_amb_go")+" · "+fmt(TXT("guide_duration"),fmtNum(min)),kind:"main",size:"s",width:"full",attrs:' data-amb="go"'}],quiet:[{label:TXT("rt_not_now"),kind:"soft",size:"s",attrs:' data-amb="no"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);stopSpeech();say(line,function(){},function(){});clearTimeout(A.t);A.t=setTimeout(ambHide,ROUTE_FLEX.offer_s*1000);
  if(typeof gdLog==="function")gdLog("route","ambient offer · "+rtName(id));emit("route.ambient",id)}
function ambHide(){clearTimeout(ui.amb.t);ph.querySelectorAll(".rt-amb").forEach(function(x){x.remove()})}
on("route.started",ambHide);on("screenChanged",ambHide);on("tap.opened",ambHide);
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-amb]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");
  var t=b.closest("[data-ambid]"),id=t&&t.dataset.ambid,p=id&&placeById(id);ambHide();stopSpeech();if(b.dataset.amb!=="go"||!p)return;
  // its tour on the wall, as On tap's Tour starts it
  doAction("tour",p.card,"ambient",p.id)},true);
/* ----- the voice registry: the ambient offer for each place with a card, each audience ----- */
on("voice.lines",function(V){var O="world/route-ambient";V.auds(function(a){var who=AUDN[a]||a;D.wall.pois.filter(function(p){return p.card&&!p.soon}).forEach(function(p){V.add(O,"Routes · the ambient offer: "+rtName(p.id)+" ("+who+")",rtFill(TXT("rt_ambient"),[rtName(p.id)]))})})});
/* ----- the Editor: Experiences › 6.0 Shared rules › Routes › The ambient offer (round P10.4, call 129 a) ----- */
on("expShared.rows",function(h){return h+row("The ambient offer",pseg("D.wall.routeRules.ambient.on",["true","false"],["On","Off"]),"With no route playing and no tour, a place with a card held in the middle of the view for Look for's seconds: Azu offers it once (Hear its story · its minutes, Not now), never twice for the same place in a visit, never over a card, a panel, a tip, a sentence or another offer. A route rule with its own pace: Guidance's tip spacing does not count it (call 129 a). Off: the visitor lingering is never asked. Unity: AmbientPivotRule (PROPOSED), reading RouteRules.ambient.")+
  row("Look for",pslider("D.wall.routeRules.ambient.s",6,30,1),"Seconds a place stays in the middle of the view before Azu offers it (12 by default: Serrell's 10 s or more of real engagement, the work plan's ambient pivot).",true)});
/* each row's demo: the Lisbon wall with no route, the palace in the middle (the offer comes after Look for's seconds when On) */
function ambDemo(){if(ui.route)rtEndRoute("the Editor's demo");if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);ambHide();ui.amb.seen={};rfsStand("ribeira_palace")}
rowDemos({"D.wall.routeRules.ambient.on":{wall:true,wait:0,act:ambDemo,ring:".rt-amb|.mainc"},"D.wall.routeRules.ambient.s":{wall:true,wait:0,act:ambDemo,ring:".rt-amb|.mainc"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("route.ambient",{cls:"offer",kind:"ambient",priority:30,pace:"offer",el:".rt-amb",name:"The ambient offer (a place held 12 s)",node:"7.4",unity:"AmbientOfferRule"});
