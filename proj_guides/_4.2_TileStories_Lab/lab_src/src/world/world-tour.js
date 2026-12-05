/* The tour on the wall (round P9.0, calls 106 and 108; study _4.3 §4 a, e, f, g; Unity: WorldTourController, TourBalloon, RestView).
   With the camera on, On tap's Tour starts the place's tour in the world (Guide › 7.2 › In the world › Where the tour plays: On the wall,
   the default, or In the card): the card stays closed, the tour's steps are the same steps (guide/tour.js asks tour.onWall: no travel, no
   scroll), and the On tap tag turns into the tour balloon:
   - The balloon is the tag's own panel in its Playing state (the look's kind, the shared panel component, opaque: Premium paper, Playful
     its sticker), its position on the wall (beside the place on its free side: world/labels.js's candidate solver, never over the place
     or a model standing there), its size on the screen in pt (the tokens --ts-balloon-*), facing the screen. Three sizes from the step's
     stage (world/tour-stage.js): Bead (the wall acts), Caption (the guide tells: two lines at most, the line said now lit), Panel (the step
     asks: the block's compact form, at most 60 % of the screen's height). A tap goes up one size; the stage's size changes only at a step,
     between sentences. ⤢ opens the card at Half at the same step; the card's Back to the wall brings the balloon back.
   - The string: the needle turned soft, from the place to the balloon, sagging slack and thinning stretched (world/balloon-leash.js).
   - The spring and the leash: the balloon moves only once the place leaves the dead zone, on a critically damped spring (Fun: one soft
     overshoot), up to the leash (Places › 3.1 › The leash); Reduce Motion fades it to its new place.
   - Look-away (world/look-away.js): Away docks a Bead at the screen's edge with an arrow, shrinking as the place nears, Azu leaning there;
     a step that needs the wall (its stage) holds at its line's end and asks to look back; the return ties the string again and goes on.
     Lowered (the preview bar's Lower the phone, the Mini's Rest) shows the rest view: the wall's picture at the place's pose with every
     overlay still playing (App › 1.5 › Comfort: Lowering the phone: Rest view, or Pause the tour).
   - Azu hops from the guide's button onto a ledge by the place on the balloon's side (the region's foot, outside its box, 64-96 pt) and points at the
     told part (mascot/walk.js's wall host, the director's point and look-at); Reduce Motion: he appears; Mascot Off: the Bead only.
   - The end: the balloon becomes the What next? panel (guide/tour-end.js's sections in the Panel size).
   Round P9.1 (call 110): the balloon sits close to its place on its free side (the candidates around the place's box, a string's gap
   from it, never over another place's label, its own name or Azu), its string drawn over a dark halo with a knot at the place; Azu
   stands on the balloon's side of the place; the docked Bead is a pill with Azu, the place's name and an arrow; the longest phone-up
   gives a tip ("You can lower the phone"), never the rest view by itself; while the tour plays the told place is in the spotlight
   (world.told: world/world.js dims the rest, world/wall-life.js pauses its loops and keeps them off the place and its name); the
   look-back lines are said (and in the line registry).
   Without the camera (Explore's Tours, On tap from the wall's photo) the whole tour plays on the rest view of the wall's photo
   (wall.picture: screen/explore.js wallPictureOn), the card one tap away as ever.
   Round P10.0 (call 118): a route's link (world/wall-route.js sets ui.wt.link = {to, title}) keeps the balloon and Azu between two
   stops: the told place becomes the next one, so the balloon glides to it on its spring (or docks at the edge, named by the link's
   title, "Next along the wall: …"), Azu walks along the ledge (mascot/walk.js), and the next stop's tour takes them over (wtStart). */
D.guide.tourWhere="wall";
/* the balloon's size per stage (Guide › 7.2 › In the world): the wall acts, the guide tells, the step asks */
D.guide.wtSize={wall:"bead",tell:"caption",ask:"panel"};
/* App › 1.5 › Comfort (global values): the dead zone (% of the screen each way), the grace before Away (s), the tilt for Lowered (degrees
   under the horizon), the longest phone-up time (s), and what lowering the phone does */
D.app.comfort={dead:60,grace:1,tilt:45,phoneUp:45,lower:"rest"};
/* Marker Config › 2.3: each tag look's Playing state (the balloon's Caption with the place's picture, or its words only) */
D.app.tagPlaying={tag_comp_1:{pic:"off"},tag_comp_2:{pic:"off"},tag_comp_3:{pic:"on"},tag_comp_4:{pic:"on"},tag_comp_5:{pic:"on"}};
/* Lab only: the preview bar's Lower the phone (the phone tilted down, as the GravitySensor would say) */
LAB.lowered=false;
ui.wt=null;
var WT={raf:0,el:null};
function wtOn(){return!!(ui.wt&&ui.wt.on)}
function wtWall(){return wtOn()&&ui.wt.where==="wall"}
function wtPlace(){return ui.wt?byId(D.wall.pois,ui.wt.place):null}
/* a place the tour can play on in the world: the authored wall, a place with a card, the camera on */
function wtCan(placeId){var p=placeId&&byId(D.wall.pois,placeId);return D.guide.tourWhere==="wall"&&LAB.wall==="lisbon"&&!!p&&!!p.card&&!p.soon}
/* the place a tour is asked for: the tapped place, else (Explore's tour, no camera) the wall's place that carries the card */
function wtPlaceFor(place,id){if(place)return place;var p=id&&D.wall.pois.filter(function(x){return x.card===id})[0];return p?p.id:null}
/* the balloon carries the tour's words now (Words during a tour: In the balloon; text L and up: the teleprompter) */
function wtWordsInBalloon(){return wtWall()&&G.on&&D.guide.tourWords==="balloon"&&!wtTextLarge()&&!ui.wt.end}
function wtTextLarge(){var t=String(profileNow().text||"");return/^(l|xl|xxl|large|larger|largest)$/.test(t)}
/* the leash in the wall's units */
function wtLeashU(){return Math.max(0.1,+D.wall.leashM||1.2)*100*D.wall.plane.pxcm}
/* the spring's damping: Fun one soft overshoot, everyone else none */
function wtZeta(){return audienceNow()==="fun"&&motionOf("transition")==="play"?0.7:1}

/* ----- start, stop ----- */
function wtStart(placeId){var was=ui.wt&&ui.wt.link?ui.wt:null;ui.wt={on:true,where:"wall",place:placeId,fresh:true,size:"caption",up:0,i:-1,stage:null,look:{state:"in_view",off:0,low:0},
  rest:false,restBtn:false,held:false,s:null,home:null,t:0,phoneUp:0,end:false,key:"",hop:true,pose:null};ph.classList.add("wt-on");
  // a route's next stop (its link arrived): the balloon goes on from where it is, Azu walks on (no hop), the rest view stays
  if(was){ui.wt.s=was.s;ui.wt.hop=false;ui.wt.phoneUp=was.phoneUp;if(was.rest){ui.wt.rest=was.rest;ui.wt.restBtn=was.restBtn;ui.wt.pose=was.pose;ph.classList.add("wt-resting");wtPose(wtPlace())}}
  // no camera: the whole tour plays on the rest view of the wall's photo
  if(!cameraOn()){ui.wt.restBtn=true;wtRestOn("no camera")}emit("wt.started",placeId);wtKick()}
function wtEnd(){if(!ui.wt)return;ui.wt.ending=true;wtRestOff();ui.wt=null;ph.classList.remove("wt-on","wt-resting","wt-spot");azWallOff();var l=ph.querySelector(".wtour");if(l)l.remove();wtBack(false);wsClear();
  if(!cameraOn()&&ui.view==="main"&&ui.stop==="closed"){goScreen("explore",{stop:"closed"});renderPhone(false)}worldKick()}
