/* A stop blocked by a crowd (round P10.2, call 121 e, Q7 a; study _4.5 C6, _4.5.1 §4.2 "Crowds / a blocked stop"; Unity, PROPOSED: CrowdRule,
   a tracking-quality timer per section: the wall not found at that stop's section for 5 s while the phone is up).
   - The Lab stands in for the camera with the preview bar's developer-only "Crowd in front" switch: it marks the route's next stop
     blocked (routeReduce's blocked: 3 min, then it is tried again); off, it is free again.
   - What the route does is the author's "When a stop is blocked" (Experiences › 6.0 Shared rules › Routes): Another first (the default:
     the planner moves the stop to the end of the plan and the route goes to the next one, "Busy over by the palace? Let's see the
     church first and come back later!"), On the picture (the stop plays now on the rest view, the wall's photo) or Wait. A story (kept
     order) offers only the picture or a wait; when the blocked stop is the last one left, the picture comes first.
   - Offered, never forced: Azu's line comes with the two other answers in the Stop toast's Message by Azu (as the offer after a detour,
     8 s), so the visitor can change it whether the balloon is by the place or docked at the screen's edge. */
D.wall.routeRules.blocked="other";LAB.crowd=false;
["rt_busy_other","rt_busy_picture","rt_busy_wait"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var RT_BLOCKED=[["other","Another first"],["picture","On the picture"],["wait","Wait"]];

/* what the route does for a blocked stop: the author's rule, held to what this route and this moment allow */
function rtBusyRule(R,id){var r=D.wall.routeRules.blocked,kept=routeKind(rtRoute(R.id))==="kept",left=routeLeft(rtPS(rtRoute(R.id),R.stops),R.state).filter(function(s){return s.id!==R.stops[R.i].place||R.phase!=="stop"});
  if(r==="other"&&(kept||left.length<=1))r="picture";return r==="picture"||r==="wait"?r:"other"}
/* the next stop: the plan's first during a link, its second during a stop (the first is the stop playing) */
function rtBusyNext(R){var o=R.state.order;return R.phase==="link"?o[0]:o[1]||null}
/* the switch: a crowd in front of the next stop (on), or gone (off) */
function rtCrowd(on){LAB.crowd=!!on;var R=ui.route;if(!R)return;var ctx=rtCtx(R,rtHere());
  if(!on){if(R.busy){R.state=routeReduce(R.state,{type:"unblocked",id:R.busy.id},ctx);R.busy=null;rtSave(R);if(typeof wtKick==="function")wtKick()}return}
  var id=rtBusyNext(R);if(!id)return;R.busy={id:id,rule:rtBusyRule(R,id)};if(R.phase==="link")rtBusyAct(R);else emit("route.busy",id)}
/* the rule acted: Another first plans without it (the link turns to the new next), On the picture glides the rest view there, Wait waits */
function rtBusyAct(R){var b=R.busy;if(!b)return;var ctx=rtCtx(R,rtHere()),from=R.stops[R.i].place;b.shown=true;
  if(b.rule==="other"){R.state=routeReduce(R.state,{type:"blocked",id:b.id},ctx);var nx=R.phase==="link"?routeNext(R.state):R.state.order[0];b.first=nx;rtSave(R)}
  else if(R.state.blocked&&R.state.blocked[b.id]){R.state=routeReduce(R.state,{type:"unblocked",id:b.id},ctx);rtSave(R)}
  var line=b.rule==="other"?rtFill(TXT("rt_busy_other"),[rtName(b.id),rtName(b.first||b.id)]):rtFill(TXT(b.rule==="picture"?"rt_busy_picture":"rt_busy_wait"),[rtName(b.id)]),to=b.rule==="other"?b.first:b.id;
  R.busyLine=line;emit("route.busy",b.id,b.rule);rtBusyToast(R,line);
  if(b.rule==="picture"&&ui.wt){ui.wt.restBtn=true;if(typeof wtRestOn==="function")wtRestOn("crowd")}
  if(to&&R.phase==="link")rtLinkStart(rtIdx(R,to),line);else if(to){R.linkLine=line;if(!rtAfterStop(R))rtTourEnd()}}
/* at a stop's end with a crowd marked during the stop: the rule acts there, its line the link's */
on("route.afterStop",function(R){if(!R.busy||R.busy.shown)return;rtBusyAct(R);return true});
/* the offer: Azu's line and the two other answers, the Stop toast's Message by Azu, for the offer's 8 s */
function rtBusyToast(R,line){rtBusyHide();var b=R.busy,kept=routeKind(rtRoute(R.id))==="kept",alt=RT_BLOCKED.filter(function(x){return x[0]!==b.rule&&!(kept&&x[0]==="other")});
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"status",hook:"rt-offer rt-busy",attrs:' data-rtchoose="busy"',
    actions:alt.map(function(x){return{label:TXT("rt_busy_c_"+x[0]),kind:"soft",size:"s",attrs:' data-rtbusy="'+x[0]+'"'}})});var d=w.firstChild;ph.appendChild(d);placeStopUi(d);
  clearTimeout(R.busyT);R.busyT=setTimeout(rtBusyHide,ROUTE_FLEX.offer_s*1000)}
