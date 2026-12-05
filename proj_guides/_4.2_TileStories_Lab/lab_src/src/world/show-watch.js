/* The show for everyone: two ways to watch it (round P10.9, call 174 a-c; study _4.5 E2; the rules: world/moment-plan.js showShots,
   filmPath, spotGuide). The visitor picks once, at the offer; the pick is kept for the visit (sgMem().showWay).
   - The offer: the first time this visit the chips are the two ways, "On your phone, like a film" and "On the wall", and Not now; once
     a way is picked, Show me and Not now. Without the camera the film is the only way (no ask). The author may fix one way (6.3 › the
     show › How to watch). A start from the ✦ menu with no way yet asks the same (its line, the chips; outside a tour on the phone).
   - The film: the rest view (the wall's reference picture, the pose of the phone ignored) opens on the show's span (letterboxed when it is
     the whole wall), then
     glides to each shot as its parts start and ends on the palace; Reduce Motion cuts; the phone can be lowered. The camera's pose comes
     back at the end. Unity: RestView's quad, a Cinemachine camera per shot on the WallMoment Timeline (a CinemachineTrack, its blends
     the glides), the letterbox a UI Toolkit band.
   - On the wall (AR): first the good spot: Azu asks the visitor to step back and to the side; a meter says how much of the show's span
     is in view and which way to step; at the spot (or Start here) the show starts. During it the aim target, a pilot's sight, sits on
     the shot playing; off the screen an arrow at the edge points to it; Azu points and says where to look. A shot missed is logged,
     never replayed. Unity: AR Foundation's camera; the good spot from the tracked pose against the wall's plane (the share of the span
     inside the frustum); the aim a UI Toolkit reticle at Camera.WorldToScreenPoint of the shot's anchor, its arrow the pointers' edge
     arrow (Unity PROPOSED: ShowWatchRunner, GoodSpotRule, ShowShotRule).
   - The tour's end (call 177 c): the author marks a spot to watch the show from (Places › 3.1 › The leash: along the wall, and further
     back than the safe standing spot); while a route's finale is a show the tour ends by it (route.showSpot: world/route-plan.js's soft
     rule), and On the wall's good-spot guide starts from it (the Lab: the camera stands there). Unity: WallConfigData.showSpot (PROPOSED). */
["ws_not_now","ws_offer_remind_m","sw_way_film","sw_way_wall","sw_ask","sw_spot_back","sw_spot_left","sw_spot_right","sw_spot_ok","sw_spot_here","sw_spot_meter",
  "sw_aim_river","sw_aim_bells","sw_aim_square","sw_aim_light"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
var WCH={el:{},raf:0};
/* the way fixed by the author, or the visitor's of this visit; "" when it is still to ask */
function wchWayOf(m){var w=m&&m.watch;if(w==="film"||w==="wall")return w;if(!cameraOn())return"film";var v=sgMem().showWay;return v==="film"||v==="wall"?v:""}
function wchMoment(s){return s&&s.sc&&s.sc.kind==="show"?momentById(s.sc.moment):null}
/* each use's box on the wall (the shots' boxes) */
function wchBoxes(){var o={};lifeUses().forEach(function(x){var b=lifeBox(x)||(x.p?{x0:x.p.pos.x-12,y0:x.p.pos.y-12,x1:x.p.pos.x+12,y1:x.p.pos.y+12}:null);if(b)o[x.u.id]={x0:b.x0,y0:b.y0,x1:b.x1,y1:b.y1,points:!!x.u.points}});return o}

/* ----- the offer's chips (world/wall-scene.js asks ws.chips): a moment's Not now; a show's two ways when none is kept yet ----- */
on("ws.chips",function(s){if(!s.sc.kind)return;var m=wchMoment(s),way=m?wchWayOf(m):"show",ch=function(k,w,ic){return compHtml("chip",{label:TXT(w),icon:ic,attrs:' data-ws="'+k+'"'})};
  return(way?ch("show","ws_show_me"):ch("film","sw_way_film","frame")+ch("wall","sw_way_wall","scan"))+ch("tell","ws_not_now")});
/* a way's chip: kept for the visit, then the show plays */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-ws="film"],[data-ws="wall"],[data-wch]');if(!t||!G.scene)return;e.stopPropagation();e.preventDefault();feedback("tap");
  var k=t.dataset.ws||t.dataset.wch;if(k==="film"||k==="wall"){sgMem().showWay=k;G.scene.way=k;try{actx=actx||new (window.AudioContext||window.webkitAudioContext)();if(actx.state==="suspended")actx.resume()}catch(x){}wsChoose("show","the visitor's tap: "+k);return}
  if(k==="here")wchSpotDone("Start here")},true);

