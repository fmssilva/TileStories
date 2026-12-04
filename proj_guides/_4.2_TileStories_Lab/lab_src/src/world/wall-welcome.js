/* The wall's welcome: the wall wakes (round P10.4, call 129 d; study _4.5 E1, §5.1, Q1 a; _4.5.1 §4.2 "Late joiner", §4.3 step 3, §6's
   P10.4 row; Unity, all PROPOSED: WallWelcome, the doors' controller over the Main screen (a UI Toolkit toast by the mascot); the wake a
   WallMoment Timeline (PlayableDirector) with Signal tracks into the EffectDirector: the sweep a light band on the wall's material (a shader
   graph's moving mask), each glint a ring sprite at its marker, Azu's hop the mascot's ledge spline and his Wave clip).
   - When: after the app's launch (Start the app, a first or a later launch: guidance/service.js gdLaunch says visit.launch), the first
     time the wall is framed in that visit: the main screen, the camera on the wall and the wall in view, no first page, card, tour, panel
     or route. A Lab page opened mid-visit has had its welcome, as it has had its first pages.
   - The wake (about 4 s; any tap skips it): a light sweeps the wall left to right, each place's marker glints as the light passes it, and
     Azu steps out by the nearest place and waves. Calm: one soft sweep, no glints; Reduce Motion: the wall brightens and fades back; Fun:
     a brighter glint and Azu pops out; Expert: a quieter glint.
   - Then Azu's welcome line and the doors, in the Stop toast's Message by Azu (as every offer of the routes): Take the tour · its honest
     minutes (the recommended door, first), or, with a route kept (held, or saved from an earlier visit), Continue the tour (stop n of m)
     with Start again beside it; then Play (a gentle "soon" while no game plays: games come with Experiences › 6.2), Watch the wall (the
     chrome steps back and the living wall plays until a tap; E2's show joins it in P10.8), Just look around (the wall is the visitor's:
     the ambient offer, Experiences › 6.0, is the gentle way into a place). The order is the pure rule welcomeDoors (world/route-plan.js).
   - The visit's clock starts at the welcome (visitClock); it only informs: the finish times count from now (world/time-panel.js).
   - The welcome says the visit's first words: the Opening message counts as said, and the guidance stays quiet while it shows.
   State: D.app.welcome (App › 1.3 › Main AR screen › The wall's welcome), ui.wl (due, phase wake | doors | watch, t0, the doors shown). */
