/* Your own route (round P10.7d, calls 141 a, 143; study _4.6 S5-S7, §5.5; Unity, all PROPOSED: VisitorList in VisitorProfile (PlayerPrefs),
   VisitorRoute (a runtime WallRoute instance, never an asset) played by RouteRunner and planned by RoutePlanner, VisitorRoute.ForOne).
   - The record: My list (P.favourites, every ♥) is a route the visitor owns. It joins the routes through routes.visitor, so rtRoute("mine")
     works everywhere a route is read (the runner, the line, the strip, the pointer, the choices, resume): its stops are My list's places
     that have a story, in the wall's order (left to right: the order things were added means nothing), so the planner orders them from
     where the visitor stands (Held-Karp for 12 stops or fewer). A route that plays or is held keeps the stops it started with.
   - My list's sheet: over Main AR from the list's pill by the search field (the line on the wall and the strip show the plan, read by
     world/route-way.js rtWayState through route.preview), and in place in You › My list. Its rows in the planner's order, live, each
     with its minutes at the visitor's time; a passive line (the minutes, the walking, the first place); the time panel (world/time-panel.js:
     the levels and the time control; here the rows are the place bar); Go (Azu leads) and "I'll explore them myself" (You, open).
   - Reorder (S6, call 141 a): each row's handle drags it (pointer events by the rows' real places; the drop changes P.myRoute.ids), and
     Move up / Move down for keys, switches and screen readers. A move keeps the visitor's order (P.myRoute.order "mine": world/route-plan.js
     routeKind reads it as kept); "Let the guide order it" goes back to the plan and says the walking it saves (routeOrderExtraM). Away from the
     first place of the visitor's order, Go leads there first.
   - Take me there (S7): a route of one place ("take": the summary card's button, or Go with one place in the list): the line and the
     pointer lead to it and it wakes on arrival (held in view 1.2 s), then its tour plays; already in view (within half a section), it begins.
   - Make it mine (§5.5): a route's stops copied into My list (added, each place once; its roles kept until the visitor reorders).
   State: P.myRoute {order: "plan" | "mine", ids (the visitor's order), roles (from Make it mine)}, ui.mine (the sheet, who leads each
   started route, Take me there's place). The Editor: Experiences › 6.1's read-only item "Your own route (the visitor's)". */
P.myRoute={order:"plan",ids:[],roles:{}};
ui.mine={sheet:false,who:{},take:null,drag:null,said:""};
COMP["exp:mine"]=["Experiences","Your own route"];
["mine_title","mine_line","mine_line_m","mine_go","mine_self","mine_start","mine_start_mine","mine_first_away","mine_take","mine_take_here","mine_up","mine_down","mine_drag",
 "mine_letazu","mine_extra_m","mine_extra","mine_letazu_said","mine_moved","mine_makeit","mine_made","mine_pill"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});

/* ----- the record ----- */
/* a place My list can walk to: on this wall, with a story to tell (a Coming soon place has none yet) */
function mineWalkable(id){var p=placeById(id);return!!p&&!!p.card&&!p.soon&&!!POINTS[p.card]}
/* My list's places in the route's order: the visitor's own once they moved one (places added since come last), else the wall's order */
function mineIds(){var favs=P.favourites.filter(mineWalkable);if(P.myRoute.order==="mine"){var own=P.myRoute.ids.filter(function(id){return favs.indexOf(id)>=0});return own.concat(favs.filter(function(id){return own.indexOf(id)<0}))}
  return favs.slice().sort(function(a,b){var p=placeById(a),q=placeById(b);return p.pos.x-q.pos.x||p.pos.y-q.pos.y})}
function mineStopsOf(ids){return ids.map(function(id){return{place:id,card:placeById(id).card}})}
/* the stops of the route that plays or is held now (it keeps what it started with) */
function mineRunning(id){var R=ui.route&&ui.route.id===id?ui.route:ui.routeHeld&&ui.routeHeld.id===id?ui.routeHeld:null;return R?R.stops:null}
/* the visitor's route record: "mine" (My list) or "take" (Take me there: one place) */
function mineRecord(id){var one=id==="take",stops=mineRunning(id)||(one?(ui.mine.take?mineStopsOf([ui.mine.take]):[]):mineStopsOf(mineIds()));
  return{id:id,from:"visitor",who:ui.mine.who[id]||"azu",order:one?"plan":P.myRoute.order,type:"list",roles:one||P.myRoute.order==="mine"?{}:Object.assign({},P.myRoute.roles),
    lengths:["quick","classic","deep"],name:one?D.words.tx.tap_take:D.words.tx.mine_title,stops:stops}}