/* ----- the run ----- */
on("scene.play",function(s){var m=wchMoment(s);if(!m)return;s.way=s.way||(s.started&&s.why!=="the ✦ menu"?"":wchWayOf(m))||"";
  s.shots=showShots(s.plan,wchBoxes());s.span=showSpan(s.shots);s.aim={i:-1,seen:{},missed:[],said:[]};
  if(s.way==="film"){s.pose={x:ui.camX,y:ui.camY,z:ui.camZoom,yaw:ui.camYaw,pitch:ui.camPitch,roll:ui.camRoll};var mo=motionNow();s.film=filmPath(s.shots,{w:D.wall.plane.w,h:D.wall.plane.h},{reduce:!!mo.reduce,calm:!!mo.calm});ph.classList.add("wch-film");wchFilmPut(filmAt(s.film,0))}
  if(s.way==="wall"&&s.span){s.hold="spot";s.spot={say:"",at:0,ok:0,said:[],from:""};if(s.then||s.why==="the Editor's demo")wchFromSpot(s);wchSpotTick(s)}
  wchLoop()});
on("scene.end",function(s){if(!s.way)return;ph.classList.remove("wch-film","wch-spotting");var q=s.pose;if(q){ui.camX=q.x;ui.camY=q.y;ui.camZoom=q.z;camTurn(q.yaw,q.pitch,q.roll)}
  if(G.sceneLast)G.sceneLast.watch={way:s.way,shots:(s.shots||[]).map(function(x){return{t0:x.t0,uses:x.uses}}),aim:s.aim?{seen:Object.keys(s.aim.seen).map(Number),missed:s.aim.missed,said:s.aim.said}:null,spot:s.spot?{done:s.spot.done||"",said:s.spot.said,from:s.spot.from||""}:null,film:s.filmSeen||null};
  wchClear()});
/* the camera at a film frame {cx, cy, span}: the frame's middle there, the span across the phone's width (a span as wide as the wall letterboxed) */
function wchFilmPut(f){var wl=curWall(),pl=D.wall.plane,W=ph.offsetWidth,H=ph.offsetHeight,k0=Math.max(W/wl.w,H/wl.h),dw=W*pl.w/Math.max(1,f.span),z=dw/(wl.w*k0),dh=wl.h*k0*z,cl=function(v){return Math.max(0,Math.min(1,v))};
  ui.camYaw=ui.camPitch=ui.camRoll=0;ui.camZoom=z;ui.camX=dw<=W+0.5?0.5:cl((W/2-f.cx/pl.w*dw)/(W-dw));ui.camY=dh<=H+0.5?0.5:cl((H/2-f.cy/pl.h*dh)/(H-dh));camPaint();camLayer()}
/* one loop while a show plays with a way: the film's frame, the good spot's guide, the aim target */
function wchLoop(){if(WCH.raf)return;(function f(){WCH.raf=0;var s=G.scene;if(!s||!s.way||s.phase==="offer"){wchClear();return}
  if(s.way==="film"&&s.film){var fr=filmAt(s.film,Math.min(s.t,s.plan.len_s));wchFilmPut(fr);s.filmSeen=s.filmSeen||[];if(fr.u>=1&&s.filmSeen.indexOf(fr.shot)<0)s.filmSeen.push(fr.shot)}
  if(s.way==="wall"){if(s.hold==="spot")wchSpotTick(s);else if(s.phase==="play")wchAimTick(s);else wchDraw("aim",null)}
  WCH.raf=requestAnimationFrame(f)})()}
function wchClear(){Object.keys(WCH.el).forEach(function(k){if(WCH.el[k])WCH.el[k].remove();WCH.el[k]=null});ph.classList.remove("wch-spotting")}
/* an element of the way's own on the phone (made once, removed at the end) */
function wchEl(k,cls){var e=WCH.el[k];if(e&&e.isConnected)return e;e=WCH.el[k]=document.createElement("div");e.className=cls;ph.appendChild(e);return e}
function wchDraw(k,html){if(html==null){if(WCH.el[k]){WCH.el[k].remove();WCH.el[k]=null}return null}var e=wchEl(k,"wch-"+k);if(e._h!==html){e.innerHTML=html;e._h=html}return e}