D.app.welcome={on:true,wake:"wake",play:true,watch:true};
ui.wl={due:false,phase:null,t0:0,doors:[],soon:false};
["wl_hello","wl_back","wl_play_soon","wl_watch","wl_look"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
COMP["ap:welcome"]=["Screens","The wall's welcome"];
/* the wake's length (s) and the share of it the sweep takes; Reduce Motion's fade is shorter */
var WL_WAKE={s:4,sweep:0.6,rm_s:1.6};

/* ----- what the welcome offers now ----- */
function wlRoute(){return D.wall.routes[0]||null}
function wlOn(){return!!ui.wl.phase}
/* the doors now, for the visitor (and for 6.1's passive line, the scope bar's visitor): a route kept first, else Take the tour */
function wlDoors(){var r=wlRoute(),of=r?rtHeldOffer(r.id):null,A=D.app.welcome;
  return welcomeDoors({saved:of?{n:of.n,m:of.m}:null,play:A.play!==false&&A.play!=="false",watch:A.watch!==false&&A.watch!=="false",playReady:huntPlayable()||questPlayable(),min:r?rtHonestMin(r):0})}
function wlLine(doors){var c=doors[0];return c.k==="continue"?rtFill(TXT("wl_back"),null,{0:fmtNum(c.n),1:fmtNum(c.m)}):rtFill(TXT("wl_hello"),null,{0:fmtNum(Math.max(1,c.min||1))})}
function wlDoorLabel(d){var r=wlRoute();if(d.k==="continue"){var of=r&&rtHeldOffer(r.id);return of?of.label:TXT("sv_continue")}if(d.k==="again")return TXT("sv_again");
  if(d.k==="tour")return TXT("wl_d_tour")+" · "+fmt(TXT("guide_duration"),fmtNum(Math.max(1,d.min||1)));return TXT("wl_d_"+d.k)}
/* the wall is framed: the main screen, the camera on the Lisbon wall and in view, nothing open, nothing playing */
function wlReady(){return LAB.wall==="lisbon"&&ui.view==="main"&&ui.stop==="closed"&&!(G.gd&&G.gd.pages)&&cameraOn()&&!camAway()&&!G.on&&!ui.route&&rtFree()&&!ph.querySelector(".rt-offer")&&
  /* round L3g: the AR session's start plays first (Finding the wall, then Wall found) */
  !(typeof arNow==="function"&&/^(finding|found|reloc)$/.test(arNow()))}
/* round L3g: the first pages' answer to Azu's welcome (Guide me, On my own), taken once, by this visit's welcome */
function wlEntry(){var pg=P.gdVisitor&&P.gdVisitor.pages;if(!pg||!pg.entry||pg.entryUsed||pg.visit!==P.gdVisitor.visits)return"";pg.entryUsed=true;return pg.entry}

/* ----- the launch: a new visit's welcome is due; a route playing is held as Stopped (the app closed mid-route, its place kept) ----- */
on("visit.launch",function(){wlClose("the app started again");var R=ui.route;if(R){R.holdKind="stopped";R.holdWhy="the app started again";if(!G.on)rtSuspend("stopped","the app started again")}
  ui.wl.due=D.app.welcome.on!==false&&D.app.welcome.on!=="false"});
/* the first framing of the wall after the launch */
setInterval(function(){if(ui.wl.due&&!ui.wl.phase&&wlReady())wlBegin()},250);

/* ----- the wake ----- */
function wlBegin(){var W=ui.wl,A=D.app.welcome;W.due=false;W.soon=false;W.lit={};stopSpeech();rtOfferHide();ambHide();
  // the visit's clock starts here (a new visit)
  ui.rtVisitT0=visitClock(ui.rtVisitT0,"welcome",rtNow());
  // the visit's first words are the welcome's: the Opening message counts as said (guidance/service.js gdMemStart, as Show me how it works does)
  var op=typeof gdItems==="function"?gdItems().filter(function(x){return x.id==="opening"})[0]:null;if(G.gd&&G.gd.cur)gdStop("the wall's welcome");if(op)gdMemStart(P.gdVisitor,op,gdNow(),"the wall's welcome",null);
  W.t0=performance.now();W.phase=A.wake==="none"?"doors":"wake";if(typeof gdLog==="function")gdLog("event","the wall's welcome: "+(W.phase==="wake"?"the wall wakes":"the doors")+" (the visit's clock starts)");
  emit("welcome.begin",W.phase);wlAzu();if(W.phase==="doors"){wlDoorsShow();return}worldKick();clearTimeout(W.t);W.t=setTimeout(wlDoorsShow,wlWakeS()*1000)}
function wlWakeS(){return motionOf("transition")!=="play"?WL_WAKE.rm_s:WL_WAKE.s}
/* Azu greets from his home by the ✦ (the doors' toast is his words, as every offer of the routes): a wave; Fun, a pop of joy. Reduce
   Motion: the director plays its still form */
function wlAzu(){if(typeof gesturePlay==="function")gesturePlay(audienceNow()==="fun"?"celebrate":"wave",{arrive:true})}
/* the wake's drawing on the wall (wall units): the light under the places, the glints over them; t 0..1 over the wake */
function wlWakeT(){var W=ui.wl;if(W.phase!=="wake")return-1;return Math.min(1,(performance.now()-W.t0)/1000/wlWakeS())}
function wlSpan(e){var g=camGeom(),a=worldFromScreen(0,g.H/2),b=worldFromScreen(g.W,g.H/2);return{x0:Math.max(0,Math.min(a.x,b.x)),x1:Math.min(e.pl.w,Math.max(a.x,b.x))}}
/* the light's centre now (wall units), eased in and out across the framed wall over the sweep's share of the wake */
function wlSweep(e,t){var sp=wlSpan(e),w=sp.x1-sp.x0,bw=w*0.14,k=Math.min(1,t/WL_WAKE.sweep),q=k<0.5?2*k*k:1-Math.pow(-2*k+2,2)/2;return{sp:sp,w:w,bw:bw,cx:sp.x0-bw+(w+2*bw)*q}}
function wlAlpha(){var a=audienceNow()==="fun"?0.75:audienceNow()==="expert"?0.45:0.6;return a*(motionCalm()?0.6:1)}
on("world.drawUnder",function(e){var t=wlWakeT();if(t<0)return;WORLD.busy=true;var x=e.ctx,pl=e.pl,Z=wlSweep(e,t),a=wlAlpha(),still=motionOf("transition")!=="play";
  x.save();x.globalCompositeOperation="lighter";if(still){x.globalAlpha=a*0.5*Math.sin(Math.PI*t);x.fillStyle=c32(WALL_ART.white,1);x.fillRect(Z.sp.x0,0,Z.w,pl.h);x.restore();return}
  // the light: a warm glaze-gold rim round a white core (light on glazed tiles)
  var warm=themeVar("--ts-wall-mark"),gr=x.createLinearGradient(Z.cx-Z.bw,0,Z.cx+Z.bw,0);gr.addColorStop(0,c32(WALL_ART.white,0));gr.addColorStop(0.3,warm);gr.addColorStop(0.5,c32(WALL_ART.white,1));gr.addColorStop(0.7,warm);gr.addColorStop(1,c32(WALL_ART.white,0));
  x.globalAlpha=a*(t<WL_WAKE.sweep?1:Math.max(0,1-(t-WL_WAKE.sweep)/0.1));x.fillStyle=gr;x.fillRect(Z.cx-Z.bw,0,Z.bw*2,pl.h);x.restore()});
/* each place's glint: the moment the light reaches its marker (kept in ui.wl.lit), a ring opens and fades; never under Calm or Reduce Motion */
on("world.drawOver",function(e){var t=wlWakeT();if(t<0||motionCalm()||motionOf("transition")!=="play")return;var x=e.ctx,u=1/e.sc,Z=wlSweep(e,t),now=performance.now(),lit=ui.wl.lit||(ui.wl.lit={}),
    play=profileNow().style==="balloons",col=themeVar(play?"--ts-accent":"--ts-wall-mark"),fun=audienceNow()==="fun",quiet=audienceNow()==="expert",glow=1000;
  x.save();D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow())||p.pos.x<Z.sp.x0||p.pos.x>Z.sp.x1)return;if(!lit[p.id]&&Z.cx>=p.pos.x)lit[p.id]=now;var at=lit[p.id]?now-lit[p.id]:-1;if(at<0||at>glow)return;var q=at/glow,r=(16+(fun?34:24)*q)*u;
    x.globalAlpha=(quiet?0.6:1)*(1-q);x.lineWidth=(fun?4:3)*u*(1-q*0.5);x.strokeStyle=col;x.beginPath();x.arc(p.pos.x,p.pos.y,r,0,7);x.stroke();
    x.globalAlpha=(quiet?0.25:0.45)*(1-q);x.fillStyle=c32(WALL_ART.white,1);x.beginPath();x.arc(p.pos.x,p.pos.y,r*0.8,0,7);x.fill()});x.restore()});