function wtKick(){if(!WT.raf)WT.raf=requestAnimationFrame(wtFrame)}
on("tour.stage",function(place,id){var p=wtPlaceFor(place,id);return wtCan(p)?p:undefined});
on("tour.toWall",function(place){wtStart(place)});
/* without the camera the wall's photo shows while a tour plays on it (its rest view) */
on("wall.picture",function(){return ui.wt&&ui.wt.where==="wall"&&!ui.wt.end?true:undefined});
/* (asked from startTour.before on, before G.on: a tour on the wall is one with ui.wt in its wall stage) */
on("tour.onWall",function(){return wtWall()&&!ui.wt.end?true:undefined});
on("startTour.before",function(){if(ui.wt&&!ui.wt.fresh)wtEnd();else if(ui.wt)ui.wt.fresh=false});
on("stopTour.after",function(){if(ui.wt&&!ui.wt.end&&!ui.wt.link)wtEnd()});

/* ----- the step: its stage, the balloon's size, the stage on the wall ----- */
/* the kind a step tells: a block's kind, a story row's medium (a Before / After slot, a 3D model) or the story, the hero's header */
function wtKindOf(st){if(!st)return"";if(st.ref==="hero")return"header";var id=String(st.ref||"").slice(2);
  if(/^b:/.test(st.ref)){var b=byId(D.poi.card||[],id);return b?b.kind:""}
  var r=byId(D.poi.story||[],id),sl=r&&r.slots||[];if(sl.some(function(s){return s&&s.before}))return"before_after";if(sl.some(function(s){return s&&s.model}))return"model_3d";return"story"}
/* a kind's declaration (src/blocks/registry.js `stage`), its default the author's pick (Detail Card › 4.3 › the kind › In the world) */
function wtKindDecl(kind,st){var k=BLOCK_KIND[kind],d=k&&k.stage;if(!d)return null;
  // a declaration for one form of the kind only (the Inline block's flip card): a step on another Inline block plays in the balloon
  if(d.only==="flip"&&st&&!wsFlipOf(st))return null;var own=(D.card.blockDefs[kind]||{}).stage,all=[d.def].concat(d.allow||[]);
  var def=own&&all.indexOf(own)>=0?own:d.def;return{def:def,allow:all.filter(function(s){return s!==def}),needs:d.needs||"",fall:d.fall||""}}
/* the place has what a stage needs: Quick facts' named parts, a model standing on the wall */
function wtHas(p,decl){return function(s){if(!decl||s!==decl.def||!decl.needs)return true;if(decl.needs==="parts")return(p.world.parts||[]).some(function(q){return q.fact!=null});if(decl.needs==="model")return!!modelWallOf(p.id);if(decl.needs==="tile")return!!wsTileOf(p);return true}}
/* the step's stage now (the step's Where, its kind's, the balloon; the limits) */
function wtStageOf(st,p){var kind=wtKindOf(st),decl=wtKindDecl(kind,st);return Object.assign({kind:kind,decl:decl},tourStageResolve(st&&st.where||"",decl,wtHas(p,decl),motionOf("travel")!=="play"))}
/* a step asks the visitor */
function wtAsks(st){return!!st&&(st.kind==="request"||st.kind==="quiz")}
on("runStep.after",function(){if(!wtWall()||!G.on)return;var st=D.tour.guideSteps[G.i],p=wtPlace();if(!st||!p)return;
  ui.wt.i=G.i;ui.wt.stage=wtStageOf(st,p);ui.wt.up=0;ui.wt.held=false;ui.wt.size=st.act==="end"?"panel":balloonSizeFor(ui.wt.stage.stage,wtAsks(st),D.guide.wtSize);ui.wt.home=null;
  // the longest phone-up (call 110 d): a tip that the phone may come down; the tour stays live, the rest view only by lowering or Rest
  if(ui.wt.phoneUp>=(+D.app.comfort.phoneUp||45)&&ui.wt.look.state!=="lowered"){ui.wt.phoneUp=0;wtTip()}
  wsShow(st,ui.wt.stage,p);wtPoint();wtKick()});
/* Azu points at the told part (the stage's element, else the balloon) through the director */
function wtPoint(){if(guideSetting("mascot")===false)return;var t=wsTold()||ph.querySelector(".wt-ball");if(!t)return;var r=phRect(t);
  G.azLookAt={x:r.l+r.w/2,y:r.t+r.h/2,key:"wt:"+G.i,at:performance.now()};gesturePlay("point",{why:"the told part on the wall"})}
/* the step's element on the wall: its stage's (the wipe, the pinned facts) or the balloon's Panel (the flip card, the quiz) */
on("stepEl.answer",function(st){if(!wtWall()||!G.on||ui.wt.end)return;var s=wsElOf(st);if(s)return s;var b=ph.querySelector('.wt-ball [data-wtstep="'+st.id+'"]');return b||undefined});
/* a step that needs the wall holds at its line's end while the place is away; the return goes on */
on("tourStep.hold",function(st){if(!wtWall()||!ui.wt.stage||!lookAwayWaits(ui.wt.look.state,ui.wt.stage.stage))return;ui.wt.held=true;G.waiting=true;wtDraw(true);
  // the look-back line, said once the step's own line has ended (the dock shows it too)
  var i=G.i;setTimeout(function(){if(!ui.wt||!ui.wt.held||G.i!==i||!G.on)return;var p=wtPlace(),t=fmt(TXT(wtDockSide()==="left"?"wt_look_left":"wt_look_right"),L(p.name));ui.wt.lookSaid=t;renderGuide(t);say(t,function(k){markWord(k,null)},function(){})},250);return true});

/* ----- the frame: the look-away rule, the spring, the drawing ----- */
function wtFrame(now){WT.raf=0;if(!ui.wt)return;var p=wtPlace();if(!p){wtEnd();return}
  var onWall=ui.wt.where==="wall"&&ui.view==="main"&&ui.stop==="closed"&&worldOn();
  ph.classList.toggle("wt-on",onWall);ph.classList.toggle("wt-spot",onWall&&!!WORLD.told&&!!WORLD.told.dim);
  if(onWall){wtUpdate(now,p);wtDraw(false);if(ui.wt.refit){ui.wt.refit=false;mainPaint()}}else{var l=ph.querySelector(".wtour");if(l)l.style.display="none";azWallOff();ui.wt.t=0;ui.wt.hop=true}
  wtBack(G.on&&ui.wt.where==="card");
  WT.raf=requestAnimationFrame(wtFrame)}
function wtUpdate(now,p){var w=ui.wt,dt=w.t?Math.min(0.5,(now-w.t)/1000):0,c=D.app.comfort,W=ph.offsetWidth,H=ph.offsetHeight;w.t=now;
  var P=worldToScreen(p.pos.x,p.pos.y),on=!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H,dead=on&&inDeadZone(P.x,P.y,W,H,(+c.dead||60)/100),
    look=worldFromScreen(W/2,H/2),Lu=wtLeashU(),reach=Math.hypot(look.x-p.pos.x,look.y-p.pos.y)/Lu,was=w.look.state;
  w.look=lookAwayStep(w.look,{dt:dt,dead:dead,leash:reach<=1,onScreen:on,tracking:true,tilt:LAB.lowered?(+c.tilt||45)+20:0,rest:w.restBtn},{grace:+c.grace||1,tilt:+c.tilt||45});
  var st=w.look.state;if(st!==was)wtLookChanged(was,st);
  if(w.rehome){w.rehome=false;w.home=null}if(!w.home)w.home=wtHomeSolve(p);
  if(!w.s)w.s={x:w.home.x,y:w.home.y,vx:0,vy:0};
  if(lookAwayTied(st)||st==="lowered"){var to=leashTarget(w.home,p.pos,look,Lu,dead||st==="lowered");w.to=to;
    if(motionOf("travel")!=="play"){var a=worldToScreen(w.s.x,w.s.y),b=worldToScreen(to.x,to.y);if(Math.hypot(a.x-b.x,a.y-b.y)>24||dt===0){w.s={x:to.x,y:to.y,vx:0,vy:0};w.fade=now}}
    else w.s=springStep(w.s,to,dt,(themeMs("--ts-duration-spring")||350)/1000,wtZeta())}
  if(st==="in_view"||st==="edging")w.phoneUp+=dt}
