/* The way along the wall (round P10.1, call 121; study _4.5 C1, C3, C5; _4.5.1 §8 item 4; Unity: a LineRenderer on the wall root with its
   material from the theme, the beads a world-space UI or sprites; the pointer's distance DirectionalIndicator-like on the wall's metric
   scale; the Lab's Real length switch has no Unity part: the real wall is 22.5 m).
   - The route line: drawn on the wall's plane (the wall canvas, world.drawUnder: it turns with the phone like the paint), along the
     foot of the places (under the lowest stop, never under the painting's foot), joining the stops in the PLAN's order (the stops played, then the plan): solid behind, dotted ahead, the next
     stretch lit; a leg going left runs on a second lane just under the first, so a "come left, then go right" reads as one path. The
     beads are numbered by the plan: filled when done, hollow when cut halfway (partial), ringed ahead. Its look follows the balloon's
     string: Premium a gold hairline (the wall's mark gold, both modes), Playful a cobalt dotted line. A new plan draws in over the long
     duration; Calm draws it at once, Reduce Motion has no drawing animation. It dims while a place is told, and while the route is
     held after a detour (2 min, then gone). A tap on a bead is a jump (held: Continue with that stop next).
   - The pointer's distance: the next stop's edge pointer says "→ 2 m" (Fun: big steps), hidden until the wall's scale is verified
     (Places › 3.1 › The wall's scale), so a wrong scale never shows a wrong distance.
   - The Lab's Real length switch (the preview bar, developer-only): the plane taken as the real 22.5 m wall and the view held to one
     section (about 2.8 m a frame), so a walk is a pan; it stands in for a measured wall (its distances show). */
D.wall.scaleOk=false;LAB.realLength=false;
/* round P10.3 (call 118 e, Q4): 6.0 › Routes › The line: Along the foot (the default), On the path zone (a route with a path zone uses
   it; until zones exist the line runs along the foot and the Editor says so), Off (no line nor beads: the strip and the pointer still
   lead) */
D.wall.routeRules={line:"foot"};
var RT_LINE=[["foot","Along the foot"],["path","On the path zone"],["off","Off"]];
function rtLineRule(){var v=D.wall.routeRules.line;return v==="path"||v==="off"?v:"foot"}
/* the line's place and size (cm on the wall): along the foot of the places, below_cm under the lowest stop and never lower than foot_cm over
   the painting's foot (on the real 1.1 m panel that is its foot; on the Lab's tall stand-in picture it stays above the dock), the second
   lane under it; a big step (m, Fun) */
var ROUTE_WAY={foot_cm:3,below_cm:6,lane_cm:1.6,step_m:0.75};
/* the wall's scale: its length (m) and whether it is verified (the author's, or the Lab's Real length standing in for a measured wall) */
function rtScaleOk(){return D.wall.scaleOk===true||D.wall.scaleOk==="true"}
function rtWall(){var pl=D.wall.plane,real=!!LAB.realLength;return{plane:pl,lengthM:real?ROUTE_FLEX.real_m:pl.w/pl.pxcm/100,verified:real||rtScaleOk(),real:real}}