/* ----- the doors ----- */
function wlDoorsShow(){var W=ui.wl;clearTimeout(W.t);if(!W.phase)return;W.phase="doors";
  /* round L3g: the visitor already answered on Azu's welcome: Guide me starts the tour, On my own is Just look around (no second question) */
  var en=W.soon?"":wlEntry();if(en==="guided"&&wlRoute()){wlDoor("tour");return}if(en==="own"){wlDoor("look");return}var doors=wlDoors(),line=W.soon?TXT("wl_play_soon"):wlLine(doors);W.doors=doors.map(function(d){return d.k});wlToast(doors,line);
  if(W.said!==line){W.said=line;stopSpeech();say(line,function(){},function(){})}emit("welcome.doors",W.doors);if(typeof renderGuide==="function"&&!G.on)renderGuide()}
function wlToast(doors,line){ph.querySelectorAll(".wl-doors").forEach(function(x){x.remove()});var first=doors.filter(function(d){return d.k==="continue"||d.k==="tour"||d.k==="again"}),rest=doors.filter(function(d){return first.indexOf(d)<0});
  var b=function(d,kind){return{label:wlDoorLabel(d),kind:kind,size:"s",width:d.k==="again"?"":"full",attrs:' data-wl="'+d.k+'"'}};
  /* round L3e (as calm as the other Choose questions): Azu's line, the recommended door full width (Start again beside Continue), each
     themed route one outlined door under it, and Play, Watch the wall and Just look around one quiet row of words; every door kept */
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:line,role:"dialog",hook:"rt-offer wl-doors",attrs:' aria-label="'+TXH("wl_doors")+'"',
    actions:first.map(function(d,i){return b(d,i?"soft":"main")}).concat(wlRoutes().map(function(r){return{label:r.label,kind:"outline",size:"s",width:"full",attrs:' data-wl="route:'+esc(r.id)+'"'}})),
    quiet:rest.map(function(d){return Object.assign(b(d,"text"),{width:""})})});var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