/* a change of the look-away state: Away docks the Bead, Lowered rests, the return ties the string and goes on */
function wtLookChanged(was,st){var w=ui.wt;emit("wt.look",st,was);
  if(st==="lowered"){if(D.app.comfort.lower==="pause"){if(G.on&&!G.paused)pauseTour()}else wtRestOn("lowered")}
  if(was==="lowered"&&st!=="lowered"){if(D.app.comfort.lower==="pause"){if(G.on&&G.paused)resumeTour()}else wtRestOff()}
  if(st==="away"&&guideSetting("mascot")!==false)gesturePlay("edge",{why:"the place is out of view"});
  if(lookAwayTied(st)&&w.held&&G.on){w.held=false;G.waiting=false;tourNextLater(400)}
  w.key=""}
/* the balloon's rest point beside the place, on its free side: the labels solver's candidates in phone px (the place's marker and a
   model standing there are obstacles), turned into the wall's units so it stays on the wall */
/* call 110 b-c: the balloon close to its place, on its free side. The candidates (the labels solver's order: right, left, the four
   corners, above, below) stand a string's gap (WT_GAP) from the place's box (its marker, a model standing there); each costs what it
   covers (another place's label or marker, the place's own name, Azu standing at the box's foot on that side: the balloon and Azu read
   together, never on each other) and how far the screen's band pushed it; the cheapest wins. Unity: TourBalloon's placement over the
   MarkerOverlapResolver's boxes */
var WT_GAP=28;
function wtHomeSolve(p){var sz=wtBoxSize(ui.wt.size),W=ph.offsetWidth,H=ph.offsetHeight,pb=wtPlaceBox(p),a=worldToScreen(pb.x0,pb.y0),z=worldToScreen(pb.x1,pb.y1),
    Bx={l:Math.min(a.x,z.x),t:Math.min(a.y,z.y),r:Math.max(a.x,z.x),b:Math.max(a.y,z.y)},cx=(Bx.l+Bx.r)/2,cy=(Bx.t+Bx.b)/2,G=WT_GAP,w=sz.w,h=sz.h,
    band={x0:16,y0:wtTopBand(),x1:W-16,y1:H-wtFootBand()},az=wtAzuSize(),
    others=(WORLD.placed||[]).filter(function(q){return!q.hidden&&!q.off}).map(function(q){return{x:q.x,y:q.y,w:q.w,h:q.h,own:q.id===p.id}}),
    marks=D.wall.pois.filter(function(q){return q!==p&&scopeShown(q,scopeNow())}).map(function(q){var s=worldToScreen(q.pos.x,q.pos.y),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2;return{x:s.x-r,y:s.y-r,w:2*r,h:2*r}}),
    feet={right:{x:Bx.r+az*0.45-az/2,y:Bx.b-az,w:az,h:az},left:{x:Bx.l-az*0.45-az/2,y:Bx.b-az,w:az,h:az}},
    mas=guideSetting("mascot")!==false,Ga=mas?Math.max(G,az+8):G,
    // above the place: centred, Azu standing on its top ledge under the balloon's end (the gap a figure's height); never hugging the
    // screen's edge, where the balloon could not move with the wall
    C=[[Bx.r+G,cy-h/2],[Bx.l-G-w,cy-h/2],[Bx.r+G,Bx.t-h*0.6],[Bx.l-G-w,Bx.t-h*0.6],[Bx.r+G,Bx.b-h*0.4],[Bx.l-G-w,Bx.b-h*0.4],[cx-w/2,Bx.t-Ga-h],[cx-w/2,Bx.b+G]];
  var best=null;C.forEach(function(c,i){var b={x:Math.max(band.x0,Math.min(band.x1-w,c[0])),y:Math.max(band.y0,Math.min(band.y1-h,c[1])),w:w,h:h},side=c[2]==="r"?"right":c[2]==="l"?"left":b.x+w/2<cx?"left":"right",
      cost=i+Math.hypot(b.x-c[0],b.y-c[1])*2+(lbHit(b,{x:Bx.l,y:Bx.t,w:Bx.r-Bx.l,h:Bx.b-Bx.t},4)?1e6:0),
      fz=c[2]?{x:c[2]==="r"?b.x+w+4:b.x-4-az,y:Bx.t-az,w:az,h:az}:feet[side];
    // Azu's own place must be on the screen (its end of the balloon, or the foot on its side)
    if(mas&&c[2]&&(fz.x<band.x0-az*0.1||fz.x+fz.w>band.x1+az*0.1))cost+=1e6;
    others.concat(marks).concat(mas&&!c[2]?[fz]:[]).forEach(function(o){if(lbHit(b,o,6))cost+=1e3+lbArea(b,o)});
    if(!best||cost<best.cost)best={b:b,cost:cost,side:side,i:i}});
  ui.wt.side=best.side;ui.wt.homeAt=best.i;ui.wt.refit=true;
  return worldFromScreen(best.b.x+w/2,best.b.y+h/2)}
/* the balloon's box (px, the pt the tokens give) per size */
function wtBoxSize(size){var bead=parseFloat(themeVar("--ts-balloon-bead"))||48,cw=parseFloat(themeVar("--ts-balloon-caption"))||260;
  // the Caption's height as drawn (its words take one line or two), else two lines' worth
  if(size==="bead")return{w:bead,h:bead};if(size==="caption")return{w:cw,h:ui.wt&&ui.wt.measured&&ui.wt.measured.caption||96};return{w:cw,h:Math.round(ph.offsetHeight*(parseFloat(themeVar("--ts-balloon-panel"))||60)/100)}}
/* the band the balloon keeps to: under the main screen's search and the route's wall strip (round P10.2), over the dock */
function wtTopBand(){var top=ph.getBoundingClientRect().top,b=16;[".mainc .mn-top",".wstrip"].forEach(function(s){var t=ph.querySelector(s);if(t&&t.getClientRects().length)b=Math.max(b,Math.round(t.getBoundingClientRect().bottom-top)+8)});return b}
function wtFootBand(){var d=ph.querySelector(".gdock");if(!d||!d.getClientRects().length)return 24;return Math.round(ph.getBoundingClientRect().bottom-d.getBoundingClientRect().top)+12}

/* ----- the drawing ----- */
/* not an icon (the tour string, a route line driven by the walk): drawn here, Unity Painter2D */
function wtLayer(){var l=ph.querySelector(".wtour");if(!l){l=document.createElement("div");l.className="wtour";l.innerHTML='<svg class="wt-string" aria-hidden="true"><path class="wt-halo"/><path class="wt-line"/><circle class="wt-knot" r="3"/></svg><div class="wt-stage"></div><div class="wt-slot"></div><div class="wt-restchip">'+compHtml("badge",{text:TXT("wt_resting"),tag:true})+'</div>';
  var w=document.getElementById("wall");ph.insertBefore(l,w?w.nextSibling:null)}l.style.display="";return l}
