/* A route interrupted and resumed (round P10.1, call 121 b; study _4.5.1 §4.3; Unity, all PROPOSED: RouteResume over RouteRunner, the
   offer a UI Toolkit toast by the guide button, the saved place PlayerPrefs "RoutePlace.<routeId>" as JSON).
   - Looking away, lowering the phone, tracking briefly lost: not an interruption (the tour on the wall goes on, world/look-away.js).
   - A detour (another place tapped, its card, Ask, another tour, a game or a scene, Explore) holds the route (ui.routeHeld): its state
     kept, the stop it cut done, partial or fresh (routeCutState). The moment the detour ends (the phone back on the wall with nothing
     open) the offer shows by Azu and the ✦: "Continue the tour · next: the Torreão → 2 m" and "End the tour", for 8 s, the Stop toast's
     Message (one offer, one look). For 2 min after it the route's line and the pointer to its next stop stay, dimmed; a tap on either
     continues (world/route-way.js). After that "Continue the tour (stop 3 of 4)" stays in the ✦ menu and on Explore's row, with Start
     again beside it. Never automatic: a visitor who opened a card may have wanted to leave the route.
   - The Mini's Stop holds it too (the Stop toast offers the route's Continue); a pause becomes Stopped after 2 min, and so does a walk-off
     (the page hidden or tracking lost for 2 min; the offer on return). End, the route's end and a new route end it for good.
   - Saved under tilestories.routePlace.<id> with guide/saved-place.js's rules and words: offered on the next visit (a reload), forgotten
     after Forget after (7 days), a route changed since (its stops or Type) starts again and Azu says so once (sv_changed); Settings'
     Forget clears it.
   - The Lab's clock (LAB.rtClock, the preview bar's +2 min while a route plays or is held) stands in for the minutes passing. */
ui.routeHeld=null;
var RT_KEY="tilestories.routePlace.";
/* ----- the saved place (the browser's storage as guide/saved-place.js keeps it, every access wrapped) ----- */
function rtSavedRead(id){var s=svStore(),v=null;if(s){try{v=s.getItem(RT_KEY+id)}catch(e){v=null}}else v=G.svMem["route:"+id]||null;try{return v?JSON.parse(v):null}catch(e){return null}}
function rtSave(R){if(!R||!D.guide.svOn)return;var st=R.state,o={v:1,id:R.id,ver:st.ver,len:R.len,t:svNow()+(+LAB.rtClock||0),visit:G.svVisit,state:{done:st.done,skipped:st.skipped,partial:st.partial,order:st.order}},v=JSON.stringify(o),s=svStore();
  if(!s){G.svMem["route:"+R.id]=v;return}try{s.setItem(RT_KEY+R.id,v)}catch(e){G.svBlocked=true;G.svMem["route:"+R.id]=v}}
function rtDrop(id){delete G.svMem["route:"+id];var s=svStore();if(!s)return;try{s.removeItem(RT_KEY+id)}catch(e){}}
/* a place kept from an earlier visit: {o} offered, or {o, expired} / {o, changed} (not offered), or null */
function rtSavedState(id){var o=rtSavedRead(id),r=rtRoute(id);if(!o||!r||o.visit===G.svVisit)return null;var d=SV_DAYS[D.guide.svForget],age=svNow()+(+LAB.rtClock||0)-(+o.t||0);
  if(d&&age>d*864e5)return{o:o,expired:true};if(o.ver!==rtVer(r))return{o:o,changed:true};return{o:o}}