/* ----- the good spot (on the wall): the visitor steps back and to the side; the show waits ----- */
on("cam.zoomRange",function(){var s=G.scene;if(s&&s.hold==="spot")return[WCH_ZOOM_MIN,3.2]});
/* what the camera sees across the wall now (wall units) */
function wchView(){var W=ph.offsetWidth,H=ph.offsetHeight,a=worldFromScreen(0,H/2),b=worldFromScreen(W,H/2);return{x0:Math.min(a.x,b.x),x1:Math.max(a.x,b.x)}}
/* the share of the span the furthest spot sees (the Lab: the widest zoom of cam.zoomRange; Unity: the wall's furthest safe standing spot) */
function wchBest(span){var wl=curWall(),pl=D.wall.plane,W=ph.offsetWidth,H=ph.offsetHeight,k0=Math.max(W/wl.w,H/wl.h),vw=W/(wl.w*k0*WCH_ZOOM_MIN)*pl.w;return Math.min(1,vw/Math.max(1,span.x1-span.x0))}
var WCH_ZOOM_MIN=0.3;
function wchSpotTick(s){var g=spotGuide(wchView(),s.span,wchBest(s.span)),sp=s.spot,now=performance.now();s.spot.g=g;ph.classList.add("wch-spotting");
  // Azu says the advice when it changes (never more than every 3 s), and the spot's line once it holds for a moment
  var key=g.say==="side"?"sw_spot_"+g.side:"sw_spot_"+g.say;if(g.say==="ok"){if(!sp.ok)sp.ok=now}else sp.ok=0;
  if(key!==sp.say&&now-sp.at>3000&&!s.saying&&(g.say!=="ok"||now-sp.ok>600)){sp.say=key;sp.at=now;sp.said.push(key);wsSay(s,[TXT(key)],g.say==="ok"?function(){wchSpotDone("the good spot")}:null);if(g.say!=="ok")gesturePlay("point",{why:"the good spot: "+g.say})}
  var pc=Math.round(g.fit*100),arrow=g.side?'<span class="wch-step">'+uiIcon(g.side==="left"?"back":"next")+'</span>':"";
  wchDraw("spot",'<div class="wch-meter" role="status"><b>'+esc(fmt(TXT("sw_spot_meter"),pc+" %"))+'</b><i style="--wch-k:'+Math.min(1,g.fit).toFixed(2)+'"></i></div>'+arrow+
    compHtml("chip",{label:TXT("sw_spot_here"),attrs:' data-wch="here"'}));
  // under the scene's top bar (its Skip), clear of the search field
  var el=WCH.el.spot;if(el)el.style.top=(worldBand().y0+56)+"px"}
function wchSpotDone(why){var s=G.scene;if(!s||s.hold!=="spot")return;s.hold="";s.spot.done=why;ph.classList.remove("wch-spotting");wchDraw("spot",null);wsLog(s,"good spot",why);s.last=performance.now()}

/* ----- the aim target (on the wall): a pilot's sight on the shot playing, an arrow at the edge when it is off the screen ----- */
function wchAimTick(s){var k=shotAt(s.shots,s.t),A=s.aim;if(k<0){wchDraw("aim",null);wchDraw("arrow",null);return}var sh=s.shots[k],b=sh.box,P=worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2),W=ph.offsetWidth,H=ph.offsetHeight;
  if(k!==A.i){if(A.i>=0&&!A.seen[A.i])A.missed.push(A.i);A.i=k;gesturePlay("point",{why:"the aim target: shot "+(k+1)});var w=wchAimWord(s,sh);if(w&&!s.saying){A.said.push(w);wsSay(s,[TXT(w)])}}
  var on=!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H;if(on&&Math.abs(P.x-W/2)<W*0.3&&Math.abs(P.y-H/2)<H*0.35)A.seen[k]=true;aimTargetAt(P,!!A.seen[k])}
/* the aim target, a pilot's sight at the screen point P (on the wall: the show's shot, a story's beat), "seen" once the visitor has it in
   the middle; off the screen an arrow at the edge points to it. Returns whether P is on the screen. aimTargetClear takes both away */