/* ----- the route line ----- */
var WAY={sig:"",t0:0,beads:[]};
/* the route shown: playing, or held and still dimmed after its offer */
/* the route the line draws: the one playing, else a held one (dimmed), else (round P10.7d) a plan shown before Go (route.preview: My list's sheet) */
function rtWayState(){var R=ui.route;if(R&&R.state)return{R:R,dim:false};if(typeof rtHeldDim==="function"&&rtHeldDim())return{R:ui.routeHeld,dim:true};var pv=firstAnswer("route.preview");return pv?{R:pv,dim:false}:null}
/* the path: the stops played, then the plan; the index of the place the visitor is at (the stop playing, or the last one played) */
function rtWayPath(R){var st=R.state,seq=st.done.concat(st.order.filter(function(id){return st.done.indexOf(id)<0})),ci=st.phase==="stop"&&st.at?seq.indexOf(st.at):st.done.length-1;return{seq:seq,ci:ci}}
function rtWayDraw(e,now){var W=rtWayState();WAY.beads=[];if(!W||LAB.wall!=="lisbon"||rtLineRule()==="off")return;var R=W.R,st=R.state,x=e.ctx,u=1/e.sc,pl=e.pl,P=rtWayPath(R),seq=P.seq,ci=P.ci;if(seq.length<1)return;
  var low=Math.max.apply(null,R.stops.map(function(q){return placeById(q.place).pos.y})),y0=Math.min(pl.h-ROUTE_WAY.foot_cm*pl.pxcm,low+ROUTE_WAY.below_cm*pl.pxcm),lane=ROUTE_WAY.lane_cm*pl.pxcm,X={};R.stops.forEach(function(s){X[s.place]=placeById(s.place).pos.x});
  var play=profileNow().style==="balloons",col=themeVar(play?"--ts-accent":"--ts-wall-mark"),halo=themeVar("--ts-chrome-glass-hero")||themeVar("--ts-scrim"),lw=(parseFloat(themeVar("--ts-balloon-string"))||2)*u;
  var telling=G.on&&ui.wt&&!ui.wt.link,alpha=W.dim?0.45:telling?0.75:1;
  // a new plan draws in (the legs ahead); Calm and Reduce Motion: at once
  var sig=seq.join(",")+"|"+st.plans;if(sig!==WAY.sig){WAY.sig=sig;WAY.t0=now}var dur=2*(themeMs("--ts-duration-long")||1100)/1000,at=motionCalm()||motionOf("entrance")!=="play"?1:Math.min(1,(now-WAY.t0)/dur);WAY.at=at;if(at<1)WORLD.busy=true;
  var legs=[];for(var j=0;j<seq.length-1;j++){var a=X[seq[j]],b=X[seq[j+1]];legs.push({a:a,b:b,y:b<a?y0+lane:y0,kind:j<ci?"behind":j===ci?"lit":"ahead"})}
  var aheadLen=legs.filter(function(l){return l.kind!=="behind"}).reduce(function(s,l){return s+Math.abs(l.b-l.a)},0),budget=aheadLen*at;
  x.save();x.globalAlpha=alpha;x.lineCap="round";
  var stroke=function(pts,kind){var w=kind==="lit"?lw*1.4:play?lw:lw*0.75,dash=kind==="ahead"?(play?[0,lw*3.2]:[lw*3,lw*2.5]):kind==="lit"&&play?[0,lw*2.6]:[];
    x.beginPath();x.moveTo(pts[0][0],pts[0][1]);for(var i=1;i<pts.length;i++)x.lineTo(pts[i][0],pts[i][1]);
    x.setLineDash(dash);x.strokeStyle=halo;x.globalAlpha=alpha*0.35;x.lineWidth=w+1.5*u;x.stroke();x.globalAlpha=alpha;
    x.lineWidth=kind==="ahead"&&play?w*1.2:w;x.strokeStyle=col;if(kind==="lit"){x.shadowColor=col;x.shadowBlur=6}x.stroke();x.shadowBlur=0};
  legs.forEach(function(l,i){var prev=legs[i-1],pts=[];if(prev&&prev.y!==l.y)pts.push([l.a,prev.y]);pts.push([l.a,l.y]);var len=Math.abs(l.b-l.a),end=l.b;
    if(l.kind!=="behind"){if(budget<=0)return;if(len>budget)end=l.a+(l.b-l.a)*budget/len;budget-=len}pts.push([end,l.y]);stroke(pts,l.kind)});
  // the beads, numbered by the plan: filled done, hollow partial, ringed ahead; the next one lit
  var r=(parseFloat(themeVar("--ts-balloon-bead"))||48)/4*u,fs=r*1.15,nxt=routeNext(st),free=routeKind(rtRoute(R.id))==="free";x.setLineDash([]);x.textAlign="center";x.textBaseline="middle";x.font="700 "+(fs*(parseFloat(themeVar("--ts-text-step"))||1))+"px "+themeVar("--ts-font-body");
  seq.forEach(function(id,i){var bx=X[id],by=y0,done=st.done.indexOf(id)>=0,part=!!st.partial[id],lit=id===nxt;
    x.beginPath();x.arc(bx,by,r+u,0,7);x.fillStyle=halo;x.globalAlpha=alpha*0.7;x.fill();x.globalAlpha=alpha;
    x.beginPath();x.arc(bx,by,r,0,7);if(done){x.fillStyle=col;x.fill()}else{x.fillStyle=halo;x.fill();x.lineWidth=(lit?2.2:part?1.8:1.2)*u;x.strokeStyle=col;if(part)x.setLineDash([lw*1.5,lw*1.2]);x.stroke();x.setLineDash([])}
    x.fillStyle=done?(play?themeVar("--ts-on-accent"):c32(WALL_ART.black,0.9)):part?col:c32(WALL_ART.white,0.95);
    // round P10.4 (call 129 c): You, open's places not seen yet show the place's small icon (its category's symbol), the seen ones the tick
    if(free&&!done){var is=r*1.25/24;x.save();x.translate(bx-12*is,by-12*is);x.scale(is,is);x.lineWidth=1.8;x.lineCap="round";x.lineJoin="round";x.strokeStyle=c32(WALL_ART.white,0.95);x.stroke(uiIconPath(wallCat(placeById(id)).symbol));x.restore()}
    else x.fillText(free?"\u2713":fmtNum(i+1),bx,by+u*0.5);WAY.beads.push({id:id,x:bx,y:by})});
  x.restore()}