/* a new start of a route whose kept place has changed says so once (the existing sv_changed line) */
function rtChangedNotice(id){var s=rtSavedState(id);return!!(s&&s.changed&&D.guide.svOn)}
/* the one offer back into a held or kept route: its words "Continue the tour (stop 3 of 4)"; null when nothing is offered */
/* (round P10.11: a route paused on the stack by a switch, world/route-stack.js, is offered even while another route plays) */
function rtHeldOffer(id){var stk=routeStackFind(ui.routeStack,id),H=ui.routeHeld,st=null;if(stk)st=stk.state;else{if(ui.route||G.story&&G.story.route===id)return null;if(H&&H.id===id)st=H.state;else if(!H&&D.guide.svOn){var s=rtSavedState(id);if(s&&!s.expired&&!s.changed)st=s.o.state}}
  if(!st)return null;var n=rtStops(rtRoute(id)).length,k=Math.min(n,(st.done||[]).length+1);return{label:fmt(TXT("rt_continue"),fmtNum(k),fmtNum(n)),id:id,n:k,m:n}}

/* ----- holding the route ----- */
/* the route playing now held: the stop it cut (what was heard: done, partial or fresh), why, the saved place */
function rtSuspend(kind,why,place){var R=ui.route;if(!R)return;if(!R.cutRun&&R.phase==="stop"&&G.on&&rtStopNow())R.cutRun=rtRun(R);var ctx=rtCtx(R,rtHere());
  if(R.phase==="stop"&&R.cutRun)R.state=routeReduce(R.state,{type:"stopCut",id:R.stops[R.i].place,run:R.cutRun},Object.assign({},ctx,{now:R.cutT||ctx.now}));
  R.cutRun=null;R.cutT=0;R.state=routeReduce(R.state,{type:kind==="walkoff"?"walkoff":kind==="detour"?"detour":"stopped",kind:why,id:kind==="detour"?place||"":""},ctx);
  ui.route=null;ui.routeHeld=R;R.holdKind=null;R.holdWhy=null;R.holdPlace=null;R.offered=false;R.offerAt=0;R.heldAt=rtNow();rtListClose(true);if(ui.wt&&ui.wt.link){ui.wt.link=null;wtEnd()}
  // the route owns the way back: the POI tour's own Stop place is not offered beside it
  G.resumeAt=null;rtSave(R);emit("route.held",kind);if(typeof worldKick==="function")worldKick()}
/* what was heard, read before the tour stops (its step and its sentence are still there) */
on("stopTour.before",function(){var R=ui.route;if(R&&!R.arriving&&!R.starting&&R.phase==="stop"&&rtStopNow()&&!R.cutRun)R.cutRun=rtRun(R)});
/* the Mini's Stop: Stopped (the Stop toast offers the route's Continue), not a detour */
on("stopTap.answer",function(){var R=ui.route;if(R&&G.on){R.holdKind="stopped";R.holdWhy="Stop"}});
/* Continue (the offer, the ✦ menu, Explore, the Stop toast, the dimmed line or pointer): planned again from where the visitor now stands;
   at a stop the visitor chose (a bead) that stop first. A route kept from an earlier visit is rebuilt from its saved state */
/* round P10.11: Continue during another route is a switch (the Butterfly, route.switch); a story route continues as its story (route.continue:
   world/story-route.js); a route paused on the stack comes off it (the held one, if any, goes on it: its place kept too) */