/* the place's tag look now (its kind; a demo may show another look's Playing state) */
function wtTag(p){var k=LAB.wtTagDemo||"tag_comp_5";return{key:k,tag:TAP_TAGS[k]||TAP_TAGS.tag_comp_5}}
function wtDraw(force){var w=ui.wt,p=wtPlace();if(!w||!p)return;var l=wtLayer(),st=w.look.state,size=w.end?"panel":w.size,tied=lookAwayTied(st)||st==="lowered",
    lines=wtWordsInBalloon()?dkWordK(G.tpText||"")+"|"+(G.tpText||"").length:"",key=[size,w.i,w.end,tied,lines,w.held,D.guide.tourWords,wtTag(p).key,G.scene?G.scene.phase:""].join("|");
  if(force||key!==w.key){w.key=key;l.querySelector(".wt-slot").innerHTML=tied?wtBallHtml(p,size):wtDockHtml(p);
    // only one of the balloon and the teleprompter carries the words: a change of who (text L, the words' row) redraws the strip at once
    var wb=wtWordsInBalloon();if(w.wb!==wb){w.wb=wb;teleDraw()}}
  ph.classList.toggle("wt-ba",!!w.stage&&w.stage.kind==="before_after"&&w.stage.stage==="wall");
  var W=ph.offsetWidth,H=ph.offsetHeight,P=worldToScreen(p.pos.x,p.pos.y),path=l.querySelector(".wt-string .wt-line"),svg=l.querySelector(".wt-string");
  svg.setAttribute("viewBox","0 0 "+W+" "+H);
  if(tied){var b=l.querySelector(".wt-ball");if(!b)return;var A=worldToScreen(w.s.x,w.s.y),bw=b.offsetWidth,bh=b.offsetHeight,x=Math.max(12,Math.min(W-12-bw,A.x-bw/2)),y=Math.max(wtTopBand(),Math.min(H-wtFootBand()-bh,A.y-bh/2));
    b.style.left=x.toFixed(1)+"px";b.style.top=y.toFixed(1)+"px";if(w.fade&&performance.now()-w.fade<40)b.classList.add("wt-fadein");w.ballBox={l:x,t:y,r:x+bw,b:y+bh};
    // the balloon placed for the height it has: drawn at another, its home is solved again (its spring glides there)
    w.measured=w.measured||{};if(size==="caption"&&Math.abs((w.measured.caption||96)-bh)>4){w.measured.caption=bh;w.rehome=true}
    // the string: from the place's box (its region, a model standing there) to the balloon's nearest edge point
    var pb=wtPlaceBox(p),q0=worldToScreen(pb.x0,pb.y0),q1=worldToScreen(pb.x1,pb.y1),cx=x+bw/2,cy=y+bh/2,O={x:Math.max(Math.min(q0.x,q1.x),Math.min(Math.max(q0.x,q1.x),cx)),y:Math.max(Math.min(q0.y,q1.y),Math.min(Math.max(q0.y,q1.y),cy))};
    if(O.x>Math.min(q0.x,q1.x)&&O.x<Math.max(q0.x,q1.x)&&O.y>Math.min(q0.y,q1.y)&&O.y<Math.max(q0.y,q1.y))O=P;
    var E={x:Math.max(x,Math.min(x+bw,O.x)),y:Math.max(y,Math.min(y+bh,O.y))},home=worldToScreen(w.home.x,w.home.y),Lpx=Math.max(1,wtLeashU()*camGeom().dw/D.wall.plane.w),
      sg=stringShape(O,E,Math.hypot(A.x-home.x,A.y-home.y)/Lpx,parseFloat(themeVar("--ts-balloon-string"))||2);
    var dd="M"+sg.pts.map(function(q){return q.x.toFixed(1)+" "+q.y.toFixed(1)}).join(" L"),halo=l.querySelector(".wt-string .wt-halo"),knot=l.querySelector(".wt-string .wt-knot");
    path.setAttribute("d",dd);path.style.strokeWidth=sg.width.toFixed(2)+"px";path.style.display=P.behind?"none":"";
    // the halo: the string's own dark edge, so it reads over a pale wall and a dark one alike; the knot ties it to the place
    halo.setAttribute("d",dd);halo.style.strokeWidth=(sg.width+2).toFixed(2)+"px";halo.style.display=P.behind?"none":"";knot.setAttribute("cx",O.x.toFixed(1));knot.setAttribute("cy",O.y.toFixed(1));knot.style.display=P.behind?"none":"";
    l.dataset.slen=Math.round(Math.hypot(E.x-O.x,E.y-O.y));
    l.dataset.stretch=Math.max(0,Math.min(1,Math.hypot(A.x-home.x,A.y-home.y)/Lpx)).toFixed(2)}
  else{path.style.display="none";l.querySelector(".wt-string .wt-halo").style.display="none";l.querySelector(".wt-string .wt-knot").style.display="none";wtDockPlace(l.querySelector(".wt-dock"),P,W,H)}
  l.dataset.state=st;l.dataset.size=size;
  wsPlace(p,l);wtAzu(p,P,st)}
/* the docked Bead is an edge pointer: it counts in App › Screens › Main AR screen › Pointing's How many (world/pointing.js, round M2) */
on("pointers.others",function(){var w=ui.wt;return wtWall()&&w.look&&!(lookAwayTied(w.look.state)||w.look.state==="lowered")?1:0});
/* the balloon's markup per size: the tag's panel in its Playing state */
function wtBallHtml(p,size){var T=wtTag(p),kind=T.tag.kind,st=D.tour.guideSteps[G.i],n=D.tour.guideSteps.length,pic=(D.app.tagPlaying[T.key]||{}).pic!=="off"&&firstAnswer("wt.pic")!==false,
    card=ui.wt.link?"":compHtml("iconButton",{icon:"onScreen",size:"s",aria:TXT("wt_card"),attrs:' data-wt="card"',hook:"wt-cardb"}),body="";
  if(ui.wt.end)body='<div class="wt-end">'+tePanelHtml(svPoi())+'</div>';
  else if(size==="bead"){var f=n?(G.i+1)/n:0;body='<span class="wt-bead" data-wt="up">'+uiIcon(wtStepIcon(st))+
    /* not an icon (a progress ring): drawn here, Unity Painter2D */
    '<svg class="wt-ring" viewBox="0 0 52 52" aria-hidden="true"><circle cx="26" cy="26" r="23" class="tr"/><circle cx="26" cy="26" r="23" class="pg" style="stroke-dashoffset:'+(144.5*(1-f)).toFixed(1)+'"/></svg></span>'}
  else if(size==="caption")body=(pic?'<span class="tap-pic wt-pic" style="'+tapPicture(p)+'"></span>':"")+'<span class="wt-words" data-wt="up">'+wtCaptionHtml(st)+'</span>'+card;
  else body='<div class="wt-panelin" data-wtstep="'+(st?st.id:"")+'">'+wtPanelHtml(st)+'</div>'+card;
  return'<div class="tap-tag tap-tag--'+kind+' tap-tag--playing wt-ball wt-ball--'+size+(ui.wt.end?" wt-ball--end":"")+'" role="group" aria-label="'+esc(L(p.name))+'">'+compHtml("panel",{kind:"solid",bare:true,hook:"tap-tagp wt-ballp",html:body})+'</div>'}
/* the step's icon in the balloon's Bead (call 113 e: one Azu: Azu stands by the balloon, so the Bead never shows Azu's still): what the
   step tells, by its block's kind; a story row, the hero, a scene on the wall their own. Unity: TourBalloon's Bead, the kind's icon */
var WT_KIND_ICON={facts:"info",inline:"spark",model_3d:"model3d",compare:"compare",gallery:"frame",map:"map",quiz:"check",timeline:"clock",panorama_360:"eye",audio:"headphones",video:"play"};
function wtStepIcon(st){if(!st)return"spark";if(st.onWall&&typeof sowScene==="function"&&sowScene(st.onWall))return"crack";if(st.ref==="hero")return"landmark";if(/^r:/.test(st.ref||""))return"lines";
  var b=/^b:/.test(st.ref||"")?byId(D.poi.card||[],st.ref.slice(2)):null;return b&&WT_KIND_ICON[b.kind]||"spark"}
/* the Caption: the words (two lines, the line said now lit), else the step's title; a card-only kind adds More in the card */
function wtCaptionHtml(st){var h="";if(wtWordsInBalloon()&&G.tpText){var t=G.tpText,Pl=tpLines(t),k=dkWordK(t),i=tpLineOf(Pl.ls,Math.max(0,k)),ln=function(x,c){var l=Pl.ls[x];return l?'<p class="wt-l '+c+'">'+tpWords(Pl,l.a,l.b,k)+'</p>':""};
    h=ln(i,"wt-now")}
  else h='<b class="wt-l wt-title">'+esc(ui.wt.link?ui.wt.link.title:st?stepTitle(st):"")+'</b>';
  var s=ui.wt.stage;if(s&&s.stage==="card")h+=compHtml("chip",{label:TXT("wt_more"),attrs:' data-wt="card"'});return h+wsBalloonExtra()+(firstAnswer("wt.balloon")||"")}