on("routes.visitor",function(id){if(id==="mine"||id==="take")return mineRecord(id)});
/* the planner's order for My list now, from where the visitor stands: {order, walkM, why} */
/* (P10.13, the seam with the finale's spot, call 177 c: the sheet plans as Go's runner does (world/wall-route.js rtCtx), the show's spot
   included, so the order My list shows is the order the visitor walks) */
function minePlan(){var r=mineRecord("mine"),ps=rtPS(r,r.stops),sp=firstAnswer("route.showSpot",null);return routeOrder(ps,{kind:routeKind(r),here:rtHere(),pace:rtPaceNow(),spot:sp==null?null:sp})}

/* ----- Go ----- */
/* start the visitor's route: o.one a place (Take me there), o.who "azu" (Azu leads, the default) or "open" (I'll explore them myself) */
function mineGo(o){o=o||{};var id=o.one?"take":"mine";if(o.one)ui.mine.take=o.one;ui.mine.who[id]=o.one?"azu":o.who==="open"?"open":"azu";
  if(!mineRecord(id).stops.length)return false;mineSheetClose(true);if(ui.view==="you")goScreen("main",{stop:"closed"});return rtStart(id,{why:o.one?"take me there":"my list"})}
/* a one-place list is Take me there */
function mineGoList(who){var ids=mineIds();return ids.length===1&&who!=="open"?mineGo({one:ids[0]}):mineGo({who:who})}
/* the start: Take me there leads to its place unless it is already in view; the visitor's own order leads to its first place when it is
   away (rule 8 for the visitor's order: no picture offer, it is their own walk) */
on("route.begin",function(R,k,o){if(R.id!=="take"&&R.id!=="mine")return;var r=rtRoute(R.id),ps=rtPS(r,R.stops),h=rtHere();
  if(R.id==="mine"&&(routeKind(r)!=="kept"||r.who==="open"))return;var to=R.id==="take"?0:k,m=ps[to]&&ps[to].m;
  if(h==null||m==null||Math.abs(m-h)<=rtSectionM()/2)return;var way=rtDirWord(m<h?-1:1),nm=rtName(R.stops[to].place);
  rtLeadStart(to,rtFill(TXT(R.id==="take"?"mine_take":"mine_first_away"),[nm],{1:way}));return true});
/* the first stop's words: Your route's own start (the plan's, or the visitor's order), Take me there's when the place is right here */
on("route.entry",function(R,place){if(R.played||R.woke||(R.id!=="mine"&&R.id!=="take"))return;var nm=rtName(place);
  if(R.id==="take")return rtFill(TXT("mine_take_here"),[nm]);return rtFill(TXT(P.myRoute.order==="mine"?"mine_start_mine":"mine_start"),[null,null,nm])});

/* ----- reorder ----- */
/* move one place of the shown order (the plan's, or the visitor's) to another index: the visitor's order from now on (said once, in a
   short balloon, the first time) */
function mineMove(from,to){var ids=P.myRoute.order==="mine"?mineIds():minePlan().order;if(from<0||from>=ids.length||to<0||to>=ids.length||to===from)return;var id=ids.splice(from,1)[0];ids.splice(to,0,id);
  var was=P.myRoute.order;P.myRoute.ids=ids;P.myRoute.order="mine";P.myRoute.roles={};ui.mine.said=was!=="mine"?TXT("mine_moved"):"";feedback("tap");emit("mine.moved",id,to);minePaint()}