/* round P10.11 (_4.5 T3): the other routes the welcome offers beside its tour, at most ROUTE_FLEX.welcome_max (welcome.routes: the topic
   routes ranked by the visitor's interests, Fun's story tour first: world/route-themes.js); none while a route is kept (Continue first) */
function wlRoutes(){var r=wlRoute();if(r&&rtHeldOffer(r.id))return[];return pipe("welcome.routes",[]).slice(0,ROUTE_FLEX.welcome_max)}
/* round P10.5 (the P10.4 review's mark): while the welcome shows, Azu at home by the ✦ (he stays home, call 132 a) is an obstacle for the
   wall's name labels (world/world.js wallLabelsDraw), so a label his figure would cover moves by the labels' spot rule; the doors' toast
   too, so a moved label never lands under it (text L's taller toast). In wall units. Unity: the mascot's and the toast's screen rects back
   through the AR camera onto the wall plane, added to the label placer's obstacles */
/* round L1c: Azu on the wall is an obstacle for the labels at every moment (the welcome's doors only during the welcome) */
function wlAzuBoxes(){return[[".azfab.onwall","azu:home"]].concat(ui.wl.phase?[[".wl-doors","welcome:doors"]]:[]).map(function(k){var a=ph.querySelector(k[0]);if(!a||!a.getClientRects().length)return null;
  var r=phRect(a),p=worldFromScreen(r.l,r.t),q=worldFromScreen(r.l+r.w,r.t+r.h);return{id:k[1],box:{x:Math.min(p.x,q.x),y:Math.min(p.y,q.y),w:Math.abs(q.x-p.x),h:Math.abs(q.y-p.y)}}}).filter(Boolean)}
/* call 137 b: when a wall label still lies on Azu at home after the labels made room (no free spot beside him: the palace's name at text L),
   Azu steps to the ✦'s other side, still home (call 132 a), for the rest of the welcome (round L1c: at any moment, Azu keeps clear of the
   wall's labels; it holds until the welcome closes or the wall changes); the labels then take their places again. Over the
   action bar (Azu above the ✦ in its middle) he steps sideways along the bar's top to the side with more room, just clear of the label
   (where it was put and where its look puts it); beside a corner ✦ the row turns round. Unity: the mascot's home offset on the guide
   button's anchor (its USS translate), the label placer's result read once a frame */
on("wall.labelsPlaced",function(items,res,obs){var W=ui.wl;if(W.azSwap)return;var az=obs.filter(function(o){return o.id==="azu:home"})[0],a=ph.querySelector(".azfab.onwall");if(!az||!a)return;
  var bx=[];items.forEach(function(it,i){var r=res[i];if(r.hidden||r.off||lbArea({x:r.x,y:r.y,w:it.w,h:it.h},az.box)<=0)return;[{x:r.x,y:r.y},{x:it.x,y:it.y}].forEach(function(q){bx.push(worldToScreen(q.x,q.y).x,worldToScreen(q.x+it.w,q.y).x)})});if(!bx.length)return;
  var ar=phRect(a),Wd=ph.offsetWidth,m=parseFloat(themeVar("--ts-space-2"))||8,l=Math.min.apply(null,bx),r=Math.max.apply(null,bx),dx=Wd-r>=l?r+m-ar.l:-(ar.l+ar.w-l+m);
  W.azSwap={dx:Math.round(Math.max(m-ar.l,Math.min(Wd-m-ar.l-ar.w,dx)))};wlAzuSide();if(typeof gdLog==="function")gdLog("event","the wall's welcome: a label had no free spot beside Azu, he steps to the ✦'s other side");emit("welcome.azSwap",W.azSwap.dx);worldKick()});
