/* Parallel Tracks: the Butterfly and the route stack (round P10.11; study _4.5.1 §4.1's Parallel Tracks, §4.3 "another route starts": a
   switch; the work plan's Butterfly Prompt and its stack of paused circuit states; Unity PROPOSED: RouteStack over RouteRunner, the prompt
   a UI Toolkit toast by the guide, the stack kept with the RoutePlace saves).
   - Another route started while a route plays (Explore › Tours, the welcome, a Continue of another route) asks first, by the guide: "Switch
     to … ? Your place here is kept" · Switch · Stay on this one. Never automatic, never a lost place.
   - Switch: the route playing is held where it is (a list route as a detour: its cut stop done, partial or fresh, routeCutState; a story
     route at its stop) and goes on the stack (ui.routeStack, the most recent last, at most ROUTE_FLEX.stack_max); then the other plays.
   - Every route on the stack says Continue the tour (stop n of m) on Explore's row and in the ✦ menu (the most recent); Continue takes it
     off the stack and resumes it by §4.3's rules (the cut stop within 2 min at its sentence, later with "Where we were"; a story route
     from its stop's first beat).
   - When the route switched to ends, the most recent paused route is offered back (a list route: the detour's own offer, world/route-resume.js;
     a story route: the ✦ menu and Explore). */
ui.routeStack=[];ui.rsAsk=null;
["rt_switch","rt_switch_yes","rt_switch_no"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the route playing now: a list route (ui.route) or a story route (a story told with its route); else the route held by a detour (call 193 b,
   the Time round: any detour, an open card, Ask, a scene, the Stop or Explore, holds it, so another route started from anywhere, the
   welcome's chips, My list, Explore, asks the Butterfly and the held route goes on the stack instead of ending) */
function rsPlaying(o){if(ui.route)return{id:ui.route.id,kind:"list"};if(G.story&&G.story.route)return{id:G.story.route,kind:"story"};
  if(ui.routeHeld)return{id:ui.routeHeld.id,kind:"held"};return null}
/* rtStart and rtContinue ask here first: another route playing is a switch (o.switched: the visitor said Switch) */
on("route.switch",function(r,o){var cur=rsPlaying(o);if(!cur||cur.id===r.id||o&&o.switched)return;rsAsk(r,o||{},cur);return true});
function rsAsk(r,o,cur){rsHide();ui.rsAsk={id:r.id,o:o,from:cur.id};var line=fmt(TXT("rt_switch"),rtRouteName(r)),w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"dialog",hook:"rt-offer rs-ask",attrs:' aria-label="'+esc(line)+'"',
    actions:[{label:TXT("rt_switch_yes"),kind:"main",size:"s",width:"full",attrs:' data-rsw="yes"'}],quiet:[{label:TXT("rt_switch_no"),kind:"soft",size:"s",attrs:' data-rsw="no"'}]});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d);stopSpeech();say(line,function(){},function(){});emit("route.butterfly",r.id,cur.id);if(typeof gdLog==="function")gdLog("route","the Butterfly: switch from "+rtRouteName(rtRoute(cur.id))+" to "+rtRouteName(r)+"?")}
function rsHide(){ph.querySelectorAll(".rs-ask").forEach(function(x){x.remove()})}
/* Switch: the route playing held and pushed on the stack, then the other started (or continued) */
function rsSwitch(){var A=ui.rsAsk;ui.rsAsk=null;rsHide();if(!A)return false;var r=rtRoute(A.id),cur=rsPlaying(A.o);if(!r)return false;
  if(cur&&cur.kind==="held"){var Hh=ui.routeHeld;ui.routeHeld=null;rtOfferHide();Hh.kind="list";ui.routeStack=routeStackPush(ui.routeStack,Hh,ROUTE_FLEX.stack_max)}
  else if(cur&&cur.kind==="list"){var old=ui.routeHeld;if(old){ui.routeHeld=null;ui.routeStack=routeStackPush(ui.routeStack,old,ROUTE_FLEX.stack_max)}var R=ui.route;R.holdKind="detour";R.holdWhy="switched to another route";R.holdPlace="";
    if(G.on)stopTour();else rtSuspend("detour","switched to another route");var H=ui.routeHeld;if(H){ui.routeHeld=null;H.kind="list";ui.routeStack=routeStackPush(ui.routeStack,H,ROUTE_FLEX.stack_max)}}
  else if(cur)storyEnd("switched to another route");
  emit("route.switched",cur&&cur.id,r.id);var o=Object.assign({},A.o,{switched:true});if(o.cont)rtContinue(r.id,o.at);else rtStart(r.id,o);return true}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rsw]");if(!b)return;e.preventDefault();e.stopPropagation();feedback("tap");
  if(b.dataset.rsw==="yes")rsSwitch();else{ui.rsAsk=null;rsHide();stopSpeech()}},true);
/* the route switched to has ended: the most recent paused list route is offered back as a detour's end is (its own Continue offer) */
on("route.ended",function(why){if(why==="a new route"||ui.route||ui.routeHeld||G.story&&G.story.route)return;var top=(ui.routeStack||[]).slice(-1)[0];if(!top||top.kind!=="list")return;
  ui.routeStack=routeStackTake(ui.routeStack,top.id).rest;top.offered=false;top.offerAt=0;top.dimOver=false;ui.routeHeld=top});
/* the ✦ menu: Continue the most recent paused route (stop n of m), first */
on("gb.items",function(out){if(G.on||G.story)return out;var top=(ui.routeStack||[]).slice(-1)[0];if(!top||!rtHeldOffer(top.id))return out;return["rs_cont"].concat(out)});
on("gb.item",function(k){if(k!=="rs_cont")return;var top=(ui.routeStack||[]).slice(-1)[0],of=top&&rtHeldOffer(top.id);return of?{title:of.label,line:rtRouteName(rtRoute(top.id)),icon:"play"}:undefined});
on("gb.go",function(k){if(k!=="rs_cont")return;var top=(ui.routeStack||[]).slice(-1)[0];if(top)rtContinue(top.id);return true});
/* the voice registry: the Butterfly's line for each route it can switch to */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";D.wall.routes.concat(typeof rthRoutes==="function"?rthRoutes():[]).forEach(function(r){
  V.add("world/route-stack","Routes · the Butterfly: switch to "+rtRouteName(r)+who,fmt(V.tx("rt_switch"),rtRouteName(r)))})})});