function rtContinue(id,at){var r0=rtRoute(id);if(r0&&firstAnswer("route.switch",r0,{cont:true,at:at})===true)return;if(firstAnswer("route.continue",id,at)===true)return;
  var H=ui.routeHeld,T0=routeStackTake(ui.routeStack,id);if(T0.rec&&(!H||H.id!==id)){ui.routeStack=T0.rest;if(H)ui.routeStack=routeStackPush(ui.routeStack,H,ROUTE_FLEX.stack_max);ui.routeHeld=H=T0.rec}
  if(!H||H.id!==id){var s=rtSavedState(id);if(!s||s.expired||s.changed){rtStart(id,{why:"continue"});return}
    var r=rtRoute(id),stops=rtStops(r),len=rtLen();H={id:id,len:len,plan:rtPlan(r,len),stops:stops,i:-1,phase:"stop",why:"continue",from:"",played:true,state:Object.assign(routeCopy(s.o.state),{id:id,ver:s.o.ver,len:len})};
    // an earlier visit: a cut stop always starts with "Where we were: …" (guide/saved-place.js's rule), never mid-sentence
    Object.keys(H.state.partial).forEach(function(k){H.state.partial[k]=Object.assign({},H.state.partial[k],{t:0})})}
  ui.routeHeld=null;rtOfferHide();if(typeof hideStopUi==="function")hideStopUi();if(G.on)stopTour();tapClose();rtListClose(true);if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
  var R=H;ui.route=R;R.holdKind=null;R.holdWhy=null;R.played=true;var ctx=rtCtx(R,rtHere());R.state=routeReduce(R.state,{type:"continue"},ctx);if(at)R.state=routeReduce(R.state,{type:"jump",id:at},ctx);
  var nx=routeNext(R.state);if(!nx){rtEndRoute("nothing left");return}R.back=!R.state.partial[nx];emit("route.continued",id);
  // round P10.3: when the visitor leads, Continue goes back to leading (the line and the pointer to the next); a stop chosen plays now
  if(!at&&firstAnswer("route.link",R,rtIdx(R,nx),undefined)===true)return;rtGo(rtIdx(R,nx))}
/* the app closed or reloaded mid-route (the next visit): the place saved with the stop playing cut where it is (done, partial or fresh) */
function rtLeaving(){var R=ui.route;if(!R)return;var st=R.state;if(R.phase==="stop"&&G.on&&rtStopNow())st=routeReduce(st,{type:"stopCut",id:R.stops[R.i].place,run:rtRun(R)},rtCtx(R,rtHere()));rtSave(Object.assign({},R,{state:st}))}
window.addEventListener("pagehide",rtLeaving);
/* the phone back on the wall with nothing open: a detour is over */
function rtFree(){return!G.on&&ui.view==="main"&&ui.stop==="closed"&&!ui.tap&&!["ask","settings","contents","howknow","credits","try"].some(function(o){return overlayOn(o)})}
/* the route kept visible (dimmed) after the offer: 2 min */
function rtHeldDim(){var H=ui.routeHeld;return!!H&&!!H.offerAt&&rtNow()-H.offerAt<ROUTE_FLEX.kept_s*1000}

/* ----- the clock's beat: a pause becomes Stopped, a walk-off, the detour's end and its offer ----- */
function rtResumeTick(){var R=ui.route,H=ui.routeHeld,now=rtNow();
  if(R){if(G.on&&G.paused&&!R.list&&R.phase==="stop"){if(!R.pauseT)R.pauseT=now;else if(now-R.pauseT>=ROUTE_FLEX.pause_s*1000){R.holdKind="stopped";R.holdWhy="a long pause";if(rtStopNow())R.cutRun=rtRun(R);R.cutT=R.pauseT;R.pauseT=0;stopTour();return}}else R.pauseT=0;
    var gone=document.hidden||!!(ui.wt&&ui.wt.look&&ui.wt.look.state===LOOK_STATES[4]);if(gone){if(!R.goneT)R.goneT=now;else if(now-R.goneT>=ROUTE_FLEX.walkoff_s*1000){R.holdKind="walkoff";R.holdWhy="walked off";R.cutT=R.goneT;R.goneT=0;if(G.on)stopTour();else rtSuspend("walkoff","walked off");return}}else R.goneT=0}
  if(H&&!H.offered&&H.state.held&&H.state.held.kind!=="stopped"&&rtFree()&&!document.hidden){H.offered=true;H.state=routeReduce(H.state,{type:"detourEnded"},rtCtx(H,rtHere()));H.offerAt=now;rtSave(H);if(ui.view==="main"&&!G.on)renderPhone(false);rtOfferShow(H);if(typeof worldKick==="function")worldKick()}
  if(H&&H.offerAt&&now-H.offerAt>=ROUTE_FLEX.offer_s*1000)rtOfferHide();
  if(H&&H.offerAt&&!H.dimOver&&!rtHeldDim()){H.dimOver=true;if(typeof worldKick==="function")worldKick();if(ui.view==="main"&&!G.on)renderPhone(false)}}