/* the Panel: the step's block in its compact form (the card's own drawing, held to 60 % of the screen), else the Caption */
function wtPanelHtml(st){var b=st&&/^b:/.test(st.ref)?byId(D.poi.card||[],st.ref.slice(2)):null;if(b){try{return'<div class="wt-blk">'+blockPreviewHtml(b)+'</div>'}catch(e){}}return wtCaptionHtml(st)}
/* the docked Bead with its arrow at the screen's edge on the place's side */
function wtDockHtml(p){var nm=L(p.name),lk=ui.wt.link,side=ui.wt.side==="left"?"right":"left",ln=ui.wt.held?'<span class="wt-dockln">'+esc(fmt(TXT(wtDockSide()==="left"?"wt_look_left":"wt_look_right"),nm))+'</span>':"";
  // call 110 c: larger, the place's name beside Azu and an arrow turned to it ("The Ribeira Palace ←"), on the solid panel (light and dark)
  return'<button type="button" class="wt-dock" data-wt="turn" aria-label="'+esc(lk?lk.title:fmt(TXT("wt_away"),nm))+'">'+compHtml("panel",{kind:"solid",bare:true,hook:"wt-dockp",html:'<span class="wt-bead">'+(guideSetting("mascot")!==false?mascotStill():uiIcon("tour"))+'</span><b class="wt-dockn">'+(lk&&lk.lead?'<small class="wt-docklead">'+esc(lk.lead)+'</small>':"")+esc(nm)+(lk&&lk.far?'<small class="wt-dockfar">'+esc(lk.far)+'</small>':"")+'</b><i class="wt-arrow" aria-hidden="true">'+uiIcon("chev")+'</i>'})+ln+'</button>'}
function wtDockSide(){var p=wtPlace();if(!p)return"left";var P=worldToScreen(p.pos.x,p.pos.y);return P.x<ph.offsetWidth/2?"left":"right"}
/* the dock point: the screen's edge on the line from the centre to the place, inset; it shrinks as the place nears (MRTK's
   DirectionalIndicator), the arrow turned to the place */
function wtDockPlace(d,P,W,H){if(!d)return;var cx=W/2,cy=H/2,dx=P.x-cx,dy=P.y-cy,top=wtTopBand()+28,bot=H-wtFootBand()-96,m=48,tx=dx?((dx>0?W-m:m)-cx)/dx:Infinity,ty=dy?((dy>0?bot:top)-cy)/dy:Infinity,t=Math.min(Math.abs(tx),Math.abs(ty));
  if(!isFinite(t))t=0;var x=cx+dx*t,y=cy+dy*t,far=Math.hypot(Math.max(0,-P.x,P.x-W),Math.max(0,-P.y,P.y-H)),k=0.9+0.1*Math.min(1,far/W),hw=d.offsetWidth*k/2;
  // the pill kept inside the screen (its name never cut at the edge)
  x=Math.max(12+hw,Math.min(W-12-hw,x));
  // round P10.0: never over a model standing on the wall nor its label (the pointers' rule, world/pointing.js): it goes over them, under
  // them when there is no room above
  var hh=d.offsetHeight*k/2,g=8;[].map.call(ph.querySelectorAll("[data-m3dwall],[data-m3dlabel] .ts-recon"),function(e){var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}}).filter(function(o){return o.r>o.l&&o.r>0&&o.l<W&&o.b>0&&o.t<H})
    .sort(function(a,b){return a.t-b.t}).forEach(function(o){if(x-hw<o.r+g&&x+hw>o.l-g&&y-hh<o.b+g&&y+hh>o.t-g)y=o.t-g-hh>=top?o.t-g-hh:o.b+g+hh});
  d.style.left=x.toFixed(1)+"px";d.style.top=y.toFixed(1)+"px";d.style.setProperty("--wtk",k.toFixed(3));d.style.setProperty("--wta",(Math.atan2(dy,dx)*180/Math.PI).toFixed(1)+"deg");d.dataset.k=k.toFixed(2);ui.wt.dockAt={x:x,y:y}}
/* Azu: on the ledge by the place while the string holds (a hop from the guide's button the first time), at the edge when away; Mascot
   Off: none (the Bead only); never under 64 pt, never inside the place's box, never on the pointers at the screen's edge (round P10.0) */
/* Azu's size on the wall: 30 cm of the wall at half, never under 64 pt nor over 96 pt */
function wtAzuSize(){var g=camGeom(),k=g.dw/D.wall.plane.w;return Math.max(64,Math.min(96,30*D.wall.plane.pxcm*k*0.5))}
function wtAzu(p,P,st){if(guideSetting("mascot")===false||ui.wt.end){azWallOff();return}var W=ph.offsetWidth,H=ph.offsetHeight,size=wtAzuSize(),to;
  // call 110 c: on the balloon's side of the place, so Azu and the words read together
  if(lookAwayTied(st)||st==="lowered"){to=wtAzuLedge(p,size)}
  // away: the edge lean on the place's side, under the docked Bead (never on it), its share in view the edge record's
  else{var sd=wtDockSide(),e=azEdgeNow(),iv=e&&e.in_view?+e.in_view:0.6,da=ui.wt.dockAt||{y:P.y};to={x:sd==="left"?size*(iv-0.5):W-size*(iv-0.5),y:da.y+size+28}}
  to.y=Math.max(wtTopBand()+size,Math.min(H-wtFootBand(),to.y));var hop=ui.wt.hop;ui.wt.hop=false;azWallStand(to,size,hop,null,!!ui.wt.link);ui.wt.azu={x:to.x,y:to.y,size:size};
  G.azLookAt={x:P.x,y:P.y,key:"wt:place",at:performance.now()}}
/* Azu's ledge on the balloon's side (call 110 c): beside the place's box at its foot when the balloon is beside it; on its top ledge,
   next to the balloon, when the balloon floats above it. Then Azu keeps off the balloon, the step's stage (the facts, the wipe, the
   tile and its back) and a standing model's Reconstruction label: it steps along the ledge, outward first, never past the screen's edge */
function wtAzuLedge(p,size){var bx=wtPlaceBox(p),a=worldToScreen(bx.x0,bx.y0),z=worldToScreen(bx.x1,bx.y1),B={l:Math.min(a.x,z.x),t:Math.min(a.y,z.y),r:Math.max(a.x,z.x),b:Math.max(a.y,z.y)},
    W=ph.offsetWidth,bb=ui.wt.ballBox,left=ui.wt.side==="left",
    obs=[].map.call(ph.querySelectorAll(".wtour .wt-ball,.wtour .wt-fact,.wtour .wt-cmp,.wtour .wt-flip,.wtour .wt-flip.on .bc,.mainc .mn-ptr,.ts-recon"),function(e){var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}}),
    cover=function(c){var q={l:c.x-size*0.4,t:c.y-size,r:c.x+size*0.4,b:c.y};return obs.reduce(function(n,o){return n+Math.max(0,Math.min(q.r,o.r)-Math.max(q.l,o.l))*Math.max(0,Math.min(q.b,o.b)-Math.max(q.t,o.t))},0)},
    free=function(c){return c.x>=size*0.5&&c.x<=W-size*0.5&&cover(c)===0},
    C=[],foot=function(lf){return{x:lf?B.l-size*0.45:B.r+size*0.45,y:B.b}},slide=function(c,dir){for(var i=0;i<=3;i++)C.push({x:Math.max(size*0.5,Math.min(W-size*0.5,c.x+dir*size*0.6*i)),y:c.y})};
  // the balloon above the place: on its top ledge at the balloon's free end (beside it), else under its end; else the foot on the
  // balloon's side, then the other
  if(bb&&bb.b<=B.t+4){C.push({x:left?bb.l-size*0.4-4:bb.r+size*0.4+4,y:B.t},{x:left?bb.r+size*0.4+4:bb.l-size*0.4-4,y:B.t});slide({x:left?bb.l+size*0.5:bb.r-size*0.5,y:B.t},left?1:-1);slide({x:left?bb.r-size*0.5:bb.l+size*0.5,y:B.t},left?-1:1)}
  slide(foot(left),left?-1:1);slide(foot(!left),left?1:-1);
  // nowhere free: the place that covers the least
  return C.filter(free)[0]||C.slice().sort(function(a,b){return cover(a)-cover(b)})[0]}