/* the plan's order again ("Let the guide order it"): the walking it saves, said */
function mineLetAzu(){var x=mineExtra();P.myRoute.order="plan";P.myRoute.ids=[];ui.mine.said=TXT("mine_letazu_said");feedback("done");emit("mine.letAzu",x.extra);minePaint()}
/* the walking the visitor's order adds now (m) over the plan, from where they stand: {mine, plan, extra} */
function mineExtra(){var r=mineRecord("mine"),ids=mineIds(),ps=rtPS(Object.assign({},r,{order:"mine"}),mineStopsOf(ids));return routeOrderExtraM(ps,{here:rtHere(),pace:rtPaceNow()})}

/* ----- the sheet ----- */
/* the rows in the route's order (the plan's from where the visitor stands, or the visitor's), each with its minutes at the visitor's time,
   the ♥, Move up / Move down and (Expert) the drag handle */
function mineRowsHtml(host){var ids=mineIds(),r=mineRecord("mine"),order=P.myRoute.order==="mine"?ids:minePlan().order,pl=rtPlan(r,rtWant("mine")),by={},fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0;
  (pl.stops||[]).forEach(function(s){by[s.place]=s});
  var rows=order.map(function(id,k){var p=placeById(id),nm=L(p.name),s=by[id],at=ids.indexOf(id),row=placeRow(p,{num:k+1,line:s?fmt(TXT("guide_duration"),fmtNum(Math.max(1,Math.round(s.secs/60)))):"",heart:true,attrs:' data-mineplace="'+esc(id)+'" data-minek="'+k+'"'+(host==="you"?' data-youplace="'+esc(id)+'" tabindex="0"':"")});
    var b=function(icon,word,act,off){return compHtml("iconButton",{icon:icon,size:"s",kind:"plain",aria:nameIn(TXT(word),"{0}",nm),attrs:' data-mine="'+act+'" data-minei="'+k+'"'+(off?" disabled":"")})};
    row.trail.sw='<span class="mine-ud">'+b("up","mine_up","up",k===0)+b("down","mine_down","down",k===order.length-1)+'</span>'+row.trail.sw+(fun?"":'<span class="mine-grip" data-minedrag="'+k+'" role="img" aria-label="'+esc(nameIn(TXT("mine_drag"),"{0}",nm))+'">'+uiIcon("lines")+'</span>');return row});
  // Fun: the arrows, no drag; Expert: the handle, its arrows for keys and screen readers (shown when focused; always at text L)
  return compHtml("list",{rows:rows,hook:"mine-rows"+(fun?" mine-rows--arrows":big?" mine-rows--grip mine-rows--arrows":" mine-rows--grip")})}
/* the passive line: about the minutes, the walking (Expert, once the wall's scale is verified) and the first place */
function mineLineText(){var ids=mineIds();if(!ids.length)return"";var pl=rtPlan(mineRecord("mine"),rtWant("mine")),o=P.myRoute.order==="mine"?{order:ids,walkM:mineExtra().mine}:minePlan(),w=rtWall();
  var m=audienceNow()!=="fun"&&w.verified&&o.walkM!=null;return rtFill(TXT(m?"mine_line_m":"mine_line"),[null,null,rtName(o.order[0])],{0:fmtNum(pl.min),1:fmtNum(Math.round(o.walkM||0))})}
/* the sheet's body: Azu's word after a move, the rows, the passive line, the visitor's order chip, the time panel, Go and I'll explore them
   myself. host "main" (the sheet over Main AR) or "you" (You › My list, in place) */
function mineBodyHtml(host){var ids=mineIds();if(!ids.length)return compHtml("states",{form:"empty",icon:"heart",title:TXT("you_empty_t"),text:TXT("you_empty")});
  var fun=audienceNow()==="fun",said=ui.mine.said?'<div class="fd-azu mine-said">'+(gbAzu()?mascotStill():uiIcon("spark"))+'<p>'+esc(ui.mine.said)+'</p></div>':"",own="";
  if(P.myRoute.order==="mine"&&ids.length>1){var x=mineExtra(),w=rtWall();own='<div class="mine-own">'+compHtml("chip",{label:TXT("mine_letazu"),kind:"suggestion",icon:"spark",attrs:' data-mine="letazu"'})+
    '<small class="'+compCls("type",["caption"])+'">'+esc(w.verified&&x.extra>=0.5?fmt(TXT("mine_extra_m"),fmtNum(Math.round(x.extra))):TXT("mine_extra"))+'</small></div>'}
  var one=ids.length===1;
  return said+mineRowsHtml(host)+'<small class="mine-line '+compCls("type",["caption"])+'">'+esc(mineLineText())+'</small>'+own+(one?"":vtPanelHtml({id:"mine",bar:false,host:host}))+
    '<div class="mine-acts">'+compHtml("button",{label:one?TXT("tap_take"):TXT("mine_go"),kind:"main",width:"full",icon:"route",attrs:' data-mine="go"'})+
    (fun&&one?"":compHtml("button",{label:TXT("mine_self"),kind:"soft",size:"s",width:"full",attrs:' data-mine="self"'}))+'</div>'}