function rtBusyHide(){ph.querySelectorAll(".rt-busy").forEach(function(x){x.remove()})}
on("route.stop",rtBusyHide);on("route.ended",rtBusyHide);on("route.held",rtBusyHide);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-rtbusy]"),R=ui.route;if(!t||!R||!R.busy)return;e.stopPropagation();e.preventDefault();feedback("tap");
  // the visitor's own answer: back to the busy stop as the next, then that rule
  if(R.state.blocked&&R.state.blocked[R.busy.id])R.state=routeReduce(R.state,{type:"unblocked",id:R.busy.id},rtCtx(R,rtHere()));if(ui.wt&&ui.wt.rest&&t.dataset.rtbusy!=="picture"&&cameraOn()){ui.wt.restBtn=false;wtRestOff()}
  R.busy={id:R.busy.id,rule:t.dataset.rtbusy};rtBusyAct(R)},true);
/* a new route or its end: the crowd's mark goes */
on("route.started",function(){var R=ui.route;if(R)R.busy=null;if(LAB.crowd&&R)setTimeout(function(){if(ui.route===R&&LAB.crowd&&!R.busy)rtCrowd(true)},0)});

/* ----- Lab only: the preview bar's Crowd in front (developer-only, while a route plays) ----- */
on("ptool.html",function(h){return ui.route?h+'<button type="button" data-pt="crowd" aria-pressed="'+!!LAB.crowd+'" title="'+TXH("pbar_tip_crowd")+'">'+TXH("pbar_crowd")+'</button>':h});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="crowd"]');if(!b)return;e.stopPropagation();e.preventDefault();rtCrowd(!LAB.crowd);b.setAttribute("aria-pressed",String(!!LAB.crowd))},true);

/* ----- the Editor: 6.0 › Routes › When a stop is blocked ----- */
on("expShared.rows",function(h){return h+row("When a stop is blocked",pseg("D.wall.routeRules.blocked",RT_BLOCKED.map(function(x){return x[0]}),RT_BLOCKED.map(function(x){return x[1]})),"What a route does when its next stop is hidden by a crowd (C6: the wall not found at that stop's section for 5 s while the phone is up; tried again after 3 min). Another first (the default): Azu offers “Busy over by the palace? Let's see the church first and come back later!” and the stop moves to the end of the plan. On the picture: the stop plays now on the wall's photo (the rest view), for museums that prefer it. Wait: the route waits for it to clear. The visitor can always pick another of the three on the balloon. A story route offers only the picture or a wait; the last stop left goes to the picture. The Lab's preview bar has Crowd in front to try it. Unity: RouteRules, CrowdRule (PROPOSED).")});
rowDemos({"D.wall.routeRules.blocked":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo",from:"start",pose:true})},ring:".wtour|.gdock"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("route.crowd",{cls:"ask",priority:20,pace:"own",name:"A crowd: Another first, On the picture, Wait",node:"6.1",unity:"RouteCrowdRule"});