/* the place's box on the wall (units): its shapes, its point's touch target, and a model standing there */
function wtPlaceBox(p){var b=placeBox(p),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2*D.wall.plane.w/camGeom().dw,o={x0:Math.min(b.x0,p.pos.x-r),y0:Math.min(b.y0,p.pos.y-r),x1:Math.max(b.x1,p.pos.x+r),y1:Math.max(b.y1,p.pos.y+r)};
  modelWallBoxes().filter(function(m){return m.id==="m3d:"+p.id}).forEach(function(m){o.x0=Math.min(o.x0,m.box.x);o.y0=Math.min(o.y0,m.box.y);o.x1=Math.max(o.x1,m.box.x+m.box.w)});return o}

/* the longest phone-up's tip (call 110 d): a small line at the top for a few seconds; the tour goes on live */
function wtTip(){var l=wtLayer(),t=l.querySelector(".wt-tip");if(!t){t=document.createElement("div");t.className="wt-tip";l.appendChild(t)}t.innerHTML=compHtml("badge",{text:TXT("wt_tip_lower"),tag:true});
  ui.wt.tipAt=performance.now();ui.wt.tips=(ui.wt.tips||0)+1;emit("wt.tip");clearTimeout(WT.tipT);WT.tipT=setTimeout(function(){var e=ph.querySelector(".wtour .wt-tip");if(e)e.remove()},6000)}
/* the told place in the spotlight (call 110 a, study C1): while the tour plays on the wall, world/world.js dims the other places and the
   wall outside the place, and world/wall-life.js pauses the loops outside it (App › 1.5 › During a tour: Dimmed, the default; As is:
   nothing dims, nothing pauses). Every Wall Life use keeps off the place's box and its name (k: the dim's fade in, 0..1) */
on("world.told",function(){if(!wtWall()||ui.wt.end)return;var p=wtPlace();if(!p)return;var lb=(WORLD.placed||[]).filter(function(q){return q.id===p.id&&!q.hidden})[0],lbox=null;
  if(lb){var a=worldFromScreen(lb.x,lb.y),b=worldFromScreen(lb.x+lb.w,lb.y+lb.h);lbox={x0:Math.min(a.x,b.x),y0:Math.min(a.y,b.y),x1:Math.max(a.x,b.x),y1:Math.max(a.y,b.y)}}
  if(!ui.wt.spotT0)ui.wt.spotT0=performance.now();var d=themeMs("--ts-duration-slow")||300,k=motionOf("transition")!=="play"?1:Math.max(0,Math.min(1,(performance.now()-ui.wt.spotT0)/d));
  return{id:p.id,dim:D.app.effectPolicy.tour!=="asis"&&firstAnswer("scene.takesWall")!==true,box:wtPlaceBox(p),label:lbox,k:k}});

/* during a tour on the wall the main screen keeps its pointers alone (screen/main.js mainPaint asks; call 113 c): the other places'
   pointers at the screen's edge, dimmed like their markers by the spotlight (.wt-spot), under the balloon's layer */
on("main.pointersOnly",function(){if(wtWall()&&ui.wt&&ui.wt.where==="wall")return true});
/* Tell me more's chip keeps off the told place's name and its marker during a tour on the wall (call 113 e; guide/tell-more.js asks) */
on("tmChip.avoid",function(){if(!wtWall()||!ui.wt||ui.wt.where!=="wall")return;var p=wtPlace();if(!p)return;var out=(WORLD.placed||[]).filter(function(q){return q.id===p.id&&!q.hidden}).map(function(q){return{l:q.x,t:q.y,r:q.x+q.w,b:q.y+q.h}}),
    P=worldToScreen(p.pos.x,p.pos.y),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2;out.push({l:P.x-r,t:P.y-r,r:P.x+r,b:P.y+r});return out});

/* ----- the card and back ----- */
/* ⤢: the balloon into the card at Half, the tour going on there at the same step */
function wtToCard(){if(!wtWall())return;ui.wt.where="card";ui.wt.key="";azWallOff();wsClear();var l=ph.querySelector(".wtour");if(l)l.style.display="none";
  goScreen("main",{stop:"half"});renderPhone(false);if(G.on){stopSpeech();runStep()}}
/* round V1b: a tour in the card moves to the wall at its step (the card's Screen ‖ Wall toggle): the place's tour on the wall, the card closed */
function wtFromCard(){var p=wtPlaceOfCard();if(!p||!G.on||LAB.wall!=="lisbon")return false;if(ui.wt&&ui.wt.where==="card"){wtToWall();return true}
  wtStart(p.id);goScreen("main",{stop:"closed"});renderPhone(false);stopSpeech();runStep();return true}
/* Back to the wall: the balloon again at the current step */
function wtToWall(){if(!ui.wt||ui.wt.where!=="card")return;ui.wt.where="wall";ui.wt.key="";ui.wt.home=null;ui.wt.s=null;ui.wt.hop=true;goScreen("main",{stop:"closed"});renderPhone(false);if(G.on){stopSpeech();runStep()}}
/* the card's Back to the wall during a tour that started on the wall */
/* (round V1b: its Back to the wall button went into the card header's Screen ‖ Wall toggle, card/chrome.js) */
function wtBack(on){var b=ph.querySelector(".wt-back");if(b)b.remove()}
/* round V1d: a tour that started on the wall plays in the card now: every page of the card (a story step opens the story page) offers the
   way back in its head (card/chrome.js cardWhereHtml: the Screen ‖ Wall toggle) */
function wtInCard(){return!!(G.on&&ui.wt&&ui.wt.where==="card")}

/* ----- the rest view: the wall's picture at the place's pose, every overlay still playing on it ----- */
function wtRestOn(why){var w=ui.wt;if(!w||w.rest)return;var p=wtPlace();w.rest=why||"rest";w.pose={yaw:ui.camYaw,pitch:ui.camPitch,roll:ui.camRoll,x:ui.camX,y:ui.camY,z:ui.camZoom};
  ph.classList.add("wt-resting");wtPose(p);w.key="";emit("wt.rest",true)}
function wtRestOff(){var w=ui.wt;if(!w||!w.rest||!cameraOn()&&w.where==="wall"&&!w.ending)return;w.rest=false;w.restBtn=false;ph.classList.remove("wt-resting");var q=w.pose;w.pose=null;
  if(q){ui.camX=q.x;ui.camY=q.y;ui.camZoom=q.z;camTurn(q.yaw,q.pitch,q.roll)}w.key="";w.home=null;w.s=null;emit("wt.rest",false)}
/* the camera at the place's pose: frontal, the place in the middle (the reference photo standing in for the last good frame) */
function wtPose(p){if(!p)return;ui.camYaw=0;ui.camPitch=0;ui.camRoll=0;var g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;
  // the pan is a share of the picture's overflow (world/wall.js camGeom): the place at the middle across, a little above the middle down
  if(sx>0)ui.camX=Math.max(0,Math.min(1,(p.pos.x/D.wall.plane.w*g.dw-g.W/2)/sx));if(sy>0)ui.camY=Math.max(0,Math.min(1,(p.pos.y/D.wall.plane.h*g.dh-g.H*0.42)/sy));
  camTurn(0,0,0);ui.wt.home=null;ui.wt.s=null}
/* the Mini's Rest (Live while resting) during a tour on the wall */
on("dock.miniCtl",function(h,o){if(!wtWall()||!G.on||!cameraOn())return h;var r=!!(ui.wt.rest);return h+dkIB("gd-mc wt-restb"+(o||""),{icon:r?"scan":"frame",aria:TXT(r?"wt_live":"wt_rest"),attrs:' data-wt="'+(r?"live":"rest")+'" aria-pressed="'+r+'"'})});