/* the sheet over Main AR: a solid panel above the dock, the wall and its line behind it */
function mineSheetHtml(){return compHtml("panel",{kind:"solid",bare:true,hook:"mine-sheet",attrs:' role="dialog" aria-label="'+TXH("you_saved_t")+'"',html:'<div class="rt-lh"><b class="'+compCls("type",["title"])+'">'+TXH(audienceNow()==="fun"?"you_saved_fun":"you_saved_t")+'</b>'+
  compHtml("iconButton",{icon:"close",kind:"plain",aria:TXT("close"),attrs:' data-mine="close"'})+'</div><div class="mine-body" data-minehost="main">'+mineBodyHtml("main")+'</div>'})}
function mineSheetOpen(){if(LAB.wall!=="lisbon")setWall("lisbon");findReset();tapClose();if(cameraOn()&&(ui.view!=="main"||ui.stop!=="closed"))goScreen("main",{stop:"closed"});renderPhone(false);
  mineSheetClose(true);ui.mine.sheet=true;ui.mine.said="";var d=document.createElement("div");d.innerHTML=mineSheetHtml();ph.appendChild(d.firstChild);emit("mine.sheet",true);worldKick()}
function mineSheetClose(quiet){var e=ph.querySelector(".mine-sheet");if(e)e.remove();var was=ui.mine.sheet;ui.mine.sheet=false;if(was&&!quiet)emit("mine.sheet",false);if(was)worldKick()}
/* the sheet drawn again in place (a move, a ♥, the time panel), or You's My list */
function minePaint(){var e=ph.querySelector(".mine-sheet .mine-body");if(e)e.innerHTML=mineBodyHtml("main");else if(ui.view==="you")renderPhone(true);worldKick()}
on("favourites.changed",function(){if(ui.mine.sheet||ui.view==="you")setTimeout(minePaint,0)});
on("screenChanged",function(){if(ui.mine.sheet&&ui.view!=="main")mineSheetClose()});
on("route.started",function(){mineSheetClose(true)});
/* the line on the wall and the strip show the plan while the sheet is open (no route playing) */
on("route.preview",function(){if(!ui.mine.sheet||ui.route||LAB.wall!=="lisbon")return;var ids=mineIds();if(!ids.length)return;var o=P.myRoute.order==="mine"?ids:minePlan().order;
  return{id:"mine",stops:mineStopsOf(ids),i:-1,state:{done:[],skipped:[],partial:{},order:o,phase:"plan",at:null,plans:0}}});
/* the list's pill by Main AR's search field: the heart in its disc (My list's sign everywhere), the count beside it (a tap opens the sheet) */
on("main.searchTools",function(h){var n=P.favourites.filter(mineWalkable).length;if(!n||LAB.wall!=="lisbon")return h;
  return h+'<span class="mine-pill">'+compHtml("iconButton",{icon:"heart",fill:true,size:"s",aria:fmt(TXT("mine_pill"),fmtNum(n)),attrs:' data-mine="open"'})+'<b class="mine-pill__n" aria-hidden="true">'+fmtNum(n)+'</b></span>'});
/* You › My list: the same body in place (its rows in the route's order, Go) */
on("you.mineHtml",function(){return'<div class="mine-body" data-minehost="you">'+mineBodyHtml("you")+'</div>'});