function aimTargetAt(P,seen){var W=ph.offsetWidth,H=ph.offsetHeight,on=!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H,e=wchDraw("aim",'<i></i><i></i><i></i><i></i><b></b>');
  e.style.left=P.x+"px";e.style.top=P.y+"px";e.classList.toggle("is-off",!on);e.classList.toggle("is-on",!!seen);
  if(on){wchDraw("arrow",null);return true}var cx=W/2,cy=H/2,dx=P.x-cx,dy=P.y-cy,m=Math.max(Math.abs(dx)/(W/2-28),Math.abs(dy)/(H/2-28))||1,ar=wchDraw("arrow",uiIcon("next"));
  ar.style.left=(cx+dx/m)+"px";ar.style.top=(cy+dy/m)+"px";ar.style.rotate=Math.atan2(dy,dx)+"rad";return false}
function aimTargetClear(){wchDraw("aim",null);wchDraw("arrow",null)}
/* the shot's words: the still its uses belong to (the river, the bells, the square, the palace in light) */
function wchAimWord(s,sh){var m=wchMoment(s),st=m&&(m.stills||[]).filter(function(x){return(x.uses||[]).some(function(u){return sh.uses.indexOf(u)>=0})})[0];return st&&D.words.tx["sw_aim_"+st.key]?"sw_aim_"+st.key:""}

/* ----- where a show starts: the ✦ menu asks the way when none is kept (world/wall-show.js wmStart's o.ask) ----- */
function wchAsk(m){return m&&m.kind==="show"&&!wchWayOf(m)}
/* outside a tour the offer has no balloon: its line and chips on the phone itself */
on("scene.event",function(ev){var s=G.scene;if(ev!=="offer"||!wchMoment(s))return;setTimeout(function f(){var s2=G.scene;if(s2!==s||s.phase!=="offer"){wchDraw("ask",null);return}
  if(!ph.querySelector(".wtour"))wchDraw("ask",firstAnswer("ws.chips",s));requestAnimationFrame(function(){setTimeout(f,120)})},300)});
/* the tour's end: the show's spot (metres along the wall) while the finale will be a show (the planner's soft rule) */
on("route.showSpot",function(R){var sp=D.wall.showSpot;if(!wmFinale()||!sp||sp.x==null)return;return routeMetres({x:+sp.x},rtWall())});
/* the good spot's start: the visitor came to the show's spot (the tour ended by it): the Lab's camera stands there, its view the width
   seen from that far back (the standing spot's distance over the spot's: the zoom) */
function wchFromSpot(s){var sp=D.wall.showSpot;if(!sp||sp.x==null)return false;var wl=curWall(),pl=D.wall.plane,W=ph.offsetWidth,H=ph.offsetHeight,k0=Math.max(W/wl.w,H/wl.h),
    z=Math.max(WCH_ZOOM_MIN,Math.min(1,(+D.wall.standM||2.6)/Math.max(0.5,+sp.backM||5)));wchFilmPut({cx:+sp.x,cy:pl.h/2,span:W*pl.w/(z*wl.w*k0)});s.spot.from="the show's spot";return true}

/* Places › 3.1 › The leash › A spot to watch the show: its demo plays the show On the wall from the spot (the good spot's guide from there) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.showSpot\\.|"));
rowDemos(function(key){if(/^D\.wall\.showSpot\./.test(key))return{wall:true,wait:0,act:function(){var m=wmFinale();if(G.on)stopTour();if(G.scene)sceneEnd("aborted");if(LAB.wall!=="lisbon")setWall("lisbon");
  goScreen("main",{stop:"closed"});renderPhone(false);sgMem().showWay="wall";if(m)wmStart(m,{why:"the Editor's demo"})},ring:".wch-spot|.mainc"}});
/* ----- the voice registry: the choice, the good spot's advice, the aim target's words, each audience ----- */
on("voice.lines",function(V){var O="world/show-watch";V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";
  [["sw_ask","the choice"],["ws_offer_remind_m","the offer's Remind"],["sw_spot_back","the good spot, step back"],["sw_spot_left","the good spot, to the left"],["sw_spot_right","the good spot, to the right"],["sw_spot_ok","the good spot, there"],
    ["sw_aim_river","the aim, the river"],["sw_aim_bells","the aim, the bells"],["sw_aim_square","the aim, the square"],["sw_aim_light","the aim, the palace"]].forEach(function(x){V.add(O,"The show · "+x[1]+who,V.tx(x[0]))})})});