on("world.drawUnder",rtWayDraw);
/* the bead under a tap (screen px), within half the touch target */
function rtBeadAt(sx,sy){var tt=(parseFloat(themeVar("--ts-touch-target"))||48)/2,best=null,bd=1e9;WAY.beads.forEach(function(b){var P=worldToScreen(b.x,b.y),d=Math.hypot(P.x-sx,P.y-sy);if(d<=tt&&d<bd){bd=d;best=b}});return best}
on("world.tap",function(p,sx,sy){var W=rtWayState();if(!W)return;var b=rtBeadAt(sx,sy);if(!b)return;var R=W.R;feedback("tap");
  if(W.dim){rtContinue(R.id,b.id===routeNext(R.state)?null:b.id);return true}var k=rtIdx(R,b.id);if(k>=0&&!(k===R.i&&R.phase==="stop"))rtJump(k);return true});
/* the line follows each change of the route */
["route.started","route.stop","route.link","route.held","route.ended","route.continued"].forEach(function(n){on(n,function(){if(typeof worldKick==="function")worldKick()})});

/* ----- the pointer: while the route is held and dimmed (or You lead), the next stop is the pointers' one target (world/pointing.js
   pointers.target: first, with its distance; it outranks a place picked in the search); a tap continues ----- */
on("pointers.target",function(){var L0=ui.route&&ui.route.phase==="lead";if(!rtHeldDim()&&!L0)return;var nx=routeNext((L0?ui.route:ui.routeHeld).state);return nx?{id:nx,rt:true}:undefined});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-mainptr]");if(!b||!rtHeldDim())return;if(b.dataset.mainptr===routeNext(ui.routeHeld.state))rtContinue(ui.routeHeld.id)},true);