setInterval(rtResumeTick,500);document.addEventListener("visibilitychange",rtResumeTick);

/* ----- the offer: the Stop toast's Message, by Azu and the ✦ ----- */
function rtOfferHtml(H){var r=rtRoute(H.id),nx=routeNext(H.state),far=nx?wallFar(nx):"";
  return compHtml("message",{form:"toast",stack:true,text:rtRouteName(r),role:"status",hook:"rt-offer",attrs:' aria-label="'+esc(rtRouteName(r))+'"',
    actions:[{label:rtFill(TXT("rt_continue_next"),[nx?rtName(nx):""])+(far?" "+far:""),kind:"main",size:"s",width:"full",attrs:' data-rtoff="cont"'}],quiet:[{label:TXT("rt_end_tour"),kind:"soft",size:"s",attrs:' data-rtoff="end"'}]})}
function rtOfferShow(H){rtOfferHide();var w=document.createElement("div");w.innerHTML=rtOfferHtml(H);var d=w.firstChild;ph.appendChild(d);placeStopUi(d);emit("route.offer",H.id)}
function rtOfferHide(){ph.querySelectorAll(".rt-offer").forEach(function(x){x.remove()})}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-rtoff]");if(!b)return;e.stopPropagation();e.preventDefault();var H=ui.routeHeld;rtOfferHide();if(!H)return;feedback("tap");
  if(b.dataset.rtoff==="cont")rtContinue(H.id);else rtEndRoute("End")},true);
/* the Stop toast during a route: the route's own Continue and Start again */
on("stopToast.offer",function(){var H=ui.routeHeld;if(!H)return;var of=rtHeldOffer(H.id);return of?{label:of.label}:undefined});
on("stopToast.continue",function(){var H=ui.routeHeld;if(!H)return;rtContinue(H.id);return true});
on("stopToast.again",function(){var H=ui.routeHeld;if(!H)return;rtStart(H.id,{why:"the Stop toast"});return true});
/* the ✦ menu: Continue the tour (stop 3 of 4) and Start again, first, while a route is held or kept */
on("gb.items",function(out){if(G.on)return out;var r=D.wall.routes[0];if(!r||!rtHeldOffer(r.id))return out;return["rt_cont","rt_again"].concat(out)});
on("gb.item",function(k){var r=D.wall.routes[0];if(!r)return;if(k==="rt_cont"){var of=rtHeldOffer(r.id);return of?{title:of.label,line:L(r.name),icon:"play"}:undefined}if(k==="rt_again")return{title:TXT("sv_again"),line:L(r.name),icon:"again"}});
on("gb.go",function(k){var r=D.wall.routes[0];if(!r)return;if(k==="rt_cont"){rtContinue(r.id);return true}if(k==="rt_again"){rtStart(r.id,{why:"the ✦ menu"});return true}});
/* Settings' Forget: the route's place goes with the visitor's */
on("profileChanged",function(k){if(k!=="forget")return;D.wall.routes.forEach(function(r){rtDrop(r.id)});ui.routeHeld=null;ui.routeStack=[];rtOfferHide()});
/* ----- Lab only: the clock +2 min (the preview bar, developer-only, while a route plays or is held) ----- */
/* round P10.4: also once the visit's clock runs (the welcome starts it): the finish times and the notice past the visitor's time (round
   P10.7d, world/time-panel.js) can be tried */
on("ptool.html",function(h){return ui.route||ui.routeHeld||ui.rtVisitT0?h+'<button type="button" data-pt="rtclock" title="'+TXH("pbar_tip_rtclock")+'">'+TXH("pbar_rtclock")+'</button>':h});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="rtclock"]');if(!b)return;e.stopPropagation();e.preventDefault();LAB.rtClock=(+LAB.rtClock||0)+120000;rtResumeTick()},true);
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("route.resume",{cls:"offer",priority:28,pace:"own",name:"Resume a held route (8 s)",node:"6.1",unity:"RouteResumeRule"});