/* ----- the taps, the keys and the drag ----- */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-mine]");if(!t||!ph.contains(t)||t.disabled)return;e.stopPropagation();e.preventDefault();var k=t.dataset.mine,i=+t.dataset.minei;
  if(k==="open"){feedback("tap");mineSheetOpen();return}if(k==="close"){feedback("tap");mineSheetClose();return}
  if(k==="up"){mineMove(i,i-1);return}if(k==="down"){mineMove(i,i+1);return}if(k==="letazu"){mineLetAzu();return}
  if(k==="go"){feedback("done");mineGoList("azu");return}if(k==="self"){feedback("done");mineGoList("open");return}},true);

/* a row's place opens it (the wall turns to it), as You's rows do (in You, You's own handler opens it) */
ph.addEventListener("click",function(e){var r=e.target.closest&&e.target.closest("[data-mineplace]");if(!r||r.closest(".you")||e.target.closest("[data-mine],[data-fav],[data-minedrag]"))return;e.stopPropagation();feedback("tap");var id=r.dataset.mineplace;mineSheetClose();youOpenPlace(id)},true);
/* the handle's drag: the row follows the finger; on release it lands at the index under it (Unity: ListView reorderable, Animated) */
ph.addEventListener("pointerdown",function(e){var g=e.target.closest&&e.target.closest("[data-minedrag]");if(!g)return;e.preventDefault();e.stopPropagation();var list=g.closest(".mine-rows"),rows=[].slice.call(list.querySelectorAll("[data-minek]")),k=+g.dataset.minedrag,row=rows[k];if(!row)return;
  var tops=rows.map(function(r){var b=r.getBoundingClientRect();return b.top+b.height/2}),y0=e.clientY,q=ph.getBoundingClientRect().height/ph.offsetHeight||1,to=k;ui.mine.drag={k:k,to:k};row.classList.add("mine-row--drag");
  var mv=function(ev){var dy=ev.clientY-y0;if(motionOf("travel")==="play")row.style.transform="translateY("+(dy/q).toFixed(1)+"px)";var y=tops[k]+dy;to=0;tops.forEach(function(c,j){if(j!==k&&y>c)to=j<k?j+1:j});if(y>tops[k]&&to<k)to=k;ui.mine.drag.to=to},
    up=function(){document.removeEventListener("pointermove",mv);document.removeEventListener("pointerup",up);row.style.transform="";row.classList.remove("mine-row--drag");ui.mine.drag=null;if(to!==k)mineMove(k,to)};
  document.addEventListener("pointermove",mv);document.addEventListener("pointerup",up)},true);

/* ----- Take me there: the summary card's button ----- */
on("tap.take",function(id){if(!mineWalkable(id))return false;mineGo({one:id});return true});
/* Take me there as an action (the one registry: the summary card's row, App › 1.3): a route of one place */
actionDef("take",{name:"Take me there (a route of one place)",icon:"route",word:"tap_take",scopes:["place"],offers:function(p){return mineWalkable(p.id)},run:function(id,why,place){return firstAnswer("tap.take",place)}});

/* ----- Make it mine (§5.5): a route's stops copied into My list ----- */
function mineMakeIt(id){var r=rtRoute(id);if(!r||r.type==="story"||/^(mine|take)$/.test(id))return 0;var cp=routeCopyStops(r,rtStops(r)),n=0;
  cp.forEach(function(s){if(P.favourites.indexOf(s.place)<0){P.favourites.push(s.place);n++}if(s.role)P.myRoute.roles[s.place]=s.role});
  if(P.myRoute.order==="mine")P.myRoute.ids=P.myRoute.ids.concat(cp.map(function(s){return s.place}).filter(function(x){return P.myRoute.ids.indexOf(x)<0}));
  emit("favourites.changed",null,true);ui.mine.said=rtFill(TXT("mine_made"),null,{0:fmtNum(cp.length)});return cp.length}

/* ----- the voice registry: the start of Your route from each place, in the plan's and the visitor's order; the lead to the first place
   away and Take me there from either side; Take me there right here; the visitor's order taken, Let the guide order it; Make it mine for each
   route (its places) ----- */