/* ----- taps ----- */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-wt]");if(!t||!ui.wt)return;var k=t.dataset.wt;
  if(k==="up"){e.stopPropagation();var u=balloonSizeUp(ui.wt.size);if(u==="card")wtToCard();else{ui.wt.size=u;ui.wt.home=null;ui.wt.key=""}feedback("tap");return}
  if(k==="card"){e.stopPropagation();e.preventDefault();feedback("open");wtToCard();return}
  if(k==="back"){e.stopPropagation();e.preventDefault();wtToWall();return}
  if(k==="rest"){e.stopPropagation();e.preventDefault();ui.wt.restBtn=true;wtRestOn("button");renderGuide();return}
  if(k==="live"){e.stopPropagation();e.preventDefault();if(!cameraOn())return;ui.wt.restBtn=false;LAB.lowered=false;wtRestOff();renderGuide();return}
  if(k==="turn"){e.stopPropagation();e.preventDefault();var p=wtPlace();if(p){ui.camYaw=0;ui.camPitch=0;wtPose(p)}return}},true);
/* the end's panel closed (its own close, or a tap on the empty wall): the balloon goes */
on("tap.opened",function(){if(ui.wt&&ui.wt.end)wtEnd()});

/* ----- the end: the balloon becomes What next? ----- */
on("tourEnd.answer",function(st){if(!wtWall()||!G.on)return;ui.wt.end=true;ui.wt.size="panel";ui.wt.key="";wsClear();G.te.poi=svPoi();stopTour();wtKick();return true});

/* ----- the preview bar's Lower the phone (Lab only, developer-only) ----- */
on("ptool.html",function(h){return h+'<button type="button" data-pt="lower" aria-pressed="'+LAB.lowered+'" title="'+TXH("pbar_tip_lower")+'">'+TXH(LAB.lowered?"pbar_lower":"pbar_raise")+'</button>'});
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="lower"]');if(!b)return;e.stopPropagation();e.preventDefault();LAB.lowered=!LAB.lowered;
  b.setAttribute("aria-pressed",LAB.lowered);b.textContent=TXT(LAB.lowered?"pbar_lower":"pbar_raise");emit("phone.moved")},true);

/* ----- the voice registry (services/voice-coverage.js): the look-back lines, for each place a tour plays on in the world ----- */
on("voice.lines",function(R){D.wall.pois.filter(function(p){return p.card&&!p.soon}).forEach(function(p){var nm=wordIn(p.name,R.lang);
  R.add("world/world-tour","The tour on the wall · "+nm+" · look back, left",fmt(R.tx("wt_look_left"),nm));R.add("world/world-tour","The tour on the wall · "+nm+" · look back, right",fmt(R.tx("wt_look_right"),nm))})});

/* ----- the Editor ----- */
var WT_SIZES=[["bead","Bead"],["caption","Caption"],["panel","Panel"]];
var STAGE_NAMES={around:"Around you",through:"Through the wall",out:"Out of the wall",wall:"On the wall",balloon:"In the balloon",full:"Full screen",card:"In the card"};
/* Guide › 7.2 The tour › In the world. Each of this module's parts opens at level 2 (fo's depth, as App › 1.2's wall:theme; without it
   a part never opened at the Editor's level, so Expand all left it closed and empty: test9r, the core run after P10.0) */