function wlAzuSide(){var w=ph.querySelector(".gbtn-wrap:not(.intour)"),s=ui.wl.azSwap;if(!w)return;var a=w.querySelector(".azfab"),bar=ph.classList.contains("mainbar");
  w.classList.toggle("az-swap",!!s&&!bar);if(a)a.style.translate=s&&bar?s.dx+"px 0":""}
on("fabLayer.after",wlAzuSide);
/* the welcome closes: its toast goes; Azu stays on the wall when a route takes him on (the tour's own Azu), else goes home */
function wlClose(why,keepAzu){var W=ui.wl,was=W.phase;clearTimeout(W.t);W.phase=null;W.said="";W.azSwap=false;wlAzuSide();ph.querySelectorAll(".wl-doors").forEach(function(x){x.remove()});if(was==="watch")wlWatchEnd(true);
  if(was&&!keepAzu&&!G.on&&typeof azWallOff==="function")azWallOff();if(was)emit("welcome.closed",why||"")}
/* a door pressed (or a tap during the wake: the doors at once) */
ph.addEventListener("click",function(e){var W=ui.wl;if(W.phase==="wake"){e.stopPropagation();e.preventDefault();wlDoorsShow();return}
  if(W.phase==="watch"){e.stopPropagation();e.preventDefault();wlWatchEnd();return}
  var b=e.target.closest&&e.target.closest("[data-wl]");if(!b||W.phase!=="doors")return;e.stopPropagation();e.preventDefault();feedback("tap");wlDoor(b.dataset.wl)},true);
function wlDoor(k){var r=wlRoute(),W=ui.wl;if(typeof gdLog==="function")gdLog("event","the wall's welcome: "+k);emit("welcome.door",k);
  /* round P10.5: Play opens the hunt (Experiences › 6.2; Expert plays its own form); with no game to play, a gentle soon */
  if(k==="play"){if(firstAnswer("welcome.play")===true)return;if(huntPlayable()){wlClose(k);stopSpeech();huntStart("the welcome's Play");return}W.soon=true;wlDoorsShow();return}
  if(k==="tour"||k==="again"){wlClose(k,true);stopSpeech();rtStart(r.id,{why:k==="again"?"the welcome's Start again":"the welcome"});return}
  if(k==="continue"){wlClose(k,true);stopSpeech();rtContinue(r.id);return}
  if(k.indexOf("route:")===0){wlClose(k,true);stopSpeech();rtStart(k.slice(6),{why:"the welcome"});return}
  if(k==="watch"){wlClose(k);W.phase="watch";ph.classList.add("wl-watch");if(prefOf("life")&&typeof lifeReset==="function")lifeReset();worldKick();stopSpeech();say(TXT("wl_watch"),function(){},function(){});return}
  if(k==="look"){wlClose(k);stopSpeech();say(TXT("wl_look"),function(){},function(){})}}
/* Watch the wall ends at a tap: the chrome comes back */
function wlWatchEnd(quiet){ph.classList.remove("wl-watch");if(ui.wl.phase==="watch"){ui.wl.phase=null;if(!quiet)emit("welcome.closed","watch ended")}}
on("screenChanged",function(){if(ui.view!=="main"&&ui.wl.phase)wlClose("another screen")});
on("route.started",function(){if(ui.wl.phase)wlClose("a route started",true)});on("route.continued",function(){if(ui.wl.phase)wlClose("a route continued",true)});
/* the Editor's demo, the Try and the console: the welcome now (a new visit's), from the main screen with nothing open */
function wlPlay(why){if(G.on)stopTour();tapClose();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute(why||"the welcome");wlClose("played again");if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);ui.wl.due=false;wlBegin()}

