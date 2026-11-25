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
   - Azu hops from the guide's button onto a ledge by the place (the region's foot, outside its box, never under 64 pt) and points at the
     told part (mascot/walk.js's wall host, the director's point and look-at); Reduce Motion: he appears; Mascot Off: the Bead only.
   - The end: the balloon becomes the What next? panel (guide/tour-end.js's sections in the Panel size).
   Without the camera (Explore's Tours, On tap from the wall's photo) the whole tour plays on the rest view of the wall's photo
   (wall.picture: screen/explore.js wallPictureOn), the card one tap away as ever. */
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
function wtStart(placeId){ui.wt={on:true,where:"wall",place:placeId,fresh:true,size:"caption",up:0,i:-1,stage:null,look:{state:"in_view",off:0,low:0},
  rest:false,restBtn:false,held:false,s:null,home:null,t:0,phoneUp:0,end:false,key:"",hop:true,pose:null};ph.classList.add("wt-on");
  // no camera: the whole tour plays on the rest view of the wall's photo
  if(!cameraOn()){ui.wt.restBtn=true;wtRestOn("no camera")}emit("wt.started",placeId);wtKick()}
function wtEnd(){if(!ui.wt)return;ui.wt.ending=true;wtRestOff();ui.wt=null;ph.classList.remove("wt-on","wt-resting");azWallOff();var l=ph.querySelector(".wtour");if(l)l.remove();wtBack(false);wsClear();
  if(!cameraOn()&&ui.view==="main"&&ui.stop==="closed"){goScreen("explore",{stop:"closed"});renderPhone(false)}worldKick()}
function wtKick(){if(!WT.raf)WT.raf=requestAnimationFrame(wtFrame)}
on("tour.stage",function(place,id){var p=wtPlaceFor(place,id);return wtCan(p)?p:undefined});
on("tour.toWall",function(place){wtStart(place)});
/* without the camera the wall's photo shows while a tour plays on it (its rest view) */
on("wall.picture",function(){return ui.wt&&ui.wt.where==="wall"&&!ui.wt.end?true:undefined});
/* (asked from startTour.before on, before G.on: a tour on the wall is one with ui.wt in its wall stage) */
on("tour.onWall",function(){return wtWall()&&!ui.wt.end?true:undefined});
on("startTour.before",function(){if(ui.wt&&!ui.wt.fresh)wtEnd();else if(ui.wt)ui.wt.fresh=false});
on("stopTour.after",function(){if(ui.wt&&!ui.wt.end)wtEnd()});

/* ----- the step: its stage, the balloon's size, the stage on the wall ----- */
/* the kind a step tells: a block's kind, a story row's medium (a Before / After slot, a 3D model) or the story, the hero's header */
function wtKindOf(st){if(!st)return"";if(st.ref==="hero")return"header";var id=String(st.ref||"").slice(2);
  if(/^b:/.test(st.ref)){var b=byId(D.poi.card||[],id);return b?b.kind:""}
  var r=byId(D.poi.story||[],id),sl=r&&r.slots||[];if(sl.some(function(s){return s&&s.before}))return"before_after";if(sl.some(function(s){return s&&s.model}))return"model_3d";return"story"}
/* a kind's declaration (src/blocks/registry.js `stage`), its default the author's pick (Detail Card › 4.3 › the kind › In the world) */
function wtKindDecl(kind){var k=BLOCK_KIND[kind],d=k&&k.stage;if(!d)return null;var own=(D.card.blockDefs[kind]||{}).stage,all=[d.def].concat(d.allow||[]);
  var def=own&&all.indexOf(own)>=0?own:d.def;return{def:def,allow:all.filter(function(s){return s!==def}),needs:d.needs||""}}
/* the place has what a stage needs: Quick facts' named parts, a model standing on the wall */
function wtHas(p,decl){return function(s){if(!decl||s!==decl.def||!decl.needs)return true;if(decl.needs==="parts")return!!((p.world.parts||[]).length);if(decl.needs==="model")return!!modelWallOf(p.id);return true}}
/* the step's stage now (the step's Where, its kind's, the balloon; the limits) */
function wtStageOf(st,p){var kind=wtKindOf(st),decl=wtKindDecl(kind);return Object.assign({kind:kind,decl:decl},tourStageResolve(st&&st.where||"",decl,wtHas(p,decl),motionOf("travel")!=="play"))}
/* a step asks the visitor */
function wtAsks(st){return!!st&&(st.kind==="request"||st.kind==="quiz")}
on("runStep.after",function(){if(!wtWall()||!G.on)return;var st=D.tour.guideSteps[G.i],p=wtPlace();if(!st||!p)return;
  ui.wt.i=G.i;ui.wt.stage=wtStageOf(st,p);ui.wt.up=0;ui.wt.held=false;ui.wt.size=st.act==="end"?"panel":balloonSizeFor(ui.wt.stage.stage,wtAsks(st),D.guide.wtSize);ui.wt.home=null;
  if(ui.wt.phoneUp>=(+D.app.comfort.phoneUp||45)&&ui.wt.look.state!=="lowered"){ui.wt.phoneUp=0;wtRestOn("phone-up")}
  wsShow(st,ui.wt.stage,p);wtPoint();wtKick()});
/* Azu points at the told part (the stage's element, else the balloon) through the director */
function wtPoint(){if(guideSetting("mascot")===false)return;var t=wsTold()||ph.querySelector(".wt-ball");if(!t)return;var r=phRect(t);
  G.azLookAt={x:r.l+r.w/2,y:r.t+r.h/2,key:"wt:"+G.i,at:performance.now()};gesturePlay("point",{why:"the told part on the wall"})}
/* the step's element on the wall: its stage's (the wipe, the pinned facts) or the balloon's Panel (the flip card, the quiz) */
on("stepEl.answer",function(st){if(!wtWall()||!G.on||ui.wt.end)return;var s=wsElOf(st);if(s)return s;var b=ph.querySelector('.wt-ball [data-wtstep="'+st.id+'"]');return b||undefined});
/* a step that needs the wall holds at its line's end while the place is away; the return goes on */
on("tourStep.hold",function(st){if(!wtWall()||!ui.wt.stage||!lookAwayWaits(ui.wt.look.state,ui.wt.stage.stage))return;ui.wt.held=true;G.waiting=true;wtDraw(true);return true});

/* ----- the frame: the look-away rule, the spring, the drawing ----- */
function wtFrame(now){WT.raf=0;if(!ui.wt)return;var p=wtPlace();if(!p){wtEnd();return}
  var onWall=ui.wt.where==="wall"&&ui.view==="main"&&ui.stop==="closed"&&worldOn();
  ph.classList.toggle("wt-on",onWall);
  if(onWall){wtUpdate(now,p);wtDraw(false)}else{var l=ph.querySelector(".wtour");if(l)l.style.display="none";azWallOff();ui.wt.t=0;ui.wt.hop=true}
  wtBack(G.on&&ui.wt.where==="card");
  WT.raf=requestAnimationFrame(wtFrame)}
function wtUpdate(now,p){var w=ui.wt,dt=w.t?Math.min(0.5,(now-w.t)/1000):0,c=D.app.comfort,W=ph.offsetWidth,H=ph.offsetHeight;w.t=now;
  var P=worldToScreen(p.pos.x,p.pos.y),on=!P.behind&&P.x>=0&&P.x<=W&&P.y>=0&&P.y<=H,dead=on&&inDeadZone(P.x,P.y,W,H,(+c.dead||60)/100),
    look=worldFromScreen(W/2,H/2),Lu=wtLeashU(),reach=Math.hypot(look.x-p.pos.x,look.y-p.pos.y)/Lu,was=w.look.state;
  w.look=lookAwayStep(w.look,{dt:dt,dead:dead,leash:reach<=1,onScreen:on,tracking:true,tilt:LAB.lowered?(+c.tilt||45)+20:0,rest:w.restBtn},{grace:+c.grace||1,tilt:+c.tilt||45});
  var st=w.look.state;if(st!==was)wtLookChanged(was,st);
  if(!w.home)w.home=wtHomeSolve(p);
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
function wtHomeSolve(p){var P=worldToScreen(p.pos.x,p.pos.y),sz=wtBoxSize(ui.wt.size),W=ph.offsetWidth,H=ph.offsetHeight,g=camGeom(),k=g.dw/D.wall.plane.w,
    obs=[{x:P.x,y:P.y,r:28,id:"mk"}].concat((WORLD.placed||[]).filter(function(q){return!q.hidden&&!q.off}).map(function(q){return{box:{x:q.x,y:q.y,w:q.w,h:q.h},id:"lb:"+q.id}})).concat(modelWallBoxes().filter(function(m){return m.id==="m3d:"+p.id}).map(function(m){var a=worldToScreen(m.box.x,m.box.y),b=worldToScreen(m.box.x+m.box.w,m.box.y+m.box.h);return{box:{x:a.x,y:a.y,w:b.x-a.x,h:b.y-a.y},id:m.id}})),
    B={x0:16,y0:wtTopBand(),x1:W-16,y1:H-wtFootBand()},o=Object.assign({},D.wall.displacement,{enabled:true,displacement_algorithm:"candidate_position",max_displacement_px:W});
  var r=labelsPlace([{id:"wtb",w:sz.w,h:sz.h,x:P.x+40,y:P.y-sz.h/2,ax:P.x,ay:P.y,r:40,pri:0}],obs,B,o,1)[0]||{x:P.x+40,y:P.y-sz.h/2};
  ui.wt.side=r.x+sz.w/2<P.x?"left":"right";
  return worldFromScreen(r.x+sz.w/2,r.y+sz.h/2)}
/* the balloon's box (px, the pt the tokens give) per size */
function wtBoxSize(size){var bead=parseFloat(themeVar("--ts-balloon-bead"))||48,cw=parseFloat(themeVar("--ts-balloon-caption"))||260;
  if(size==="bead")return{w:bead,h:bead};if(size==="caption")return{w:cw,h:96};return{w:cw,h:Math.round(ph.offsetHeight*(parseFloat(themeVar("--ts-balloon-panel"))||60)/100)}}
/* the band the balloon keeps to: under the main screen's search, over the dock */
function wtTopBand(){var t=ph.querySelector(".mainc .mn-top");return t&&t.getClientRects().length?Math.round(t.getBoundingClientRect().bottom-ph.getBoundingClientRect().top)+8:16}
function wtFootBand(){var d=ph.querySelector(".gdock");if(!d||!d.getClientRects().length)return 24;return Math.round(ph.getBoundingClientRect().bottom-d.getBoundingClientRect().top)+12}

/* ----- the drawing ----- */
function wtLayer(){var l=ph.querySelector(".wtour");if(!l){l=document.createElement("div");l.className="wtour";l.innerHTML='<svg class="wt-string" aria-hidden="true"><path/></svg><div class="wt-stage"></div><div class="wt-slot"></div><div class="wt-restchip">'+compHtml("badge",{text:TXT("wt_resting"),tag:true})+'</div>';
  var w=document.getElementById("wall");ph.insertBefore(l,w?w.nextSibling:null)}l.style.display="";return l}
/* the place's tag look now (its kind; a demo may show another look's Playing state) */
function wtTag(p){var k=LAB.wtTagDemo||tapLookOf(p).o.tag||"tag_comp_5";return{key:k,tag:TAP_TAGS[k]||TAP_TAGS.tag_comp_5}}
function wtDraw(force){var w=ui.wt,p=wtPlace();if(!w||!p)return;var l=wtLayer(),st=w.look.state,size=w.end?"panel":w.size,tied=lookAwayTied(st)||st==="lowered",
    lines=wtWordsInBalloon()?dkWordK(G.tpText||"")+"|"+(G.tpText||"").length:"",key=[size,w.i,w.end,tied,lines,w.held,D.guide.tourWords,wtTag(p).key].join("|");
  if(force||key!==w.key){w.key=key;l.querySelector(".wt-slot").innerHTML=tied?wtBallHtml(p,size):wtDockHtml(p);
    // only one of the balloon and the teleprompter carries the words: a change of who (text L, the words' row) redraws the strip at once
    var wb=wtWordsInBalloon();if(w.wb!==wb){w.wb=wb;teleDraw()}}
  ph.classList.toggle("wt-ba",!!w.stage&&w.stage.kind==="before_after"&&w.stage.stage==="wall");
  var W=ph.offsetWidth,H=ph.offsetHeight,P=worldToScreen(p.pos.x,p.pos.y),path=l.querySelector(".wt-string path"),svg=l.querySelector(".wt-string");
  svg.setAttribute("viewBox","0 0 "+W+" "+H);
  if(tied){var b=l.querySelector(".wt-ball");if(!b)return;var A=worldToScreen(w.s.x,w.s.y),bw=b.offsetWidth,bh=b.offsetHeight,x=Math.max(12,Math.min(W-12-bw,A.x-bw/2)),y=Math.max(wtTopBand(),Math.min(H-wtFootBand()-bh,A.y-bh/2));
    b.style.left=x.toFixed(1)+"px";b.style.top=y.toFixed(1)+"px";if(w.fade&&performance.now()-w.fade<40)b.classList.add("wt-fadein");
    // the string: from the place's box (its region, a model standing there) to the balloon's nearest edge point
    var pb=wtPlaceBox(p),q0=worldToScreen(pb.x0,pb.y0),q1=worldToScreen(pb.x1,pb.y1),cx=x+bw/2,cy=y+bh/2,O={x:Math.max(Math.min(q0.x,q1.x),Math.min(Math.max(q0.x,q1.x),cx)),y:Math.max(Math.min(q0.y,q1.y),Math.min(Math.max(q0.y,q1.y),cy))};
    if(O.x>Math.min(q0.x,q1.x)&&O.x<Math.max(q0.x,q1.x)&&O.y>Math.min(q0.y,q1.y)&&O.y<Math.max(q0.y,q1.y))O=P;
    var E={x:Math.max(x,Math.min(x+bw,O.x)),y:Math.max(y,Math.min(y+bh,O.y))},home=worldToScreen(w.home.x,w.home.y),Lpx=Math.max(1,wtLeashU()*camGeom().dw/D.wall.plane.w),
      sg=stringShape(O,E,Math.hypot(A.x-home.x,A.y-home.y)/Lpx,parseFloat(themeVar("--ts-balloon-string"))||2);
    path.setAttribute("d","M"+sg.pts.map(function(q){return q.x.toFixed(1)+" "+q.y.toFixed(1)}).join(" L"));path.style.strokeWidth=sg.width.toFixed(2)+"px";path.style.display=P.behind?"none":"";
    l.dataset.stretch=Math.max(0,Math.min(1,Math.hypot(A.x-home.x,A.y-home.y)/Lpx)).toFixed(2)}
  else{path.style.display="none";wtDockPlace(l.querySelector(".wt-dock"),P,W,H)}
  l.dataset.state=st;l.dataset.size=size;
  wsPlace(p,l);wtAzu(p,P,st)}
/* the balloon's markup per size: the tag's panel in its Playing state */
function wtBallHtml(p,size){var T=wtTag(p),kind=T.tag.kind,st=D.tour.guideSteps[G.i],n=D.tour.guideSteps.length,pic=(D.app.tagPlaying[T.key]||{}).pic!=="off",
    card=compHtml("iconButton",{icon:"expand",size:"s",aria:TXT("wt_card"),attrs:' data-wt="card"',hook:"wt-cardb"}),body="";
  if(ui.wt.end)body='<div class="wt-end">'+tePanelHtml(svPoi())+'</div>';
  else if(size==="bead"){var f=n?(G.i+1)/n:0;body='<span class="wt-bead" data-wt="up">'+(guideSetting("mascot")!==false?mascotStill():uiIcon("tour"))+
    '<svg class="wt-ring" viewBox="0 0 52 52" aria-hidden="true"><circle cx="26" cy="26" r="23" class="tr"/><circle cx="26" cy="26" r="23" class="pg" style="stroke-dashoffset:'+(144.5*(1-f)).toFixed(1)+'"/></svg></span>'}
  else if(size==="caption")body=(pic?'<span class="tap-pic wt-pic" style="'+tapPicture(p)+'"></span>':"")+'<span class="wt-words" data-wt="up">'+wtCaptionHtml(st)+'</span>'+card;
  else body='<div class="wt-panelin" data-wtstep="'+(st?st.id:"")+'">'+wtPanelHtml(st)+'</div>'+card;
  return'<div class="tap-tag tap-tag--'+kind+' tap-tag--playing wt-ball wt-ball--'+size+(ui.wt.end?" wt-ball--end":"")+'" role="group" aria-label="'+esc(L(p.name))+'">'+compHtml("panel",{kind:"solid",bare:true,hook:"tap-tagp wt-ballp",html:body})+'</div>'}
/* the Caption: the words (two lines, the line said now lit), else the step's title; a card-only kind adds More in the card */
function wtCaptionHtml(st){var h="";if(wtWordsInBalloon()&&G.tpText){var t=G.tpText,Pl=tpLines(t),k=dkWordK(t),i=tpLineOf(Pl.ls,Math.max(0,k)),ln=function(x,c){var l=Pl.ls[x];return l?'<p class="wt-l '+c+'">'+tpWords(Pl,l.a,l.b,k)+'</p>':""};
    h=ln(i,"wt-now")}
  else h='<b class="wt-l wt-title">'+esc(st?stepTitle(st):"")+'</b>';
  var s=ui.wt.stage;if(s&&s.stage==="card")h+=compHtml("chip",{label:TXT("wt_more"),attrs:' data-wt="card"'});return h+wsBalloonExtra()}
/* the Panel: the step's block in its compact form (the card's own drawing, held to 60 % of the screen), else the Caption */
function wtPanelHtml(st){var b=st&&/^b:/.test(st.ref)?byId(D.poi.card||[],st.ref.slice(2)):null;if(b){try{return'<div class="wt-blk">'+blockPreviewHtml(b)+'</div>'}catch(e){}}return wtCaptionHtml(st)}
/* the docked Bead with its arrow at the screen's edge on the place's side */
function wtDockHtml(p){var nm=L(p.name),side=ui.wt.side==="left"?"right":"left",ln=ui.wt.held?'<span class="wt-dockln">'+esc(fmt(TXT(wtDockSide()==="left"?"wt_look_left":"wt_look_right"),nm))+'</span>':"";
  return'<button type="button" class="wt-dock" data-wt="turn" aria-label="'+esc(fmt(TXT("wt_away"),nm))+'">'+compHtml("panel",{kind:"solid",bare:true,hook:"wt-dockp",html:'<span class="wt-bead">'+(guideSetting("mascot")!==false?mascotStill():uiIcon("tour"))+'</span><i class="wt-arrow" aria-hidden="true">'+uiIcon("chev")+'</i>'})+ln+'</button>'}
function wtDockSide(){var p=wtPlace();if(!p)return"left";var P=worldToScreen(p.pos.x,p.pos.y);return P.x<ph.offsetWidth/2?"left":"right"}
/* the dock point: the screen's edge on the line from the centre to the place, inset; it shrinks as the place nears (MRTK's
   DirectionalIndicator), the arrow turned to the place */
function wtDockPlace(d,P,W,H){if(!d)return;var cx=W/2,cy=H/2,dx=P.x-cx,dy=P.y-cy,top=wtTopBand()+28,bot=H-wtFootBand()-96,m=48,tx=dx?((dx>0?W-m:m)-cx)/dx:Infinity,ty=dy?((dy>0?bot:top)-cy)/dy:Infinity,t=Math.min(Math.abs(tx),Math.abs(ty));
  if(!isFinite(t))t=0;var x=cx+dx*t,y=cy+dy*t,far=Math.hypot(Math.max(0,-P.x,P.x-W),Math.max(0,-P.y,P.y-H)),k=0.75+0.25*Math.min(1,far/W);
  d.style.left=x.toFixed(1)+"px";d.style.top=y.toFixed(1)+"px";d.style.setProperty("--wtk",k.toFixed(3));d.style.setProperty("--wta",(Math.atan2(dy,dx)*180/Math.PI).toFixed(1)+"deg");d.dataset.k=k.toFixed(2);ui.wt.dockAt={x:x,y:y}}
/* Azu: on the ledge by the place while the string holds (a hop from the guide's button the first time), at the edge when away; Mascot
   Off: none (the Bead only); never under 64 pt, never inside the place's box */
function wtAzu(p,P,st){if(guideSetting("mascot")===false||ui.wt.end){azWallOff();return}var W=ph.offsetWidth,H=ph.offsetHeight,g=camGeom(),k=g.dw/D.wall.plane.w,size=Math.max(64,Math.min(96,30*D.wall.plane.pxcm*k*0.5)),to;
  if(lookAwayTied(st)||st==="lowered"){var bx=wtPlaceBox(p),a=worldToScreen(bx.x0,bx.y1),b=worldToScreen(bx.x1,bx.y1),left=ui.wt.side!=="left";
    to={x:left?Math.min(a.x,b.x)-size*0.45:Math.max(a.x,b.x)+size*0.45,y:Math.max(a.y,b.y)}}
  // away: the edge lean on the place's side, under the docked Bead (never on it), its share in view the edge record's
  else{var sd=wtDockSide(),e=azEdgeNow(),iv=e&&e.in_view?+e.in_view:0.6,da=ui.wt.dockAt||{y:P.y};to={x:sd==="left"?size*(iv-0.5):W-size*(iv-0.5),y:da.y+size+28}}
  to.y=Math.max(wtTopBand()+size,Math.min(H-wtFootBand(),to.y));var hop=ui.wt.hop;ui.wt.hop=false;azWallStand(to,size,hop);ui.wt.azu={x:to.x,y:to.y,size:size};
  G.azLookAt={x:P.x,y:P.y,key:"wt:place",at:performance.now()}}
/* the place's box on the wall (units): its shapes, its point's touch target, and a model standing there */
function wtPlaceBox(p){var b=placeBox(p),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2*D.wall.plane.w/camGeom().dw,o={x0:Math.min(b.x0,p.pos.x-r),y0:Math.min(b.y0,p.pos.y-r),x1:Math.max(b.x1,p.pos.x+r),y1:Math.max(b.y1,p.pos.y+r)};
  modelWallBoxes().filter(function(m){return m.id==="m3d:"+p.id}).forEach(function(m){o.x0=Math.min(o.x0,m.box.x);o.y0=Math.min(o.y0,m.box.y);o.x1=Math.max(o.x1,m.box.x+m.box.w)});return o}

/* ----- the card and back ----- */
/* ⤢: the balloon into the card at Half, the tour going on there at the same step */
function wtToCard(){if(!wtWall())return;ui.wt.where="card";ui.wt.key="";azWallOff();wsClear();var l=ph.querySelector(".wtour");if(l)l.style.display="none";
  goScreen("main",{stop:"half"});renderPhone(false);if(G.on){stopSpeech();runStep()}}
/* Back to the wall: the balloon again at the current step */
function wtToWall(){if(!ui.wt||ui.wt.where!=="card")return;ui.wt.where="wall";ui.wt.key="";ui.wt.home=null;ui.wt.s=null;ui.wt.hop=true;goScreen("main",{stop:"closed"});renderPhone(false);if(G.on){stopSpeech();runStep()}}
/* the card's Back to the wall during a tour that started on the wall */
function wtBack(on){var b=ph.querySelector(".wt-back");on=on&&(ui.view!=="main"||ui.stop!=="closed");if(!on){if(b)b.remove();return}
  if(!b){b=document.createElement("div");b.className="wt-back";b.innerHTML=compHtml("button",{label:TXT("wt_back"),icon:"back",kind:"tonal",attrs:' data-wt="back"'});ph.appendChild(b)}}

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

/* ----- the Editor ----- */
var WT_SIZES=[["bead","Bead"],["caption","Caption"],["panel","Panel"]];
var STAGE_NAMES={around:"Around you",through:"Through the wall",out:"Out of the wall",wall:"On the wall",balloon:"In the balloon",full:"Full screen",card:"In the card"};
/* Guide › 7.2 The tour › In the world */
edPart("gt:world",function(){return fo("gt:world",'In the world <span class="sub">· where the tour plays, and the balloon\'s size per stage</span>',null,function(){
  return row("Where the tour plays",pseg("D.guide.tourWhere",["wall","card"],["On the wall","In the card"]),"On the wall (the default with the camera on): On tap's Tour plays the place's tour in the world, its tag turning into the tour balloon tied to the place by a string; ⤢ on the balloon opens the card at the same step. In the card: the card opens at Half and the tour plays in it. Story always opens the card; without the camera the tour plays in the card. Unity: WorldTourController, TourBalloon (a world-space panel).")+
    row("While the wall acts",pseg("D.guide.wtSize.wall",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the step plays on the wall (a stage On the wall or more: facts pinned to the place, the wipe on the real wall, a model standing there). Bead: a small disc with the progress ring; a tap goes up one size. The size changes only at a step, between sentences.")+
    row("While the guide tells",pseg("D.guide.wtSize.tell",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the guide tells (the step plays in the balloon). Caption: two lines at most, the line said now lit, the place's picture as the tag look's Playing state says (Marker Config › 2.3).")+
    row("While the step asks",pseg("D.guide.wtSize.ask",WT_SIZES.map(function(x){return x[0]}),WT_SIZES.map(function(x){return x[1]})),"The balloon's size while the step asks the visitor (a Request or a Quiz in the balloon). Panel: the block's compact form, at most 60 % of the screen's height (the token --ts-balloon-panel).")})});
/* Marker Config › 2.3: each tag look's Playing state */
edPart("tag:playing",function(){return fo("tag:playing",'Playing <span class="sub">· each tag look as the tour balloon, in a tour on the wall</span>',null,function(){
  return Object.keys(TAP_TAGS).map(function(k){return row(TAP_TAGS[k].name,pseg("D.app.tagPlaying."+k+".pic",["on","off"],["With its picture","Words only"]),"The "+TAP_TAGS[k].name+" look while a tour plays on the wall: the same panel turned into the tour balloon (opaque: the Premium style draws it as paper, Playful as its sticker), its Caption with the place's picture beside the words, or the words only. Its sizes are App › 1.2's tokens.")}).join("")})});
/* App › 1.5 Policy › Comfort */
edPart("pol:comfort",function(){return fo("pol:comfort",'Comfort <span class="sub">· a tour on the wall: the dead zone, looking away, lowering the phone</span>',null,function(){
  return row("Dead zone",pslider("D.app.comfort.dead",40,80,5),"The middle share of the screen (each way, %) inside which the tour balloon stays put by its place; once the place leaves it, the balloon slides along the wall on its spring, up to the leash (Places › 3.1).")+
    row("Grace before Away",pslider("D.app.comfort.grace",0.5,3,0.5),"How long (s) the place may be off the screen before the balloon's string lets go and a Bead docks at the screen's edge with an arrow back.")+
    row("Tilt for Lowered",pslider("D.app.comfort.tilt",30,60,5),"How far under the horizon (degrees) the phone tilts, for 1.5 s, before it counts as lowered (the arm resting).")+
    row("Longest phone-up",pslider("D.app.comfort.phoneUp",20,90,5),"The longest time (s) the phone is held up in a tour on the wall; past it the next step plays in the rest view, unless the visitor lifts it again.")+
    row("Lowering the phone",pseg("D.app.comfort.lower",["rest","pause"],["Rest view","Pause the tour"]),"Rest view (the default): the tour goes on over a still of the wall at the place's pose, every overlay still playing; raising the phone goes back to the live wall. Pause the tour: lowering pauses it, raising resumes it. Unity: RestView (the camera's last good frame, else the reference photo, on a quad posed as the wall).")})});
/* Places › 3.1 The wall › The leash (beside the standing spot) */
edPart("wall:leash",function(){var m=+D.wall.leashM||0,s=+D.wall.standM||0;return fo("wall:leash",'The leash <span class="sub">· the standing spot and how far the tour balloon follows the phone</span>',null,function(){
  return row("Standing spot",pslider("D.wall.standM",0.5,6,0.1),"How far from the wall (m) a visitor stands at its safe spot: the leash's angle is turned from here.")+
    row("The leash · "+m.toFixed(1)+" m ≈ "+leashAngle(s,m)+"°",pslider("D.wall.leashM",0.2,4,0.1),"How far along the wall (m) the tour balloon follows the phone before its string lets go; the row shows the turn it equals from the standing spot. Its default: about 25° of turn ("+leashFromAngle(s,LEASH_DEG).toFixed(1)+" m from "+s.toFixed(1)+" m), right for a small panel and a long wall alike.")})});
/* Detail Card › 4.3 Blocks › each kind: In the world (a kind with a declaration picks its default among its allowed stages) */
on("edCard.html",function(h){if(h.indexOf('data-fo="bd:')<0)return h;var d=document.createElement("div");d.innerHTML=h;
  BLOCK_KINDS.forEach(function(k){var dc=k.stage,r;if(dc){var all=[dc.def].concat(dc.allow||[]);r=row("In the world",pseg("D.card.blockDefs."+k.key+".stage",all,all.map(function(s){return STAGE_NAMES[s]})),"Where this kind plays in a tour on the wall (its code declaration: "+STAGE_NAMES[dc.def]+" by default"+(dc.allow&&dc.allow.length?", also "+dc.allow.map(function(s){return STAGE_NAMES[s]}).join(", "):"")+")."+(dc.needs==="parts"?" It needs the place's named parts on the wall; without them it plays in the balloon.":dc.needs==="model"?" It needs a model standing on the wall (Places › the place › On the wall); without it, one stage quieter.":"")+" A step may pick another allowed stage (Places › the place › 8 Guide script).")}
    else r=rowRo("In the world","In the balloon (the Caption)","Every kind without a world stage of its own plays in the balloon's Caption in a tour on the wall (call 106 d: a few kinds at a time).");
    addRows(d,"bd:"+k.key,r)});return d.innerHTML});
/* Places › 3.3.8 Guide script: each step's Where (a passive line from its kind, the step's own pick beside the gesture's) */
on("gstep.first",function(h,st,j){var p=wtPlaceOfCard(),s=p?wtStageOf(st,p):null,kind=wtKindOf(st),decl=wtKindDecl(kind),line=s?STAGE_NAMES[s.stage]+" · "+(s.from==="step"?"the step's pick":s.from==="kind"?"from its kind":"every kind's default")+(s.fell?" (no "+(decl&&decl.needs==="parts"?"parts marked":"model on the wall")+": shown "+STAGE_NAMES[s.stage].toLowerCase()+")":""):"";
  var body='<span class="note wt-where">'+esc(line)+'</span>';
  if(decl)body=psel(expStepPath(j)+".where",[["","From its kind"]].concat([decl.def].concat(decl.allow).map(function(x){return[x,STAGE_NAMES[x]]})))+body;
  return h+row("Where",body,"Where the step plays in a tour on the wall: from its kind (Detail Card › 4.3 › the kind › In the world) unless the step picks another stage the kind allows. A stage that needs a part the place lacks falls one stage quieter, and the line says so.")});
function wtPlaceOfCard(){var pt=ui.m&&ui.m.poi||"painting";return D.wall.pois.filter(function(p){return p.card===pt})[0]||null}
/* the rows' demos, each on the wall */
function wtDemoTour(at,set){if(G.on)stopTour();wtEnd();if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});LAB.lowered=false;renderPhone(false);if(set)set();
  var p=wtPlaceOfCard();if(!p)return;tapOpen(p.id);ui.wt=null;doAction("tour",p.card,"tap",p.id);if(at){var j=D.tour.guideSteps.findIndex(function(s){return s.id===at});if(j>0){G.i=j;stopSpeech();runStep()}}}
rowDemos(function(key){
  if(key==="D.guide.tourWhere")return{wall:true,wait:0,act:function(){wtDemoTour("g1")},ring:".wt-ball|.gdock"};
  var m=/^D\.guide\.wtSize\.(wall|tell|ask)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour({wall:"g1",tell:"g3",ask:"g9"}[m[1]])},ring:".wt-ball"};
  m=/^D\.app\.tagPlaying\.(tag_comp_\d)\.pic$/.exec(key);if(m)return{wall:true,wait:0,act:function(){LAB.wtTagDemo=m[1];wtDemoTour("g3");setTimeout(function(){LAB.wtTagDemo=null},6000)},ring:".wt-ball"};
  m=/^D\.app\.comfort\.(dead|grace|tilt|phoneUp|lower)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour("g3",function(){});var k=m[1];
    if(k==="tilt"||k==="lower"||k==="phoneUp")setTimeout(function(){LAB.lowered=true},900);else setTimeout(function(){camTurn(k==="dead"?14:40,0,0)},900)},ring:k2ring(m[1])};
  m=/^D\.wall\.(standM|leashM)$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour("g3");setTimeout(function(){camTurn(16,0,0)},900)},ring:".wtour"};
  m=/^D\.card\.blockDefs\.(\w+)\.stage$/.exec(key);if(m)return{wall:true,wait:0,act:function(){wtDemoTour({quick_facts:"g1",before_after:"g6",model_3d:"g0"}[m[1]]||"g1")},ring:".wt-stage|.wt-ball"};
  m=/^(?:D\.tour\.guideSteps|ui\.fullSteps)\.(\d+)\.where$/.exec(key);if(m){var st=(ui.fullSteps||D.tour.guideSteps)[+m[1]];return st?{wall:true,wait:0,act:function(){wtDemoTour(st.id)},ring:".wt-stage|.wt-ball"}:null}});
function k2ring(k){return k==="tilt"||k==="lower"||k==="phoneUp"?".wtour":".wt-dock|.wt-ball"}