/* ----- Lab only: Real length (the preview bar, developer-only): 22.5 m, one section a frame, the foot in view ----- */
function rtSectionZoom(){var wl=curWall(),W=ph.offsetWidth,H=ph.offsetHeight,k0=Math.max(W/wl.w,H/wl.h);return Math.max(1,Math.min(3.2,W*ROUTE_FLEX.real_m/(wl.w*k0*ROUTE_FLEX.section_m)))}
on("cam.zoomLock",function(){return LAB.realLength&&LAB.wall==="lisbon"?rtSectionZoom():undefined});
/* a real centimetre on the plane taken as the 22.5 m wall (a model standing there keeps its real size against it: round P10.2) */
on("wall.cm",function(){return LAB.realLength&&LAB.wall==="lisbon"?D.wall.plane.w/(ROUTE_FLEX.real_m*100):undefined});
function rtRealLength(on){LAB.realLength=!!on;RT_MEMO={};if(on){if(LAB.wall!=="lisbon")setWall("lisbon");ui.camZoom=rtSectionZoom();ui.camY=1}else ui.camZoom=Math.max(1,Math.min(3.2,ui.camZoom));camPaint();renderAll(true)}
/* call 153 c: the long wall is long by itself (world/long-wall.js, its scale verified), so Real length shows on the short wall only */
on("ptool.html",function(h){return LAB.wallLen==="long"?h:h+'<button type="button" data-pt="reallen" aria-pressed="'+!!LAB.realLength+'" title="'+TXH("pbar_tip_reallen")+'">'+TXH("pbar_reallen")+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="reallen"]');if(!b)return;e.stopPropagation();e.preventDefault();rtRealLength(!LAB.realLength)},true);

/* ----- the Editor: Places › 3.1 › The wall's scale ----- */
edPart("wall:scale",function(){var w=rtWall(),pl=D.wall.plane;return fo("wall:scale",'The wall\'s scale <span class="sub">· its length in metres, for the routes\' walks and distances</span>',null,function(){
  return row("The scale",pseg("D.wall.scaleOk",["false","true"],["Not verified","Verified"]),"Verified once the wall's length has been measured on site (the reference photo's "+pl.w+" units at "+pl.pxcm+" a centimetre). Until then the routes time a walk by the visit length's token and the pointer shows no distance, so a wrong scale never says a wrong distance (call 121). Unity: WallConfigData's metric scale, from the tracking map.")+
    rowRo("Its length",(w.real?"22.5 m (the Lab's Real length: the real wall's measured length, a stand-in for a verified scale)":(pl.w/pl.pxcm/100).toFixed(2)+" m (from the reference photo)")+" · "+(w.verified?"distances shown, walks measured at "+ROUTE_FLEX.pace+" m/s":"no distances shown, walks by the token"),"The route planner's metres (world/route-plan.js routeMetres) read this length. The Lab's Real length switch on the preview bar takes the plane as the real 22.5 m wall (developer-only).")},2)});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.scaleOk|"));
on("expShared.rows",function(h){return h+row("The line",pseg("D.wall.routeRules.line",RT_LINE.map(function(x){return x[0]}),RT_LINE.map(function(x){return x[1]})),"How a route shows its way on the wall (C1, call 118 e). Along the foot (the default): a thin line under the places, joining the stops in the plan's order, solid behind, dotted ahead, the next stretch lit, numbered beads (You, open: a tick on each place seen). On the path zone: a route that follows a street or a river draws it along its path zone (Places › 3.2 Zones, a line zone) instead. Off: no line nor beads; the strip and the edge pointer still lead. Its look follows the balloon's string (Marker Config › 2.3). Unity: a LineRenderer on the wall root along the foot, or a Splines extrude along the path zone, its material from the theme (PROPOSED: RouteLineView).")+
  (rtLineRule()==="path"?rowRo("Its path zone","No path zone on this wall yet (zones come with Places › 3.2): the line runs along the foot","No silent fallback: the route draws along the foot until a line zone is declared for it."):"")});
rowDemos({"D.wall.routeRules.line":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".wtour|.rt-lead|.gdock"}});
rowDemos({"D.wall.scaleOk":{wall:true,wait:0,act:function(){rtStart("wall_tour",{why:"the Editor's demo"})},ring:".wt-dock|.wtour|.gdock"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("route.late",{cls:"remark",priority:10,pace:"own",name:"Past your time (once a place)",node:"6.1",unity:"RoutePlanner"});