/* ----- the Editor: App › 1.3 › Main AR screen › The wall's welcome (editor/app-main.js's apMain.parts) ----- */
on("apMain.parts",function(h){var A="D.app.welcome";return h+fo("ap:welcome",'The wall\'s welcome <span class="sub">· the wall wakes and offers the visit\'s ways in</span>',null,function(){
  return note("After the app's launch, the first time the visitor frames the wall: the wall wakes (a light sweeps it, the places glint in turn, Azu steps out by the nearest place and waves), then Azu's welcome and the doors: Take the tour (or Continue the tour, with Start again beside it, when a route is kept), Play, Watch the wall, Just look around. The visit's clock starts here. What it offers now, for the scope bar's visitor: Experiences › 6.1's The welcome line. Unity: WallWelcome and a WallMoment Timeline (PROPOSED).")+
    row("The welcome",pseg(A+".on",["true","false"],["On","Off"]),"Off: the visit starts on the wall with no doors (the routes are in Explore and the ✦ menu); the visit's clock then starts at its first route.")+
    row("The wake",pseg(A+".wake",["wake","none"],["The wall wakes","None"]),"The moment before the doors (about 4 s, any tap skips it). Calm: one soft sweep; Reduce Motion: a fade; Fun: Azu pops out; Expert: a quieter glint. None: the doors at once. Unity: a WallMoment (Experiences › 6.3) played once a visit.",true)+
    row("Play",pseg(A+".play",["true","false"],["On","Off"]),"The game door. Until a game plays (Experiences › 6.2) it says, gently, that games come soon, and the doors stay.",true)+
    row("Watch the wall",pseg(A+".watch",["true","false"],["On","Off"]),"The wall alone: the screen's chrome steps back and the living wall plays (Wall Life; the wall's show joins it later) until a tap.",true)+
    row("Try",'<button class="del" type="button" data-wltry="1">Play the welcome</button>',"The welcome as a new visit sees it, on the phone now (the visit's clock starts again).")+ownbar("ap:welcome")+ownPanels("ap:welcome")},3)});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.app\\.welcome\\.|"));
rowDemos(function(key){if(/^D\.app\.welcome\./.test(key))return{wall:true,wait:0,act:function(){wlPlay("the Editor's demo")},ring:".wl-doors|.mainc"}});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-wltry]");if(!b)return;e.stopPropagation();e.preventDefault();wlPlay("the Editor's Try")},true);
/* Experiences › 6.1: what the welcome would offer now, in one line (wall-route.js's expRoute.rows) */
function wlPlanLine(){var A=D.app.welcome;if(A.on===false||A.on==="false")return"Off (App › 1.3 › The wall's welcome): no doors; the visit's clock starts at the first route";var len=rtLen(),r=D.wall.routes[0],used=ui.rtVisitT0?Math.round((rtNow()-ui.rtVisitT0)/60000):0;
  return wlDoors().map(function(d){return d.k==="play"&&d.soon?wlDoorLabel(d)+" (soon)":wlDoorLabel(d)}).join(" · ")+" — "+(LENGTH_NAMES[len]||len)+", the tour about "+(r?rtPlan(r,{level:len}).min:1)+" min"+(ui.rtVisitT0?", at the wall for "+used+" min (information only: nothing is cut)":"")}
on("expRoute.rows",function(h){return h+rowRo("The welcome",wlPlanLine(),"What the wall's welcome would offer now to the scope bar's visitor (App › 1.3 › The wall's welcome): its doors in their order (Continue first when this route is kept, Start again beside it), the tour's real minutes at the visitor's Depth and the visit's clock (information only, round P10.7t). Passive: nothing is set here.")});

/* ----- the voice registry: the welcome (each length's minutes), Continue (each stop of the route), Play's soon, Watch the wall, Just
   look around, each audience ----- */
on("voice.lines",function(V){var O="world/wall-welcome",r=wlRoute();if(!r)return;var n=rtStops(r).length,mins=[];(r.lengths||[]).forEach(function(len){var m=rtPlan(r,len).min;if(m&&mins.indexOf(m)<0)mins.push(m)});
  V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";mins.forEach(function(m){V.add(O,"The wall's welcome · about "+m+" min"+who,rtFill(TXT("wl_hello"),null,{0:fmtNum(m)}))});
    for(var k=1;k<=n;k++)V.add(O,"The wall's welcome · Continue, stop "+k+" of "+n+who,rtFill(TXT("wl_back"),null,{0:fmtNum(k),1:fmtNum(n)}));
    V.add(O,"The wall's welcome · Play: soon"+who,TXT("wl_play_soon"));V.add(O,"The wall's welcome · Watch the wall"+who,TXT("wl_watch"));V.add(O,"The wall's welcome · Just look around"+who,TXT("wl_look"))})});