edPart("gt:world",function(){return fo("gt:world",'In the world <span class="sub">· where the tour plays, and the balloon\'s size per stage</span>',null,function(){
  return row("Where the tour plays",pseg("D.guide.tourWhere",["wall","card"],["On the wall","In the card"]),"On the wall (the default with the camera on): On tap's Tour plays the place's tour in the world, its tag turning into the tour balloon tied to the place by a string; ⤢ on the balloon opens the card at the same step. In the card: the card opens at Half and the tour plays in it. Story always opens the card; without the camera the tour plays in the card. Unity: WorldTourController, TourBalloon (a world-space panel).")+
    row("While the wall acts",pseg("D.guide.wtSize.wall",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the step plays on the wall (a stage On the wall or more: facts pinned to the place, the wipe on the real wall, a model standing there). Bead: a small disc with the progress ring; a tap goes up one size. The size changes only at a step, between sentences.")+
    row("While the guide tells",pseg("D.guide.wtSize.tell",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the guide tells (the step plays in the balloon). Caption: two lines at most, the line said now lit, the place's picture as the tag look's Playing state says (Marker Config › 2.3).")+
    row("While the step asks",pseg("D.guide.wtSize.ask",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the step asks the visitor (a Request or a Quiz in the balloon). Panel: the block's compact form, at most 60 % of the screen's height (the token --ts-balloon-panel).")+
    /* round V1b: the card on the wall's rows (world/card-wall.js) */
    pipe("gtWorld.rows","")},2)});
/* Marker Config › 2.3: each tag look's Playing state */
edPart("tag:playing",function(){return fo("tag:playing",'Playing <span class="sub">· each tag look as the tour balloon, in a tour on the wall</span>',null,function(){
  return Object.keys(TAP_TAGS).map(function(k){return row(TAP_TAGS[k].name,pseg("D.app.tagPlaying."+k+".pic",["on","off"],["With its picture","Words only"]),"The "+TAP_TAGS[k].name+" look while a tour plays on the wall: the same panel turned into the tour balloon (opaque: the Premium style draws it as paper, Playful as its sticker), its Caption with the place's picture beside the words, or the words only. Its sizes are App › 1.2's tokens.")}).join("")},2)});
/* App › 1.5 Policy › Comfort */
edPart("pol:comfort",function(){return fo("pol:comfort",'Comfort <span class="sub">· a tour on the wall: the dead zone, looking away, lowering the phone</span>',null,function(){
  return row("Dead zone",pslider("D.app.comfort.dead",40,80,5),"The middle share of the screen (each way, %) inside which the tour balloon stays put by its place; once the place leaves it, the balloon slides along the wall on its spring, up to the leash (Places › 3.1).")+
    row("Grace before Away",pslider("D.app.comfort.grace",0.5,3,0.5),"How long (s) the place may be off the screen before the balloon's string lets go and a Bead docks at the screen's edge with an arrow back.")+
    row("Tilt for Lowered",pslider("D.app.comfort.tilt",30,60,5),"How far under the horizon (degrees) the phone tilts, for 1.5 s, before it counts as lowered (the arm resting).")+
    row("Longest phone-up",pslider("D.app.comfort.phoneUp",20,90,5),"The longest time (s) the phone is held up in a tour on the wall; past it a small tip says the phone may come down (the tour goes on live: the rest view comes only when the visitor lowers the phone or taps Rest).")+
    row("Lowering the phone",pseg("D.app.comfort.lower",["rest","pause"],["Rest view","Pause the tour"]),"Rest view (the default): the tour goes on over a still of the wall at the place's pose, every overlay still playing; raising the phone goes back to the live wall. Pause the tour: lowering pauses it, raising resumes it. Unity: RestView (the camera's last good frame, else the reference photo, on a quad posed as the wall).")},2)});
/* Places › 3.1 The wall › The leash (beside the standing spot) */
edPart("wall:leash",function(){var m=+D.wall.leashM||0,s=+D.wall.standM||0;return fo("wall:leash",'The leash <span class="sub">· the standing spot, the spot to watch the show and how far the tour balloon follows the phone</span>',null,function(){
  return row("Standing spot",pslider("D.wall.standM",0.5,6,0.1),"How far from the wall (m) a visitor stands at its safe spot: the leash's angle is turned from here.")+
    /* call 177 c: the spot to watch the show from, among the safe standing spots (further back) */
    row("A spot to watch the show · along the wall",pslider("D.wall.showSpot.x",0,Math.round(D.wall.plane.w),5),"Where along the wall (the wall's units, "+Math.round(routeMetres({x:+D.wall.showSpot.x||0},rtWall())*10)/10+" m from the left end) a visitor stands to watch the show: a safe spot with room to step back. While a tour's finale is the show, the tour ends by it (a soft rule: a Finale stop, a story's order and a jump still win) and On the wall's good-spot guide starts from it. Unity: WallConfigData.showSpot (PROPOSED).")+
    row("A spot to watch the show · from the wall",pslider("D.wall.showSpot.backM",Math.max(1,Math.ceil(s)),12,0.5),"How far back (m) the spot is: further than the standing spot, so most of the show's span fits on the screen.")+
    row("The leash · "+m.toFixed(1)+" m ≈ "+leashAngle(s,m)+"°",pslider("D.wall.leashM",0.2,4,0.1),"How far along the wall (m) the tour balloon follows the phone before its string lets go; the row shows the turn it equals from the standing spot. Its default: about 25° of turn ("+leashFromAngle(s,LEASH_DEG).toFixed(1)+" m from "+s.toFixed(1)+" m), right for a small panel and a long wall alike.")},2)});
/* Detail Card › 4.3 Blocks › each kind: In the world (a kind with a declaration picks its default among its allowed stages) */
on("edCard.html",function(h){if(h.indexOf('data-fo="bd:')<0)return h;var d=document.createElement("div");d.innerHTML=h;
  BLOCK_KINDS.forEach(function(k){var dc=k.stage,r;if(dc){var all=[dc.def].concat(dc.allow||[]);r=row("In the world",pseg("D.card.blockDefs."+k.key+".stage",all,all.map(function(s){return STAGE_NAMES[s]})),"Where this kind plays in a tour on the wall (its code declaration: "+STAGE_NAMES[dc.def]+" by default"+(dc.allow&&dc.allow.length?", also "+dc.allow.map(function(s){return STAGE_NAMES[s]}).join(", "):"")+")."+(dc.needs==="parts"?" It needs the place's named parts on the wall; without them it plays in the balloon.":dc.needs==="model"?" It needs a model standing on the wall (Places › the place › On the wall); without it, one stage quieter.":dc.needs==="tile"?" Its flip card only: a tile of the place (a part whose role is Tile) turns over on its hinge, the fact on its back, and the step's Request says “tap the tile”; with no Tile marked it plays in the balloon's Panel.":"")+" A step may pick another allowed stage (Places › the place › 8 Guide script).")}
    else r=rowRo("In the world","In the balloon (the Caption)","Every kind without a world stage of its own plays in the balloon's Caption in a tour on the wall (call 106 d: a few kinds at a time).");
    addRows(d,"bd:"+k.key,r)});return d.innerHTML});
/* Places › 3.3.8 Guide script: each step's Where (a passive line from its kind, the step's own pick beside the gesture's) */
on("gstep.first",function(h,st,j){var p=wtPlaceOfCard(),s=p?wtStageOf(st,p):null,kind=wtKindOf(st),decl=wtKindDecl(kind,st),line=s?STAGE_NAMES[s.stage]+" · "+(s.from==="step"?"the step's pick":s.from==="kind"?"from its kind":"every kind's default")+(s.fell?" (no "+(decl&&decl.needs==="parts"?"parts marked":decl&&decl.needs==="tile"?"Tile marked":"model on the wall")+": shown "+STAGE_NAMES[s.stage].toLowerCase()+")":""):"";
  var body='<span class="note wt-where">'+esc(line)+'</span>';
  if(decl)body=psel(expStepPath(j)+".where",[["","From its kind"]].concat([decl.def].concat(decl.allow).map(function(x){return[x,STAGE_NAMES[x]]})))+body;
  return h+row("Where",body,"Where the step plays in a tour on the wall: from its kind (Detail Card › 4.3 › the kind › In the world) unless the step picks another stage the kind allows. A stage that needs a part the place lacks falls one stage quieter, and the line says so.")});
/* the wall's place the open card's point stands on (world/places.js pointPlace: the Ribeira Palace for its card), else the first that carries the card */
function wtPlaceOfCard(){var pt=ui.m&&ui.m.poi||"painting";return pointPlace(pt)||D.wall.pois.filter(function(p){return p.card===pt})[0]||null}
/* the rows' demos, each on the wall */
function wtDemoTour(at,set){if(G.on)stopTour();wtEnd();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});LAB.lowered=false;renderPhone(false);if(set)set();
  // round P10.9 (test12j [matrix]): the camera faces the place first, so on the long wall the balloon and its row's ring are in view
  var p=wtPlaceOfCard();if(!p)return;tapOpen(p.id);ui.wt=null;doAction("tour",p.card,"tap",p.id);if(ui.wt)wtPose(p);if(at){var j=D.tour.guideSteps.findIndex(function(s){return s.id===at});if(j>0){G.i=j;stopSpeech();runStep()}}}
rowDemos(function(key){
  if(key==="D.guide.tourWhere")return{wall:true,wait:0,act:function(){wtDemoTour("g1")},ring:".wt-ball|.gdock"};
  var m=/^D\.guide\.wtSize\.(wall|tell|ask)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour({wall:"g1",tell:"g3",ask:"g9"}[m[1]])},ring:".wt-ball"};
  m=/^D\.app\.tagPlaying\.(tag_comp_\d)\.pic$/.exec(key);if(m)return{wall:true,wait:0,act:function(){LAB.wtTagDemo=m[1];wtDemoTour("g3");setTimeout(function(){LAB.wtTagDemo=null},6000)},ring:".wt-ball"};
  m=/^D\.app\.comfort\.(dead|grace|tilt|phoneUp|lower)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour("g3",function(){});var k=m[1];
    if(k==="phoneUp")setTimeout(function(){wtTip()},900);else if(k==="tilt"||k==="lower")setTimeout(function(){LAB.lowered=true},900);else setTimeout(function(){camTurn(k==="dead"?14:40,0,0)},900)},ring:k2ring(m[1])};
  m=/^D\.wall\.(standM|leashM)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour("g3");setTimeout(function(){camTurn(16,0,0)},900)},ring:".wtour"};
  m=/^D\.card\.blockDefs\.(\w+)\.stage$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour({quick_facts:"g1",before_after:"g6",model_3d:"g0",inline:"g2"}[m[1]]||"g1")},ring:function(){var t=typeof wsTold==="function"&&wsTold(),q=t&&t.getBoundingClientRect(),P=ph.getBoundingClientRect();return q&&q.width>0&&q.height>0&&q.bottom>P.top&&q.top<P.bottom&&q.right>P.left&&q.left<P.right?".wt-stage .wt-cmp|.wt-stage .wt-fact|.wt-stage .wt-flip|[data-m3dwall]":".wt-ball"}};
  m=/^(?:D\.tour\.guideSteps|ui\.fullSteps)\.(\d+)\.where$/.exec(key);if(m){var st=(ui.fullSteps||D.tour.guideSteps)[+m[1]];return st?{wall:true,wait:0,act:function(){wtDemoTour(st.id)},ring:function(){var t=typeof wsTold==="function"&&wsTold(),q=t&&t.getBoundingClientRect(),P=ph.getBoundingClientRect();return q&&q.width>0&&q.height>0&&q.bottom>P.top&&q.top<P.bottom&&q.right>P.left&&q.left<P.right?".wt-stage .wt-cmp|.wt-stage .wt-fact|.wt-stage .wt-flip|[data-m3dwall]":".wt-ball"}}:null}});
/* the self-test (editor/selftest.js): the tour on the wall as planned for the open card's place: where On tap's Tour plays, and each
   step's and each block's stage with the balloon's size; Where the tour plays, the sizes and 4.3's In the world change it */
on("modelSig.sig",function(h){if(!sigWant(/^@D\.(guide\.(tourWhere|wtSize\.)|card\.blockDefs\.\w+\.stage$)/))return h;var p=wtPlaceOfCard();if(!p)return h;
  var sts=D.tour.guideSteps.concat((D.poi.card||[]).map(function(b){return{ref:"b:"+b.id}}));
  return h+"#wt:"+wtCan(p.id)+":"+JSON.stringify(sts.map(function(st){var s=wtStageOf(st,p);return[s.stage,s.fell,balloonSizeFor(s.stage,wtAsks(st),D.guide.wtSize)]}))});
function k2ring(k){return k==="phoneUp"?".wt-tip|.wtour":k==="tilt"||k==="lower"?".wtour":".wt-dock|.wt-ball"}
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("tour.lookback",{cls:"notice",priority:12,pace:"own",name:"Look back at the wall; You can lower the phone (45 s)",node:"1.5",unity:"WorldTourComfortRule"});