on("voice.lines",function(V){if(LAB.wall!=="lisbon")return;var O="world/route-mine",ps=D.wall.pois.filter(function(p){return mineWalkable(p.id)});V.auds(function(a){var at=" ("+(AUDN[a]||a)+")";
  ps.forEach(function(p){var nm=rtName(p.id);V.add(O,"Your route · the start with "+nm+at,rtFill(TXT("mine_start"),[null,null,nm]));V.add(O,"Your route · in your order, the start with "+nm+at,rtFill(TXT("mine_start_mine"),[null,null,nm]));
    V.add(O,"Take me there · "+nm+" right here"+at,rtFill(TXT("mine_take_here"),[nm]));
    [-1,1].forEach(function(d){var w=" "+(d<0?"left":"right");V.add(O,"Take me there · "+nm+w+at,rtFill(TXT("mine_take"),[nm],{1:rtDirWord(d)}));V.add(O,"Your route · your first place "+nm+w+at,rtFill(TXT("mine_first_away"),[nm],{1:rtDirWord(d)}))})});
  V.add(O,"Your route · your order kept"+at,TXT("mine_moved"));V.add(O,"Your route · Let the guide order it"+at,TXT("mine_letazu_said"));
  D.wall.routes.forEach(function(r){if(r.type==="story")return;V.add(O,"Your route · Make it mine: "+L(r.name)+at,rtFill(TXT("mine_made"),null,{0:fmtNum(rtStops(r).length)}))})})});

/* ----- the Editor: Experiences › 6.1's read-only item "Your own route (the visitor's)" (an item with its own rows, no settings: the
   visitor's route has no author) ----- */
function mineEdRows(){var F=ROUTE_FLEX;return rowRo("Made from","My list: every ♥ in the app (On tap's, search's rows, Explore's places), the places with a story","The visitor's own list, P.favourites through favToggle. Unity: VisitorList in VisitorProfile (PROPOSED).")+
  rowRo("Its rules","planned by the same planner (ties in the wall's order, left to right; exact for "+F.exact+" stops or fewer); nothing the visitor chose is dropped; a move keeps the visitor's order (kept, like a story); Let the guide order it goes back to the plan and says the walking it saves; one place is Take me there (the way there, then its tour)","Fixed rules in code (study _4.6 S5-S7): no setting, the route has no author. Unity: VisitorRoute, RoutePlanner (PROPOSED).")+
  rowRo("Who leads","the guide by default; the visitor picks I'll explore them myself (You, open) beside Go","The visitor's choice at Go.")+
  rowRo("Make it mine","on a route's sheet in Explore (not a Story: its order is its point): its places added to My list, its roles kept until the visitor reorders","routeCopyStops, the one copy the author's Make it mine will use too (P10.11).")+
  row("Make it a route",'<button class="del" type="button" data-minemake="1"'+(mineIds().length?"":" disabled")+'>Make it a route</button> <span class="uses">'+esc(mineIds().length?mineIds().length+" places in the preview's My list, in the planner's order":"the preview's My list is empty: ♥ places on the phone first")+'</span>',
    "The author builds a route the way visitors do: ♥ places on the preview phone (search, Explore, On tap), press Go to try it, then this button makes My list a new written route here (its places in the planner's order from where the preview stands, each with its card; routeCopyStops, the same copy as Make it mine). One Undo step. Unity: WallRouteBuilder.CopyStops (PROPOSED).")+
  ownbar("exp:mine")+ownPanels("exp:mine")}
/* Make it a route (round P10.7e, study _4.6 §5.5): the preview's My list as a new written route of 6.1, in the planner's order (the Editor's
   click is one Undo step, editor/shell.js) */
function mineMakeRoute(){var ids=minePlan().order;if(!ids.length)return null;var cp=routeCopyStops({roles:{}},ids.map(function(id){return{place:id}})),n=D.wall.routes.length+1,roles={};
  cp.forEach(function(c){if(c.role)roles[c.place]=c.role});var r={id:"route_"+Date.now().toString(36),from:"stops",who:"azu",type:"list",roles:roles,lengths:["quick","classic","deep"],
    name:T("From my list "+n,"Da minha lista "+n),stops:cp.map(function(c){return{place:c.place,card:placeById(c.place).card}})};D.wall.routes.push(r);emit("routes.made",r.id);return r}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-minemake]");if(!b)return;e.preventDefault();e.stopPropagation();if(b.disabled)return;if(mineMakeRoute())renderAll(true)},true);
