/* The world layer (merge P4.1, from the frozen World Lab's 05_render_regions.js, 06_render_wall.js and 33_markers.js): the wall's places
   drawn on the camera's picture, their regions and points in their looks, each look's values and form from the one resolver
   (core/effects.js effectResolve: the gate's still, Calm and Reduced forms included); one canvas over the camera, placed by the camera
   (world/wall.js camGeom), one frame loop that sleeps when nothing moves or the wall is not seen. A tap on a place opens On tap
   (world/on-tap.js). Which look a place takes: a shape's own pick › the place's › its level's (D.wall.levels) › the wall's default pick
   (D.effects.picks), never a value set here. Unity: World/Markers (the point's sprite layers), World/Regions (a world mesh or line
   renderer per shape, guess), the art colours as Color32. */

/* the panorama, the wall the Lab opens on (the authored wall's own picture: its places are D.wall.pois); its points for Ask about the
   view and the guide's wall games are the places themselves (one list), read through the plane: a place that is a point with a card
   (the Ribeira Palace: point "painting") goes by that point's id, year and category, so the guide finds the card's point here too */
WALLS.lisbon={media:"media:wall_lisbon_1755",img:function(){return mediaSrc(this.media)},w:1280,h:883,markers:[],get pois(){return worldPoints()}};
function worldPoints(){var pl=D.wall.plane;return D.wall.pois.map(function(p){var pt=p.point?(WALLS.ribeira.pois||[]).filter(function(q){return q.id===p.point})[0]:null;return{id:p.point||p.id,name:p.name,u:p.pos.x/pl.w,v:p.pos.y/pl.h,card:!!p.point,year:pt?pt.year:p.year||null,cat:pt?pt.cat:null}})}
/* the world is drawn on the authored wall's own picture, at the wall, with the camera */
function worldOn(){return LAB.wall==="lisbon"&&ui.view==="main"&&wallPictureOn()}

/* ----- the art's fixed colours (Color32: the wall's paint does not follow light or dark; the app's own parts take the theme) ----- */
var WALL_ART={ink:[227,189,114],shade:[8,16,28],night:[6,8,12],white:[255,255,255],black:[0,0,0],tin:[255,248,236],cobalt:[31,63,154],
  under:[20,17,13],fx:[242,202,113],
  /* the earthquake scene (world/wall-scene.js): the fire's glow and its embers, the river's water, the riverbed's silt and the dust */
  fire:[255,138,46],ember:[204,64,22],water:[52,78,98],silt:[132,116,92]};
/* a Color32 and an alpha as a canvas colour */
function c32(c,a){var h=function(v){v=Math.max(0,Math.min(255,Math.round(v)));return(v<16?"0":"")+v.toString(16)};return"#"+h(c[0])+h(c[1])+h(c[2])+h((a==null?1:Math.max(0,Math.min(1,a)))*255)}
/* ----- the places' picks ----- */
function placeLevel(p){return D.wall.levels.filter(function(l){return l.key===p.level})[0]||null}
/* how a place shows at rest: its own presence, else its level's layers (point, region or both) */
function placePresence(p){var x=firstAnswer("world.presence",p);if(x)return x;if(p.world.presence)return p.world.presence;var l=placeLevel(p);return!l?"point":l.layers.region&&l.layers.point?"both":l.layers.region?"region":"point"}
/* the look a place picks for a kind (point, region), a shape's own first for a region (On tap's recipe: world/on-tap-compose.js tapRecipeOf) */
function placeLookId(p,kind,sh){var l=placeLevel(p)||{},own=kind==="point"?p.world.point:kind==="region"?(sh&&sh.look)||p.world.region:p.world.tap,lv=kind==="point"?l.point:kind==="region"?l.region:l.tap;
  return own||lv||D.effects.picks[kind]}
/* the place's look, resolved now: its values in .o, its form in .fx */
function placeLook(p,kind,sh){return effectResolve({look:placeLookId(p,kind,sh)})}
/* a quiet look draws nothing at rest (no line, no fill, no marks): its shape still anchors the place's media and taps */
function lookQuiet(o){return o.line.opacity<0.05&&o.fill.mode==="none"&&o.vertices.show_at==="none"}

/* ----- the layer: its canvas, the camera's frame on it, the loop ----- */
var WORLD={raf:0,t0:0,focus:null,focusT0:0,busy:false,env:null,off:{},labels:[],placed:[]};
function worldCanvas(){var c=document.getElementById("world");if(!c){c=document.createElement("canvas");c.id="world";c.className="world";var cam=document.getElementById("camera");ph.insertBefore(c,cam.nextSibling)}return c}
/* the frame: the canvas the phone's size (x the screen's pixel ratio), the wall's plane drawn at the camera's place and scale */
function worldEnv(){var c=worldCanvas(),g=camGeom(),pl=D.wall.plane,m=camPlace(c),flat=camFlat(),dpr=Math.min(flat?2:1.5,window.devicePixelRatio||1),W=g.W+2*m.x,H=g.H+2*m.y;
  if(c.width!==Math.round(W*dpr)||c.height!==Math.round(H*dpr)){c.width=Math.round(W*dpr);c.height=Math.round(H*dpr)}
  var k=g.dw/pl.w;return{c:c,ctx:c.getContext("2d"),sc:k,dpr:dpr,g:g,pl:pl,W:g.W,H:g.H,m:m,base:[dpr*k,0,0,dpr*k,dpr*(g.ox+m.x),dpr*(g.oy+m.y)]}}
/* a wall point (plane units), lifted z px off it, on the phone (px): the flat frame, then the camera's pose */
function worldToScreen(x,y,z){var g=camGeom(),pl=D.wall.plane;return camProject(g.ox+x/pl.w*g.dw,g.oy+y/pl.h*g.dh,z||0)}
/* a phone point (px) on the wall (plane units): back through the pose onto the wall's plane */
function worldFromScreen(x,y){var g=camGeom(),pl=D.wall.plane,f=camUnproject(x,y);return{x:(f.x-g.ox)/g.dw*pl.w,y:(f.y-g.oy)/g.dh*pl.h}}
/* an offscreen canvas the phone's size, one per use, kept (a frame never allocates one), cleared */
function worldOff(k,e){var o=WORLD.off[k]||(WORLD.off[k]=document.createElement("canvas"));if(o.width!==e.c.width||o.height!==e.c.height){o.width=e.c.width;o.height=e.c.height}
  var x=o.getContext("2d");x.setTransform(1,0,0,1,0,0);x.globalCompositeOperation="source-over";x.filter="none";x.globalAlpha=1;x.clearRect(0,0,o.width,o.height);return o}
/* start the loop (a change, a tap, the wall shown); it stops itself once a frame draws nothing that moves, and while the card at Full
   covers the wall (nothing of it is seen: the next phone draw, a stop change among them, starts it again). Unity: the wall's camera and
   Wall Life pause while a full-screen view covers them */
function worldKick(){if(!WORLD.raf)WORLD.raf=requestAnimationFrame(worldFrame)}
function worldFrame(){WORLD.raf=0;var c=document.getElementById("world");if(!worldOn()){if(c)c.style.display="none";return}
  worldCanvas().style.display="";WORLD.busy=false;worldDraw(performance.now()/1000);if(WORLD.busy&&!document.hidden&&ui.stop!=="full")worldKick()}
/* the wall shown again: its places reveal again (the intro), the loop wakes */
function worldReveal(){WORLD.t0=performance.now()/1000;lifeReset();worldKick()}

/* ----- one frame: Wall Life under the places (a repaint, a flat animation), the places (regions, points, labels), Wall Life over them ----- */
/* (80 → 100 % · The wall and Time: the stray "drawImage ... a canvas element with a width or height of 0" at an extreme camera zoom) a
   frame whose canvas has no size draws nothing: every offscreen copy a hook draws (worldOff: the day's look, the spotlight, the depth
   layers, a scene's layers) takes the canvas's size, so none of them can be drawn at 0 */
function worldDraw(now){var e=worldEnv(),x=e.ctx;WORLD.env=e;if(!e.c.width||!e.c.height){WORLD.empty=(WORLD.empty||0)+1;return}x.setTransform(1,0,0,1,0,0);x.clearRect(0,0,e.c.width,e.c.height);x.setTransform.apply(x,e.base);
  /* the told place (round P9.1, call 110 a: a tour on the wall answers world.told, world/world-tour.js): its spotlight dims the rest */
  var told=firstAnswer("world.told")||null;WORLD.told=told;var tp=told&&told.dim?D.wall.pois.filter(function(p){return p.id===told.id})[0]:null;if(told&&told.k<1)WORLD.busy=true;
  lifeDraw(e,now,"under");emit("world.drawUnder",e,now);
  var fp=WORLD.focus?D.wall.pois.filter(function(p){return p.id===WORLD.focus})[0]:null,fS=fp&&fp.world.shapes.filter(function(sh){return placePresence(fp)!=="point"})[0],fl=fS&&placeLook(fp,"region",fS);
  if(fl&&fl.o.motion.focus.preset==="spotlight")worldSpot(e,fp,fl.o.motion.focus.amount*placeFocus(fp,now,fl));
  if(tp)worldTourSpot(e,told.box,told.k);
  WORLD.labels=[];D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow()))return;worldPlace(e,p,now,fp,tp,told)});wallLabelsDraw(e);
  lifeDraw(e,now,"over");emit("world.drawOver",e,now);if(LAB.screen==="scene")worldScene(e)}
/* Lab only: the Scene view (W's Wall view) outlines every shape of every place, dashed, over what the visitor sees */
function worldScene(e){var x=e.ctx,u=1/e.sc;x.save();x.setLineDash([4*u,4*u]);x.lineWidth=1.2*u;x.strokeStyle=c32(WALL_ART.white,0.6);
  D.wall.pois.forEach(function(p){p.world.shapes.forEach(function(sh){var g=wallShape(sh,e.pl.pxcm);if(g.pts.length>1)x.stroke(wallPath(g.pts,g.closed))});if(!p.world.shapes.length){x.beginPath();x.arc(p.pos.x,p.pos.y,6*u,0,7);x.stroke()}});x.restore()}
/* a place's reveal: 0..1 since the wall was shown and its level's delay */
function placeStart(p){var l=placeLevel(p);return WORLD.t0+(l?l.reveal_delay_s:0)}
/* a place's focus (the visitor tapped it): 0..1 over its region look's focus duration (at once when the look's form is still) */
function placeFocus(p,now,rl){if(WORLD.focus!==p.id)return 0;var d=rl?rl.o.motion.focus.duration_s:0.4;if(!d||rl&&rl.fx.form==="still")return 1;var k=Math.max(0,Math.min(1,(now-WORLD.focusT0)/d));if(k<1)WORLD.busy=true;return 1-Math.pow(1-k,3)}
/* a tour's spotlight (call 110 a): the other places' markers and labels at WT_SPOT_DIM of their alpha (as a tapped place's focus dims
   the others), faded in with the spot (k) */
var WT_SPOT_DIM=0.55;
/* round B1: the wall's time (world.placeTime, world/time-wall.js): a place not built yet waits (hidden or a ghost), pops in at its Built
   year, takes the Lost look after its Lost year; nothing changes while the time is at home with the control closed */
function worldPlace(e,p,now,fp,tp,told){var tm=firstAnswer("world.placeTime",p,now)||null;if(tm&&tm.a<=0.01)return;
  var prep=depthPlacePrepared(p),pres=placePresence(p),dim=(fp&&fp!==p?0.55:1)*(tp&&tp!==p?1-(1-WT_SPOT_DIM)*told.k:1)*(findCatOk(p)?1:0.3)*(prep?DEPTH_PREP.alpha:1)*(tm?tm.a:1),x=e.ctx,start=placeStart(p);
  var regs=p.world.shapes.map(function(sh){return{sh:sh,r:placeLook(p,"region",sh)}}),showRegion=pres!=="point"&&regs.some(function(q){return!lookQuiet(q.r.o)});
  var f=placeFocus(p,now,regs[0]&&regs[0].r);
  if(showRegion)regs.forEach(function(q,si){var still=q.r.fx.form==="still",T=still?Infinity:now-(start+si*0.25);if(T<0){WORLD.busy=true;return}
    drawWallRegion(e,p,q.sh,q.r,{T:T,t:now-WORLD.t0,f:f,alpha:dim,idle:!still})});
  /* round L2b: while On tap is open on a place with a model or a region, its marker as the plan says (world/on-tap-compose.js: Show, Small
     dot inside the line's ring, Hide: only the ring) */
  var mm=firstAnswer("world.placeMarker",p);if(mm==="hide")return;
  /* the Small dot, selected: filled in the line's ink inside its halo */
  if(mm==="dot"){x.save();x.beginPath();x.arc(p.pos.x,p.pos.y,(TAP_DECL.ring_pt/2-5)/e.sc,0,Math.PI*2);x.fillStyle=themeVar("--ts-ontap-line");x.fill();x.lineWidth=2/e.sc;x.strokeStyle=themeVar("--ts-ontap-halo");x.stroke();x.restore();return}
  var pt=placeLook(p,"point"),small=pres==="both";
  if(!showRegion||pres==="both"){var a=Math.max(0,Math.min(1,(now-start)/0.4));if(pt.fx.form==="still")a=1;else if(a<1)WORLD.busy=true;
    drawWallPoint(x,p.pos.x,p.pos.y,(firstAnswer("world.placeRank",p)||1)/e.sc*(small?0.75:1)*(prep?DEPTH_PREP.size:1)*(tm?tm.grow:1),p,pt,{a:a,f:showRegion?0:f,t:now,alpha:dim,gone:!!(tm&&tm.gone),ring:tm?tm.ring:true,sel:!!firstAnswer("world.placeSelected",p)})}
  var o=pt.o,kk=1/e.sc,lv=placeLevel(p),la=Math.max(0,Math.min(1,(now-start)/0.4))*dim;if(pt.fx.form==="still")la=dim;
  // a prepared place (call 153 d) keeps its quieter marker and no name: the Depth's own places lead
  if(prep||!prefOf("labels")||lv&&lv.layers.label===false||o.label==="off"||o.label==="focus"&&!f)return;
  // a lost place's year: its short tag at rest, the whole words in focus (world/time-wall.js twlTag)
  var tg=tm?(f>0.5&&tm.tagFocus?tm.tagFocus:tm.tag):"",Rm=o.size_pt/2*kk*(small?0.75:1),name=pipe("world.labelName",L(p.name),p)+(tg?(tm.tagShort&&tg===tm.tag?" ":" · ")+tg:"");
  if(showRegion&&pres==="region"){var b=placeBox(p);drawWallLabel(e,name,b.x0,b.y0-(o.label_pt/2+10)*kk,kk,o,la,"left",p)}
  else if(o.label_pos==="below")drawWallLabel(e,name,p.pos.x,p.pos.y+Rm+(wallLabelPt(o)/2+10)*kk,kk,o,la,"center",p);
  else drawWallLabel(e,name,p.pos.x+Rm+6*kk,p.pos.y,kk,o,la,"left",p)}
/* a place's box on the wall: its shapes that show, else its position */
function placeBox(p){var xs=[],ys=[];p.world.shapes.forEach(function(sh){if(lookQuiet(placeLook(p,"region",sh).o))return;sh.knots.forEach(function(q){xs.push(q.x);ys.push(q.y)})});
  if(!xs.length){xs.push(p.pos.x);ys.push(p.pos.y)}return{x0:Math.min.apply(null,xs),x1:Math.max.apply(null,xs),y0:Math.min.apply(null,ys),y1:Math.max.apply(null,ys)}}
/* the spotlight focus: the wall dimmed around the tapped place's shapes, a soft edge (it hides an imprecise outline) */
function worldSpot(e,p,dim){if(dim<=0)return;var o=worldOff("spot",e),x=o.getContext("2d"),pl=e.pl;
  x.setTransform.apply(x,e.base);x.fillStyle=c32(WALL_ART.night,dim);x.fillRect(-pl.w,-pl.h,pl.w*3,pl.h*3);x.globalCompositeOperation="destination-out";x.filter="blur("+(6*e.dpr)+"px)";
  var any=false;p.world.shapes.forEach(function(sh){var g=wallShape(sh,pl.pxcm);if(g.closed){x.fill(wallPath(wallOffset(g.pts,3*pl.pxcm,true),true));any=true}});
  if(!any){x.beginPath();x.arc(p.pos.x,p.pos.y,30,0,7);x.fill()}
  e.ctx.save();e.ctx.setTransform(1,0,0,1,0,0);e.ctx.drawImage(o,0,0);e.ctx.restore()}

/* the tour's spotlight (call 110 a, study C1): the wall dimmed to 0.55 outside the told place's box (its marker, a model standing there),
   a soft edge; k fades it in (Reduce Motion: at once). Unity: the EffectDirector's tour state, a full-screen pass over the wall's mask */
function worldTourSpot(e,b,k){if(!b||k<=0)return;var o=worldOff("tspot",e),x=o.getContext("2d"),pl=e.pl,m=3*pl.pxcm;
  x.setTransform.apply(x,e.base);x.fillStyle=c32(WALL_ART.night,0.45*k);x.fillRect(-pl.w,-pl.h,pl.w*3,pl.h*3);x.globalCompositeOperation="destination-out";x.filter="blur("+(8*e.dpr)+"px)";x.fillStyle=c32(WALL_ART.black,1);
  x.beginPath();x.roundRect(b.x0-m,b.y0-m,b.x1-b.x0+2*m,b.y1-b.y0+2*m,m);x.fill();
  e.ctx.save();e.ctx.setTransform(1,0,0,1,0,0);e.ctx.drawImage(o,0,0);e.ctx.restore()}

/* ----- a region (W's drawRegion): its line (with a contact shadow and a glow), its fill, its marks, its intro, idle and focus, the
   values and form from its resolved look r. a = {T: s since its reveal (Infinity: at rest), t: the clock, f: focus 0..1, alpha, idle} ----- */
function regionInk(L,p){return L.color_mode==="accent"?WALL_ART.ink:L.color_mode==="category"?wallCat(p).color:L.color}
function drawWallRegion(e,p,sh,r,a){var x=e.ctx,sc=e.sc,dpr=e.dpr,u=1/sc,px=e.pl.pxcm,st=r.o,L=st.line,M=st.motion,col=regionInk(L,p),ease=function(v){v=Math.max(0,Math.min(1,v));return 1-Math.pow(1-v,3)},
    smooth=function(v){v=Math.max(0,Math.min(1,v));return v*v*(3-2*v)},cl=function(v){return Math.max(0,Math.min(1,v))};
  var g0=wallShape(sh,px),pts=sh.type==="points",g=g0;
  if(!pts&&L.smooth>0&&g0.pts.length>2){var Pr=wallRound(g0.pts,g0.closed,L.smooth,px),kk=(Pr.length-1)/Math.max(1,g0.pts.length-1);g={pts:Pr,closed:g0.closed,seg:g0.seg.map(function(i){return Math.round(i*kk)}),mids:g0.mids}}
  var half=L.width_cm*px/2,d=g.closed&&L.offset_cm>0?L.offset_cm*px+half:0,lp=d?wallOffset(g.pts,d,true):g.pts;
  var T=a.T,dur=M.intro.duration_s,n=sh.knots.length,alpha=a.alpha==null?1:a.alpha,parts=[],fillA=1,vAlpha=function(){return 1};
  if(T===Infinity)parts=[lp];
  else if(M.intro.preset==="fade"||!dur){alpha*=dur?cl(T/dur):1;parts=[lp]}
  else{var P0=M.intro.direction==="ccw"?lp.slice().reverse():lp;parts=[wallSlice(P0,0,P0.length-1,ease(T/dur))];fillA=smooth((T-dur*0.7)/(dur*0.3));vAlpha=function(i){return cl((T-(i/Math.max(1,n))*dur)/0.2)}}
  if(T!==Infinity&&T<dur+0.5)WORLD.busy=true;
  var idle=a.idle?M.idle.preset:"none",t=a.t,per=Math.max(0.2,M.idle.period_s||1),I=M.idle.intensity||0,fpz=M.focus.preset,f=a.f||0,wMul=1,gMul=1,aMul=1,fMul=1;
  if(idle!=="none")WORLD.busy=true;
  if(idle==="breathe"){var kb=0.5+0.5*Math.sin(t/per*Math.PI*2);gMul*=0.4+1.2*kb*I+(1-I)*0.6;aMul*=1-0.35*I*(1-kb);fMul=1-0.5*I*(1-kb)}
  if(fpz==="brighten"||fpz==="lock_on"){wMul*=1+(M.focus.amount-1)*f;gMul*=1+(M.focus.amount-1)*f}
  if(fpz==="spotlight"){wMul*=1+0.25*f;gMul*=1+0.5*f}
  var lineOp=fpz==="appear"?L.opacity+(M.focus.amount-L.opacity)*f:L.opacity,vOp=fpz==="appear"?lineOp:1;
  x.save();x.lineJoin="round";x.lineCap="round";
  drawWallFill(e,p,st.fill,g,fillA*alpha*fMul*(fpz==="appear"?f:1+1.5*f),idle,t,I,per);
  if(!pts){var lw=Math.max(L.min_px,Math.min(L.max_px,L.width_cm*px*sc))*wMul*u,dash=L.pattern==="dashed"?[L.dash_cm*px,L.gap_cm*px]:L.pattern==="dotted"?[0.01,Math.max(lw*2.4,1.2*px)]:[];
    var stroke=function(Pp,w,al,glow){if(Pp.length<2)return;var path=wallPath(Pp,false);x.setLineDash(dash);x.lineWidth=w;
      if(glow&&L.glow){x.save();x.strokeStyle=c32(WALL_ART.shade,0.3*al);x.shadowColor=c32(WALL_ART.shade,0.35*al);x.shadowBlur=1.2*px*sc*dpr;x.shadowOffsetY=0.25*px*sc*dpr;x.stroke(path);x.restore();
        x.save();x.globalCompositeOperation="lighter";x.strokeStyle=c32(col,al*0.5);x.shadowColor=c32(col,cl(L.glow_intensity*gMul)*al);x.shadowBlur=L.glow_width_cm*px*sc*dpr*gMul;x.stroke(path);if(L.glow_intensity*gMul>0.6)x.stroke(path);x.restore()}
      x.strokeStyle=c32(col,al);x.stroke(path)};
    if(L.pattern==="brackets"){var xs=lp.map(function(q){return q[0]}),ys=lp.map(function(q){return q[1]}),pad=(L.offset_cm||0)*px*(1-0.6*f),
        bx0=Math.min.apply(null,xs)-pad,bx1=Math.max.apply(null,xs)+pad,by0=Math.min.apply(null,ys)-pad,by1=Math.max.apply(null,ys)+pad,arm=Math.min(0.18*Math.min(bx1-bx0,by1-by0),60*u),
        kq=T===Infinity?1:cl(T/(dur||1)),al=lineOp*alpha*aMul,A=arm*(0.4+0.6*ease(kq)),pb=new Path2D();
      [[bx0,by0,1,1],[bx1,by0,-1,1],[bx1,by1,-1,-1],[bx0,by1,1,-1]].forEach(function(c){pb.moveTo(c[0],c[1]+c[3]*A);pb.lineTo(c[0],c[1]);pb.lineTo(c[0]+c[2]*A,c[1])});
      x.setLineDash([]);x.lineWidth=lw;x.save();x.strokeStyle=c32(WALL_ART.shade,0.3*al*kq);x.shadowColor=c32(WALL_ART.shade,0.35*al*kq);x.shadowBlur=1.2*px*sc*dpr;x.shadowOffsetY=0.25*px*sc*dpr;x.stroke(pb);x.restore();
      if(L.glow){x.save();x.globalCompositeOperation="lighter";x.shadowColor=c32(col,cl(L.glow_intensity*gMul)*al);x.shadowBlur=L.glow_width_cm*px*sc*dpr*gMul;x.strokeStyle=c32(col,al*kq*0.5);x.stroke(pb);x.restore()}
      x.strokeStyle=c32(col,al*kq);x.stroke(pb)}
    else parts.forEach(function(Pp){stroke(Pp,lw,lineOp*alpha*aMul,true)});
    if(L.double&&T>=dur){var d2=d+(d>=0?1:-1)*L.double_gap_cm*px;stroke(wallOffset(g.pts,d2,g.closed),lw*0.6,lineOp*0.55*alpha*(T===Infinity?1:cl((T-dur)/0.4)),false)}
    x.setLineDash([]);
    if(idle==="comet"&&T>=dur){var Lt=wallLen(lp),tail=Math.min(Lt*0.3,14*px),cnt=Math.max(1,Math.round(M.idle.count||1));
      for(var ci=0;ci<cnt;ci++){var head=(((t/per)+ci/cnt)%1)*(Lt+tail);for(var kq2=0;kq2<4;kq2++){var Pw=wallWindow(lp,head-tail*(kq2+1)/4,head-tail*kq2/4);if(Pw.length<2)continue;
        x.lineWidth=lw*(1.6-kq2*0.25);x.strokeStyle=c32(WALL_ART.tin,(0.95-kq2*0.22)*I*alpha*Math.min(1,lineOp*1.2));x.shadowColor=c32(col,0.9*I);x.shadowBlur=6*dpr;x.stroke(wallPath(Pw,false));x.shadowBlur=0}}}}
  var V=st.vertices;
  if(pts||V.show_at!=="none"){var kp=sh.knots.map(function(q){return[q.x,q.y]}),vc=V.color_mode==="line"?col:V.color,mark=pts&&V.mark==="bracket"?"ring":V.mark;
    x.save();if(L.glow){x.shadowColor=c32(vc,0.6*gMul);x.shadowBlur=4*dpr*gMul}
    sh.knots.forEach(function(q,i){if(!pts&&V.show_at==="corners"&&wallCorner(sh,i)==="smooth")return;var va=vAlpha(i);if(va<=0)return;var s=V.size_cm*px*(0.6+0.4*ease(va));
      if(pts&&(fpz==="brighten"||fpz==="lock_on"))s*=1+(M.focus.amount-1)*f*0.6;x.globalAlpha=alpha*va*aMul*vOp;wallMark(x,kp[i][0],kp[i][1],mark,s,c32(vc,1),u)});
    x.restore()}
  x.restore()}
/* a vertex mark: a dot, a square, a diamond, a cross or a ring */
function wallMark(x,px0,py0,mark,s,col,u){x.save();x.translate(px0,py0);x.fillStyle=col;x.strokeStyle=col;x.lineCap="round";x.lineWidth=Math.max(1.4*u,s*0.18);
  if(mark==="dot"){x.beginPath();x.arc(0,0,s/2,0,7);x.fill()}else if(mark==="square")x.fillRect(-s/2,-s/2,s,s);
  else if(mark==="diamond"){x.beginPath();x.moveTo(0,-s*.6);x.lineTo(s*.6,0);x.lineTo(0,s*.6);x.lineTo(-s*.6,0);x.closePath();x.fill()}
  else if(mark==="cross"){x.beginPath();x.moveTo(-s/2,0);x.lineTo(s/2,0);x.moveTo(0,-s/2);x.lineTo(0,s/2);x.stroke()}
  else{x.beginPath();x.arc(0,0,s/2,0,7);x.stroke()}x.restore()}
/* a region's fill: tint, gradient, pattern, spotlight; media shows its stand-in tint until the media components (P5) */
function drawWallFill(e,p,F,g,A,idle,t,I,per){var x=e.ctx,px=e.pl.pxcm,pl=e.pl,mode=F.mode;if(!g.closed||mode==="none"||A<=0)return;
  var fc=F.color_mode==="category"?wallCat(p).color:F.color_mode==="accent"?WALL_ART.ink:F.color,path=wallPath(g.pts,true),b=wallBox(g.pts),blur=F.feather_cm>0?"blur("+(F.feather_cm*px*e.sc*e.dpr*0.35)+"px)":"none";
  x.save();
  if(mode==="spotlight"){var big=new Path2D();big.rect(-pl.w,-pl.h,pl.w*3,pl.h*3);big.addPath(path);x.filter=blur;x.fillStyle=c32(WALL_ART.night,Math.min(1,F.dim*(themeMode()==="light"?0.7:1))*A);x.fill(big,"evenodd")}
  else if(mode==="tint"||mode==="media"){if(F.blend==="screen")x.globalCompositeOperation="screen";x.filter=blur;x.fillStyle=c32(fc,(mode==="media"?0.18:F.opacity)*A);x.fill(path)}
  else if(mode==="gradient"){var gr;if(F.grad==="radial"){var cx=g.pts.reduce(function(s,q){return s+q[0]},0)/g.pts.length,cy=g.pts.reduce(function(s,q){return s+q[1]},0)/g.pts.length,R=Math.max.apply(null,g.pts.map(function(q){return Math.hypot(q[0]-cx,q[1]-cy)}));gr=x.createRadialGradient(cx,cy,0,cx,cy,R)}
    else{var an=F.angle_deg*Math.PI/180,mx=(b.x0+b.x1)/2,my=(b.y0+b.y1)/2,hl=(Math.abs(Math.cos(an))*(b.x1-b.x0)+Math.abs(Math.sin(an))*(b.y1-b.y0))/2;gr=x.createLinearGradient(mx-Math.cos(an)*hl,my-Math.sin(an)*hl,mx+Math.cos(an)*hl,my+Math.sin(an)*hl)}
    if(F.blend==="screen")x.globalCompositeOperation="screen";gr.addColorStop(0,c32(fc,F.alpha_from*A));gr.addColorStop(1,c32(fc,F.alpha_to*A));x.filter=blur;x.fillStyle=gr;x.fill(path)}
  else if(mode==="pattern"){x.clip(path);var stp=Math.max(2,F.scale_cm*px);x.strokeStyle=c32(fc,F.opacity*A*2.2);x.lineWidth=Math.max(0.6,stp*0.07);x.beginPath();
    for(var yy=b.y0;yy<b.y1+stp;yy+=stp)for(var xx=b.x0;xx<b.x1+stp;xx+=stp){x.rect(xx,yy,stp,stp);var c=stp/2,r=stp*0.28;x.moveTo(xx+c,yy+c-r);x.lineTo(xx+c+r,yy+c);x.lineTo(xx+c,yy+c+r);x.lineTo(xx+c-r,yy+c);x.closePath()}x.stroke()}
  x.restore();
  if(idle==="sweep"){var W=(b.x1-b.x0+b.y1-b.y0)*0.18,prog=(t/per)%1,sx=b.x0-W+(b.x1-b.x0+2*W)*prog;x.save();x.clip(path);var gs=x.createLinearGradient(sx-W,b.y0,sx+W,b.y0+W*0.6);
    gs.addColorStop(0,c32(WALL_ART.white,0));gs.addColorStop(0.5,c32(WALL_ART.tin,0.45*I*A));gs.addColorStop(1,c32(WALL_ART.white,0));x.fillStyle=gs;x.fillRect(b.x0,b.y0,b.x1-b.x0,b.y1-b.y0);x.restore()}}

/* ----- a point (W's drawMarker): the shape and its fill, the category, the icon, the rim, the shadow, the status ring, the badge and its
   effect (a marker effect look, resolved: its period and strength; still under Calm and Reduced); k = pt -> the context's units;
   st = {a: reveal 0..1, f: focus 0..1, t: clock, alpha, gone (round B1: the Lost look, hollow: an outline, dashed, no fill), ring
   (false: no condition ring, a place before the scene's year through time)} ----- */
function worldColours(){var m=themeMode();return{mode:m,glass:themeVar("--ts-app-glass"),surface:themeVar("--ts-surface"),ink:themeVar("--ts-ink"),accent:themeVar("--ts-accent"),label:themeVar("--ts-glass-over"),labelInk:themeVar("--ts-glass-over-ink"),
  plate:themeVar("--ts-wall-label"),plateInk:themeVar("--ts-wall-label-ink"),outline:themeVar("--ts-outline"),shadow:themeVar("--ts-label-shadow"),wobble:parseFloat(themeVar("--ts-wobble"))||0,tab:parseFloat(themeVar("--ts-tab-rise"))||0,
  drawn:materialHandNow(),kinds:["story","save","guide","media","play"].map(function(k){return[themeVar("--ts-role-"+k),themeVar("--ts-role-"+k+"-ink")]}),motif:(/(?:^|\s)ts-motif-(\w+)/.exec(ph.className)||[])[1]||"soft",lift:parseFloat(themeVar("--ts-depth-label"))||0}}
/* round L3b: the marker's selected state (its On tap open): painted (the disc in its category's colour, its symbol light), a ring in the
   line's ink over its halo round it (the same two tones the line ties to it), both styles, every recipe. Unity: MarkerView's selected
   state (its material's fill and ring, the line's tokens) */
function markerSelectedLook(P){return Object.assign({},P,{shape:P.shape==="none"?"dot":P.shape,fill:"category",cat:P.cat==="icon"?"fill":P.cat,icon:P.icon==="none"?"symbol":P.icon})}
function drawWallPoint(c,x,y,k,p,r,st){var P=st.sel?markerSelectedLook(r.o):r.o,C=worldColours(),cat=c32(wallCat(p).color,1),a=st.a==null?1:st.a,f=st.f||0,t=st.t||0,still=r.fx.form==="still";
  var fxl=P.effect!=="none"?effectResolve({look:"mk_"+P.effect}):null,fx=fxl&&fxl.fx.form!=="still"&&!still?fxl.o:null,FX=WALL_ART.fx,ease=function(v){v=Math.max(0,Math.min(1,v));return 1-Math.pow(1-v,3)};
  if(fx)WORLD.busy=true;
  var grow=P.intro==="pop"&&!still?0.6+0.4*ease(a):1,R=P.size_pt/2*k*grow*(1+0.14*f),es=fx?P.effect_strength*(fx.strength||1)/(fxl.o.strength||1):0;
  if(fx&&P.effect==="pulse")R*=1+0.05*es*Math.sin(t*2*Math.PI/fx.period);
  c.save();c.globalAlpha=Math.max(0,Math.min(1,a))*(st.alpha==null?1:st.alpha);c.translate(x,y);
  if(fx&&P.effect==="halo"){var bh=0.5+0.5*Math.sin(t*2*Math.PI/fx.period);c.beginPath();c.arc(0,0,R*(1.45+0.08*bh),0,7);c.fillStyle=c32(FX,0.22*es*(0.7+0.3*bh));c.fill()}
  if(fx&&P.effect==="ripple")for(var i=0;i<(fx.count||3);i++){var q=((t/fx.period)+i/(fx.count||3))%1;c.beginPath();c.arc(0,0,R*(1+q*1.4),0,7);c.strokeStyle=c32(FX,(1-q)*0.6*es);c.lineWidth=1.5*k;c.stroke()}
  if(fx&&P.effect==="beacon"){var H=R*4.2,gb=c.createLinearGradient(0,-R,0,-R-H);gb.addColorStop(0,c32(FX,0.6*es));gb.addColorStop(1,c32(FX,0));c.fillStyle=gb;c.beginPath();c.moveTo(-R*0.45,-R*0.6);c.lineTo(R*0.45,-R*0.6);c.lineTo(R*0.06,-R-H);c.lineTo(-R*0.06,-R-H);c.closePath();c.fill();
    var qb=(t/fx.period)%1;c.beginPath();c.arc(0,0,R*(1+qb*0.9),0,7);c.strokeStyle=c32(FX,(1-qb)*0.6*es);c.lineWidth=1.5*k;c.stroke()}
  /* focus = lift: the marker grows 14 % and its contact shadow deepens and drops */
  if(P.shape!=="none"&&P.shadow>0){c.beginPath();c.ellipse(0,R*(0.95+0.25*f),R*(0.75-0.1*f),R*0.22,0,0,7);c.fillStyle=c32(WALL_ART.black,0.22*P.shadow*(1-0.4*f));c.filter="blur("+(3*k)+"px)";c.fill();c.filter="none"}
  var shape=new Path2D();if(P.shape==="tile")shape.roundRect(-R,-R,2*R,2*R,R*0.32);else if(P.shape==="diamond"){shape.moveTo(0,-R*1.12);shape.lineTo(R*1.12,0);shape.lineTo(0,R*1.12);shape.lineTo(-R*1.12,0);shape.closePath()}else if(P.shape!=="none")shape.arc(0,0,R,0,7);
  var fillCol=P.cat==="fill"||P.fill==="category"?cat:P.fill==="accent"?C.accent:P.fill==="ink"?C.ink:P.fill==="surface"?C.surface:P.fill==="tin"?c32(WALL_ART.tin,1):C.glass;
  /* the Lost look: the marker's outline only, dashed in the wall's ink over a dark under-stroke (it reads on white and on cobalt), its
     symbol faint inside: the place is gone, the tiles remember it */
  if(st.gone&&P.shape!=="none"){c.setLineDash([3*k,2.5*k]);c.lineCap="round";c.lineWidth=3.5*k;c.strokeStyle=c32(WALL_ART.under,0.55);c.stroke(shape);c.lineWidth=2*k;c.strokeStyle=c32(WALL_ART.ink,1);c.stroke(shape);c.setLineDash([]);
    var ls=2*R*P.icon_ratio/24;c.save();c.globalAlpha*=0.6;c.translate(-12*ls,-12*ls);c.scale(ls,ls);c.lineWidth=P.icon_stroke*(24/(2*R*P.icon_ratio))*k*1.1;c.lineCap="round";c.lineJoin="round";c.strokeStyle=c32(WALL_ART.ink,1);c.stroke(uiIconPath(wallCat(p).symbol));c.restore();c.restore();return}
  if(P.shape!=="none"){c.save();if(P.shadow>0){c.shadowColor=c32(WALL_ART.black,(0.42+0.25*f)*P.shadow);c.shadowBlur=(10+6*f)*k;c.shadowOffsetY=(3+3*f)*k}c.fillStyle=fillCol;c.fill(shape);c.restore();
    if(P.fill==="glass"){var gg=c.createLinearGradient(0,-R,0,R);gg.addColorStop(0,c32(WALL_ART.white,0.35));gg.addColorStop(0.45,c32(WALL_ART.white,0));gg.addColorStop(1,c32(WALL_ART.black,0.14));c.fillStyle=gg;c.fill(shape)}
    if(P.fill==="glass"||P.fill==="surface"){c.save();c.clip(shape);c.beginPath();c.arc(0,R*0.08,R-1.2*k,Math.PI*1.15,Math.PI*1.85);c.strokeStyle=c32(WALL_ART.white,0.5);c.lineWidth=k;c.stroke();c.restore()}
    if(P.cat==="ring"){var rw=2*k,ri=(P.rim_pt>0?P.rim_pt*k/2+1.6*k:0.4*k)+rw/2;c.save();c.clip(shape);c.lineWidth=rw;c.strokeStyle=cat;c.beginPath();if(P.shape==="tile")c.roundRect(-R+ri,-R+ri,2*(R-ri),2*(R-ri),Math.max(0,R*0.32-ri));else c.arc(0,0,R-ri,0,7);c.stroke();c.restore()}
    if(P.rim_pt>0&&P.rim==="cobalt"){c.lineWidth=(P.rim_pt+3)*k;c.strokeStyle=c32(WALL_ART.white,1);c.stroke(shape)}
    if(P.rim_pt>0){c.lineWidth=P.rim_pt*k;c.strokeStyle=P.rim==="accent"?C.accent:P.rim==="cobalt"?c32(WALL_ART.cobalt,1):P.rim==="category"?cat:c32(WALL_ART.white,C.mode==="light"?1:0.85);c.stroke(shape);
      if(P.shape==="dot"){c.beginPath();c.arc(0,0,R+P.rim_pt*k/2+0.5*k,0,7);c.lineWidth=k;c.strokeStyle=c32(WALL_ART.under,0.6);c.stroke()}}}
  if(P.icon==="line"||P.icon==="symbol"){var s=2*R*P.icon_ratio/24,base=P.fill==="tin"?c32(WALL_ART.cobalt,1):P.fill==="glass"||P.fill==="surface"?C.ink:c32(WALL_ART.white,1);
    c.save();c.translate(-12*s,-12*s);c.scale(s,s);c.lineWidth=P.icon_stroke*(24/(2*R*P.icon_ratio))*k*1.1;c.lineCap="round";c.lineJoin="round";c.strokeStyle=P.cat==="icon"?(C.mode==="light"?c32(wallCat(p).color.map(function(v){return v*0.65}),1):cat):base;c.stroke(uiIconPath(wallCat(p).symbol));c.restore()}
  if(st.sel){var rs=R+(P.rim_pt>0?P.rim_pt*k:0)+TAP_DECL.halo_pt*1.5*k,ringS=function(){c.beginPath();if(P.shape==="tile")c.roundRect(-rs,-rs,2*rs,2*rs,rs*0.34);else c.arc(0,0,rs,0,7)};
    ringS();c.lineWidth=(2.5+2*TAP_DECL.halo_pt)*k;c.strokeStyle=themeVar("--ts-ontap-halo");c.stroke();ringS();c.lineWidth=2.5*k;c.strokeStyle=themeVar("--ts-ontap-line");c.stroke()}
  if(P.cat==="dot"&&P.shape!=="none"){c.beginPath();c.arc(R*0.68,-R*0.68,R*0.24,0,7);c.fillStyle=cat;c.fill();c.lineWidth=1.2*k;c.strokeStyle=c32(WALL_ART.white,1);c.stroke()}
  /* the status ring: the step's line style (its outline level's dash rhythm, D.wall.conditions) in the wall ink over a dark under-stroke
     (it reads on white and on cobalt) */
  var cs=st.ring===false?null:conditionStep(p.status),sh=P.status==="ring"&&cs?cs.line:null;
  if(sh){var Rr=Math.max(R*1.18,R+P.status_gap_pt*k),ring=function(){c.beginPath();if(P.shape==="tile")c.roundRect(-Rr,-Rr,2*Rr,2*Rr,Rr*0.34);else c.arc(0,0,Rr,0,7)};
    var fa=sh.faint?parseFloat(themeVar("--ts-alpha-faint"))||1:1;c.save();c.globalAlpha*=fa;
    c.setLineDash(sh.dash.map(function(v){return v*k}));c.lineCap="round";ring();c.lineWidth=3.5*k;c.strokeStyle=c32(WALL_ART.under,0.55);c.stroke();ring();c.lineWidth=2*k;c.strokeStyle=c32(WALL_ART.ink,1);c.stroke();c.setLineDash([]);c.restore()}
  /* the badge: the step's own symbol (its row's badge, one of the UI icons), white on a disc in the step's colour role (its row's colour:
     the scale's calm green to deep red, call 75 a), so the state reads at a glance and the symbol still tells it without colour */
  if(P.badge&&cs){var br=Math.max(R*P.badge_ratio,8*k),bx=R*0.74,by=-R*0.74,gs=br*1.3/24;c.beginPath();c.arc(bx,by,br,0,7);c.fillStyle=themeVar(cs.colour)||c32(WALL_ART.ink,1);c.fill();
    c.lineWidth=1.5*k;c.strokeStyle=c32(WALL_ART.white,1);c.stroke();c.save();c.translate(bx-12*gs,by-12*gs);c.scale(gs,gs);c.lineWidth=Math.max(1.6*k,br*0.24)/gs;c.lineCap="round";c.lineJoin="round";
    c.strokeStyle=themeVar("--ts-on-status")||c32(WALL_ART.white,1);c.stroke(uiIconPath(cs.row.badge));c.restore()}
  c.restore()}
/* a label's size: the look's, never under 13 pt (the app's floor), following the text step, then the format's body factor (round V4: a
   tablet's names grow with every other word of the app, L3e's type scale, 1.2; they read smaller than the pointers' chips before) */
function wallLabelPt(o){var st=parseFloat(themeVar("--ts-text-step"))||1,f=parseFloat(themeVar("--ts-fmt-body"))||1;return Math.max(13,o.label_pt*Math.min(1.35,Math.max(0.85,st)))*Math.max(1,f)}
/* a label beside a point, the look's way (a glass chip or the words with a halo), asked for, not drawn: worldDraw collects every label of
   the frame and wallLabelsDraw places them all at once (world/labels.js: they make room for each other and stay inside the screen) */
function drawWallLabel(e,text,x,y,k,P,alpha,anchor,p){if(alpha<=0||!text)return;var c=e.ctx,pt=wallLabelPt(P);
  c.save();c.font=wallLabelFont(P,pt,k);var tw=c.measureText(text).width;c.restore();
  /* round V7h1: Balloon's Category dot (ts-touch-catdot) before a plate's words: its category's colour, ringed in the plate's ink */
  var padX=10*k,hg=(pt+12)*k,dot=P.label_style==="plate"&&p&&ph.classList.contains("ts-touch-catdot")?pt*0.5*k:0,dg=dot?pt*0.4*k:0,w=(P.label_style==="chip"||P.label_style==="plate"?tw+2*padX:tw+0.6*padX)+dot+dg,lx=anchor==="center"?x-w/2:x;
  if(anchor==="center"&&p&&y+hg/2>(e.H-e.g.oy)/e.sc)y=p.pos.y-(y-p.pos.y);
  WORLD.labels.push({text:text,P:P,k:k,alpha:alpha,p:p,pt:pt,padX:padX,dot:dot,dg:dg,box:{x:lx,y:y-hg/2,w:w,h:hg}})}
/* the category dot (round V7h1): the category's colour, ringed in the ink the plate set (its fillStyle) */
function wallCatDot(c,x,y,q){var ink=c.fillStyle;c.save();c.beginPath();c.arc(x,y,q.dot/2,0,7);c.fillStyle=c32(wallCat(q.p).color,1);c.fill();c.lineWidth=1.5*q.k;c.strokeStyle=ink;c.stroke();c.restore()}
function wallLabelFont(P,pt,k){return(P.label_face==="display"?600:700)+" "+(pt*k)+"px "+themeVar(P.label_face==="display"?"--ts-font-display":"--ts-font-body")}
/* round L1b (the three families): a place's name on the wall is the content family, the story's own words: a paper plate, the display
   face (serif in Premium, Fredoka in Playful), tied to its place; Premium tops it with the motif's small arch tab, Playful draws its edge
   by hand (the same RoughFrame as its panels). A lift (Depth: Layered +1 cm) casts a soft contact shadow under it on the wall. Unity:
   WallLabelView (world-space UI Toolkit): the plate a 9-slice sprite or RoughFrame, the tab a sprite, the shadow a quad at z 0 */
function wallPlateDraw(c,b,q,C,e){var k=q.k,r=b.h/2,post=C.drawn&&q.p&&wallPostOn(q.p);
  if(post)return wallPostDraw(c,b,q,C);
  if(C.lift>0){c.save();c.shadowColor=C.shadow;c.shadowBlur=8*k*e.sc*e.dpr;c.shadowOffsetY=C.lift*2*k*e.sc*e.dpr;c.fillStyle=C.shadow;c.beginPath();c.roundRect(b.x+2*k,b.y+2*k,b.w-4*k,b.h-4*k,r);c.fill();c.restore()}
  /* V7d2, Playful: the plate tinted by its place's kind (the five role tints, the same as the tags), its words the tint's ink */
  var kt=C.drawn&&q.p&&C.kinds?C.kinds[Math.max(0,D.wall.cats.indexOf(wallCat(q.p)))%5]:null;
  c.save();c.fillStyle=kt?kt[0]:C.plate;c.strokeStyle=C.outline;
  if(C.drawn&&C.wobble>0){var pth=new Path2D(shapeRough(b.x,b.y,b.w,b.h,r,(q.p?q.p.id.length:0),Math.min(C.wobble,2)*k));c.fill(pth);c.lineWidth=1.5*k;c.lineJoin="round";c.stroke(pth)}
  else{c.beginPath();c.roundRect(b.x,b.y,b.w,b.h,C.motif==="soft"?r:Math.min(r,6*k));c.fill();
    if(C.motif!=="soft"&&C.tab>0){var tw=Math.min(b.w*0.45,30*k);c.beginPath();c.ellipse(b.x+b.w/2,b.y+0.5,tw/2,C.tab*k,0,Math.PI,0);c.fill()}}
  c.restore();c.fillStyle=kt?kt[1]:C.plateInk}
/* round V7d: the fun touch Sign post (Materials › Balloon): the chosen place's name (the one On tap opened, else the card's) hangs on a
   little wooden sign post, Wood's colours, its words Wood's ink; the other names stay plain paper. Unity: WallLabelView's board a 9-slice
   sprite (the grain), the post and the nails a VectorImage (Import) */
function wallPostOn(p){if(!ph.classList.contains("ts-touch-post"))return false;var cp=typeof pointPlace==="function"&&pointPlace();return!!firstAnswer("world.placeSelected",p)||!!(cp&&cp.id===p.id)}
function wallPostDraw(c,b,q,C){var k=q.k,r=Math.min(b.h/2,5*k),W={wood:themeVar("--ts-mat-wood"),wood2:themeVar("--ts-mat-wood-2"),edge:themeVar("--ts-mat-wood-edge"),ink:themeVar("--ts-mat-wood-ink")},
    pw=4*k,ph2=Math.max(14*k,b.h*0.9),cx=b.x+b.w/2,seed=q.p?q.p.id.length:0;
  c.save();c.lineJoin="round";c.lineWidth=1.5*k;c.strokeStyle=W.edge;
  c.fillStyle=W.wood2;c.beginPath();c.rect(cx-pw/2,b.y+b.h-2*k,pw,ph2);c.fill();c.stroke();   /* the post, behind the board */
  var pth=new Path2D(shapeRough(b.x,b.y,b.w,b.h,r,seed,Math.min(C.wobble,2)*k));c.fillStyle=W.wood;c.fill(pth);c.stroke(pth);
  c.fillStyle=W.edge;[b.x+3.5*k,b.x+b.w-3.5*k].forEach(function(x){c.beginPath();c.arc(x,b.y+b.h/2,1.2*k,0,7);c.fill()});   /* the nails */
  c.restore();c.fillStyle=W.ink}
/* ----- the world container (round V7f2, the V9 study: the world tokens; round V9L2, the developer 06 dec: each client configured in its
   own domain). Every piece put on the wall declares its class in code (the wall panel: On tap's float and the card on the wall; Azu and his
   balloon; the places' markers; their names; the lines; Time's patches) and reads it through ONE resolver, worldClassOf(key), never a
   field of its own:
   - WORLD_DEF: the framework's defaults per class, in code (Unity WorldClasses), never edited by the Editor. A class: turn {mode, cap
     (deg)}; size {cm on the real wall, min and max on the screen, each in its unit: px or % of the screen's width, null = none}; hide
     (under an open control the piece hides, fades or stays); the panel's line (cm, how far from its place it may stand).
   - D.app.world (WP-67: the container is defined on the App tab, App › 1.2.11 In the world; Unity app/world.json): its general rules
     (the screen band's margin, the default turn cap, what a piece does under an open control), a cell per class and Guiding to the place
     (guide: squeezed against the edge from squeeze_m, bursts into the small panel at burst_m, metres on the wall from its anchor).
   - D.wall.world: the same shape, this wall's optional override (Marker Config › 2.5; Unity the wall's world.json): only what differs.
     Who gives way is the one ladder (WORLD_LADDER), never a cell.
   - WORLD_CLIENTS: each client's cell in its own domain's data (the node that edits it: its "In the world" part, editor/world-rows.js
     wcPart); an empty field (null or "") inherits: client › wall › App tab › code (worldClassOf, worldRule).
   Unity: WorldClassEntry, WorldSizeRule, WorldTurnRule, PriorityLadder (Wall/Runtime/Rules/World) ----- */
var WORLD_DEF={
  panel:{turn:{mode:"cap"},size:{cm:60,min:20,min_u:"%",max:60,max_u:"%"},hide:"hide",line_cm:60},
  azu:{turn:{mode:"face"},size:{cm:15,min:64,min_u:"px",max:96,max_u:"px"},hide:"hide"},
  marker:{turn:{mode:"up"},size:{cm:null,min:44,min_u:"px",max:null,max_u:"px"},hide:"hide"},
  label:{turn:{mode:"inherit"},size:{cm:null,min:null,min_u:"px",max:null,max_u:"px"},hide:"hide"},
  line:{turn:{mode:"plane"},size:{cm:0.4,min:1,min_u:"px",max:null,max_u:"px"},hide:"fade"},
  patch:{turn:{mode:"plane"},size:{cm:null,min:null,min_u:"px",max:null,max_u:"px"},hide:"stay"},
  /* round WC-L1 (WP-69, plan D2): a model placed on the wall; data and its row only, its content adapter comes with the 3D media (Unity W10);
     cm null = the model's own width */
  object3d:{turn:{mode:"cap"},size:{cm:null,min:20,min_u:"%",max:60,max_u:"%"},hide:"hide",line_cm:60}};
/* the container's own code defaults: the band's margin (null: the theme's space-4), the turn cap every capped class takes */
var WORLD_RULES_DEF={band:{margin:null},turn:{cap:30},hide:null,guide:{squeeze_m:2,burst_m:4}};
/* a class's empty cell (a client's: D.<owner>.world = worldCell(class); the App tab's and a wall's per class); the panel's has its line too */
function worldCell(cls){var c={turn:{mode:null,cap:null},size:{cm:null,min:null,max:null},hide:null};if(cls==="panel"||cls==="object3d")c.line_cm=null;return c}
/* an empty container layer (the App tab's D.app.world, a wall's D.wall.world): the rules and a cell per class */
function worldLayer(){var cl={};Object.keys(WORLD_DEF).forEach(function(k){cl[k]=worldCell(k)});return{band:{margin:null},turn:{cap:null},hide:null,guide:{squeeze_m:null,burst_m:null},classes:cl}}
D.app.world=worldLayer();D.wall.world=worldLayer();
/* the classes in the table's order: their names and who declares them (passive, the code's) */
var WORLD_CLASSES=[{key:"panel",name:"Wall panel",who:"On tap, the card on the wall"},{key:"azu",name:"Azu + balloon",who:"the tour on the wall"},
  {key:"marker",name:"Marker",who:"the places' points"},{key:"label",name:"Label",who:"the places' names"},{key:"line",name:"Line",who:"routes, strings, leader lines"},
  {key:"patch",name:"Patch",who:"Time's repaints, scenes"},{key:"object3d",name:"3D object",who:"a model placed on the wall (with the 3D media)"}];
/* the clients: key, class, name, their cell's path (in the owner's data), the node and part that edit it, what it is */
var WORLD_CLIENTS=[
  {key:"ontap",cls:"panel",name:"On tap",path:"D.app.onTap.world",node:"2.7",what:"the float beside a tapped place"},
  {key:"cardwall",cls:"panel",name:"The card on the wall",path:"D.card.onWall.world",node:"4.9",what:"the tablet beside its place"},
  {key:"cardline",cls:"line",name:"The card on the wall's line",path:"D.card.onWall.world.line",node:"4.9",what:"from the tablet to its place"},
  {key:"azu",cls:"azu",name:"Azu + balloon",path:"D.guide.azu.world",node:"7.1",what:"the tour on the wall"},
  {key:"markers",cls:"marker",name:"Markers",path:"D.wall.markers.world",node:"2.4",what:"the places' points"},
  {key:"labels",cls:"label",name:"Labels",path:"D.wall.labels.world",node:"2.3",what:"the places' names"},
  {key:"patches",cls:"patch",name:"Time's patches",path:"D.wall.time.patches.world",node:"3.1.4",what:"repaints and scenes on the tiles"}];
/* the lines that keep their own home (no cell of the Line class yet: their look is their owner's, the skin the style's) */
var WORLD_LINES=[{name:"On tap's line",node:"2.7",at:"its look: Compose › Line; its widths: Line widths"},{name:"The labels' leader lines",node:"2.5",at:"Displacement (Unity's)"},
  {name:"The balloon's string",node:"7.2",at:"In the world"},{name:"Routes on the wall",node:"6.1",at:"each route's line"}];
function worldClient(key){for(var i=0;i<WORLD_CLIENTS.length;i++)if(WORLD_CLIENTS[i].key===key)return WORLD_CLIENTS[i];return null}
/* the levels an empty field falls through, highest first (WP-67) */
var WORLD_LEVELS=["client","wall","app","code"];
/* a general rule (path in the rules: "band.margin", "turn.cap", "hide", "guide.squeeze_m", "guide.burst_m") as it reads from a level
   down: the wall's, the App tab's, the code's */
function worldRule(path,from){var i=WORLD_LEVELS.indexOf(from||"wall"),v=function(x){return x!=null&&x!==""},g=function(o){return path.split(".").reduce(function(a,k){return a==null?a:a[k]},o)},
    a=i<=1?g(D.wall.world):null,b=i<=2?g(D.app.world):null;return v(a)?a:v(b)?b:g(WORLD_RULES_DEF)}
/* Guiding to the place (AT-34..43): squeezed against the screen's edge from squeeze_m, burst into the small panel at burst_m (metres on
   the wall from the anchor; burst always past squeeze, else the code's pair) */
function worldGuide(){var s=+worldRule("guide.squeeze_m"),b=+worldRule("guide.burst_m");return b>s&&s>0?{squeeze_m:s,burst_m:b}:{squeeze_m:WORLD_RULES_DEF.guide.squeeze_m,burst_m:WORLD_RULES_DEF.guide.burst_m}}
/* the one resolver: a client's class as it reads now (key: a client's key; a class's key = the layers over the code, no client).
   from: the level it reads from (the Editor's greyed value): true or "wall" = without the client's own cell, "app" = without the wall's
   override too, "code" = the code alone */
function worldClassOf(key,from){var c=worldClient(key),cls=c?c.cls:key,d=WORLD_DEF[cls],lv=WORLD_LEVELS.indexOf(from===true?"wall":from||"client"),
    own=c&&lv<=0?getPath(c.path)||{}:{},Wl=lv<=1&&D.wall.world||{},Ap=lv<=2&&D.app.world||{},wc=(Wl.classes||{})[cls]||{},ac=(Ap.classes||{})[cls]||{},
    v=function(a,b){return a!=null&&a!==""?a:b},f=function(g){return v(g(own),v(g(wc),g(ac)))},T=function(x){return x.turn||{}},Z=function(x){return x.size||{}},rf=WORLD_LEVELS[Math.max(1,lv)];
  return{cls:cls,client:c?c.key:null,turn:{mode:v(f(function(x){return T(x).mode}),d.turn.mode),cap:+v(f(function(x){return T(x).cap}),worldRule("turn.cap",rf))},
    size:{cm:v(f(function(x){return Z(x).cm}),d.size.cm),min:v(f(function(x){return Z(x).min}),d.size.min),min_u:d.size.min_u,max:v(f(function(x){return Z(x).max}),d.size.max),max_u:d.size.max_u},
    hide:v(f(function(x){return x.hide}),v(worldRule("hide",rf),d.hide)),line_cm:+v(f(function(x){return x.line_cm}),d.line_cm!=null?d.line_cm:WORLD_DEF.panel.line_cm)||WORLD_DEF.panel.line_cm}}
/* the fields a client changed (its cell's set values, by name), for 2.5's read-only list */
function worldChanged(key){var c=worldClient(key);return worldCellChanged(c&&getPath(c.path)||{},c.cls)}
/* a cell's set values, by name (a client's, or a class's on the App tab or a wall) */
function worldCellChanged(own,cls){var out=[],set=function(x){return x!=null&&x!==""};own=own||{};
  if(own.turn&&set(own.turn.mode))out.push("turn: "+own.turn.mode);if(own.turn&&set(own.turn.cap))out.push("turn up to "+own.turn.cap+"°");
  var z=own.size||{},u=WORLD_DEF[cls].size;if(set(z.cm))out.push(z.cm+" cm");if(set(z.min))out.push("at least "+z.min+(u.min_u==="%"?" %":" px"));if(set(z.max))out.push("at most "+z.max+(u.max_u==="%"?" %":" px"));
  if(set(own.hide))out.push(own.hide+" under controls");if(set(own.line_cm))out.push("line "+own.line_cm+" cm");return out}
/* the one ladder: an open panel › Azu › the markers › the labels; lines and patches never move. Among markers their level decides
   (places.js levelRank); a tie: the lower priority gives way (Unity's default lower_priority_only, V9 §5) */
var WORLD_LADDER=["panel","azu","marker","label"];
/* does class a give way to class b? lines and patches never move; a class off the ladder gives way to nobody */
function worldGivesWay(a,b){var i=WORLD_LADDER.indexOf(a),j=WORLD_LADDER.indexOf(b);return i>=0&&j>=0&&i>j}
/* the classes a class gives way to, by name (the read-only ladder) */
function worldGivesWayTo(a){var i=WORLD_LADDER.indexOf(a);if(i<0)return"never moves";if(i===0)return"nobody (it is the focus)";
  return WORLD_LADDER.slice(0,i).map(function(k){return WORLD_CLASSES.filter(function(c){return c.key===k})[0].name}).join(", ")}
/* the camera's horizontal field of view (deg) the size rule assumes (a phone's main camera, ~64; Unity: the AR camera's own) */
var WORLD_FOV_DEG=64;
/* the share of the screen's width cm on the real wall take at d metres (pure; Unity WorldSizeRule): 60 cm at 1 m = 0.48 */
function worldSizeFrac(cm,d){return cm/100/(Math.max(0.05,d)*2*Math.tan(WORLD_FOV_DEG/2*Math.PI/180))}
/* a size between a class's min and max on a screen W px wide (px or % of W) */
function worldClamp(px,z,W){var lim=function(v,u){return v==null||v===""?null:u==="%"?v/100*W:+v},lo=lim(z.min,z.min_u),hi=lim(z.max,z.max_u);
  if(hi!=null)px=Math.min(px,hi);if(lo!=null)px=Math.max(px,lo);return px}
/* a client's (or a class's) size on a screen W px wide at d metres, its min and max applied */
function worldSizePx(k,d,W){var z=worldClassOf(k).size;return worldClamp(worldSizeFrac(+z.cm||0,d)*W,z,W)}
/* how far a client's piece turns toward the camera, seen at yaw deg (pure; Unity WorldTurnRule): cap = up to its cap, face / up = all the
   way, plane = none, inherit = its marker's (null) */
function worldTurn(yaw,k){var t=worldClassOf(k).turn;if(t.mode==="cap"){var c=Math.abs(+t.cap||0);return Math.max(-c,Math.min(c,yaw))}return t.mode==="face"||t.mode==="up"?yaw:t.mode==="plane"?0:null}
/* the visitor's distance to the wall (m), as the camera sees it: where 1 cm of the real wall is this many px (the Lab's camera has no
   depth: its zoom stands in for walking closer). Lab only: LAB.wpDist (the console's scenes) sets a distance */
function worldDistance(){if(LAB.wpDist)return LAB.wpDist;var g=camGeom(),pxcm=modelWallCm()*g.dw/D.wall.plane.w;return ph.offsetWidth/(pxcm*100*2*Math.tan(WORLD_FOV_DEG/2*Math.PI/180))}

/* ----- the one free band (round V7f2, V9; Unity ScreenBandRule): the screen less its margin, the top row (the search, the route's strip, a
   notice docked under the search), the bar at the foot (or its rail at the side) and every open control low on the screen. Every class
   reads it: the names keep inside it (wallLabelsDraw), the wall panel's solver (world/wall-panel.js), Azu's balloon (world/world-tour.js),
   the time control and the chips over the wall. Every open control (the Mini, the sheets, the guide's panel, the media pop-out, the stop
   question, the dock, the tour's words: WORLD_CONTROLS) hides what its class hides under it (worldUnderControl, worldHideUnder). Round V1d-V7f1's rule,
   now one function. m: the margin (px, the space-4 token by default). -> {x0, y0, x1, y1, foot (px under y1), controls [{l,t,w,h}]} in the
   phone's px; o.units: a world frame e -> the band in wall units ----- */
var WORLD_CONTROLS=".cmini,.tc--menu,.mpop,.ph.stop-asking .gstopask,.gbmenu.gb-sheet,.gdock,.gtele";
var WC_CACHE={t:-1,rects:[]};
/* the open controls' rects (phone px), read once a frame */
function worldControls(){var t=performance.now();if(t-WC_CACHE.t>12){WC_CACHE.t=t;WC_CACHE.rects=[].filter.call(ph.querySelectorAll(WORLD_CONTROLS),function(el){return el.getClientRects().length}).map(phRect)}return WC_CACHE.rects}
/* an open control ending below this share of the screen's height stands low: it bounds the band from below (Unity ScreenBandRule.LowShare) */
var WORLD_LOW_SHARE=0.6;
function worldBand(o){o=o||{};var W=ph.offsetWidth,H=ph.offsetHeight,wm=worldRule("band.margin"),m=o.m!=null?o.m:wm!=null&&wm!==""?+wm:(parseFloat(themeVar("--ts-space-4"))||16),gap=parseFloat(themeVar("--ts-space-2"))||8,
    top=m,bot=H-m,right=W-m,C=worldControls();
  [".mainc .mn-top",".wstrip",".ts-sysdock--top"].forEach(function(s){var el=ph.querySelector(s);if(!el||!el.getClientRects().length)return;var b=phRect(el);if(b.h)top=Math.max(top,b.t+b.h+gap)});
  /* round V4: a bar that stands as a rail (a landscape phone: taller than wide) bounds the band at its side, else from below */
  var br=ph.querySelector(".mainc .mn-bar");if(br&&br.getClientRects().length){var bb=phRect(br);if(bb.h>bb.w)right=Math.min(right,bb.l-gap);else if(bb.h)bot=Math.min(bot,bb.t-gap)}
  /* an open control standing on the foot (the Mini, a sheet, the guide's panel, the pop-out over the Mini) bounds it from below */
  C.forEach(function(b){if(b.t+b.h>H*WORLD_LOW_SHARE)bot=Math.min(bot,b.t-gap)});bot=Math.max(top,bot);
  var r={x0:m,y0:top,x1:right,y1:bot,foot:H-bot,controls:C},e=o.units;
  return e?{x0:(r.x0-e.g.ox)/e.sc,x1:(r.x1-e.g.ox)/e.sc,y0:(r.y0-e.g.oy)/e.sc,y1:(r.y1-e.g.oy)/e.sc}:r}
/* a point (phone px) under an open control, its touch target round it (a marker's box) */
function worldUnderControl(x,y){var r=Math.max(22,(parseFloat(themeVar("--ts-touch-target"))||44)/2);return worldControls().some(function(b){return x+r>b.l&&x-r<b.l+b.w&&y+r>b.t&&y-r<b.t+b.h})}
/* a box (phone px) meeting an open control */
function worldBoxUnder(b){return worldControls().some(function(c){return b.l<c.l+c.w&&b.l+b.w>c.l&&b.t<c.t+c.h&&b.t+b.h>c.t})}
/* a marker under an open control hides (the Marker class hides; the open panel's own anchor never: world/wall-panel.js) */
on("world.placeMarker",function(p){if(worldClassOf("markers").hide!=="hide")return;var P=worldToScreen(p.pos.x,p.pos.y);if(worldUnderControl(P.x,P.y)&&!firstAnswer("world.anchorOf",p.id))return"hide"});
on("miniPaint.after",function(){WC_CACHE.t=-1;if(typeof worldKick==="function")worldKick()});
/* round V7f1: the pieces drawn over the wall in the page (the pointers' chips, a model's name, a reconstruction label, the names' plates)
   hide under an open control too, never peeking through its glass; a control's own pieces stay. Unity: the same rects against those
   elements' world bounds */
var WORLD_UNDER=".mn-ptr,.ts-model-wall__label,.ts-recon";
function worldHideUnder(){WC_CACHE.t=-1;var pb=typeof wpOpenBox==="function"&&typeof cwOn==="function"&&cwOn()?wpOpenBox():null,ln=pb&&typeof wpOpenLine==="function"?wpOpenLine():null;
  [].forEach.call(ph.querySelectorAll(WORLD_UNDER),function(el){if(el.closest(WORLD_CONTROLS))return;var b=phRect(el);
    /* round V7f2: the ladder: a label gives way to the open wall panel too; round V7d3: and to its line (a chip or a model's name it crosses) */
    el.classList.toggle("ws-under",worldBoxUnder(b)||!!pb&&worldGivesWay("label","panel")&&(b.l<pb.l+pb.w&&b.l+b.w>pb.l&&b.t<pb.t+pb.h&&b.t+b.h>pb.t||!!ln&&wpSegHits(ln,b,2)))})}
["miniPaint.after","fabLayer.after","camPaint.after","renderPhone.after"].forEach(function(ev){on(ev,function(){setTimeout(worldHideUnder,0)})});
/* every label of the frame, placed (D.wall.displacement), then drawn, with its leader line when it moved */
/* the places a phone rect covers (round P9.4, one rule for every chrome that keeps off the places: the ✦ and Azu, world/guide-button.js;
   a playing file's label, world/wall-hosts.js): a shown place's marker (a touch target round its point) or its name as placed this frame
   (WORLD.placed, in the phone's px). a = {l, t, w, h} (phRect), m the gap kept (px). Returns the places' ids, each once. Unity: the same
   check over the markers' and labels' screen rects (MarkerOverlapResolver's output) */
/* marksOnly (round V1d): the markers alone (Azu's home: the names already keep off him, world/wall-welcome.js wlAzuBoxes) */
function worldPlacesUnder(a,m,marksOnly){m=m==null?4:m;var r=Math.max(22,(parseFloat(themeVar("--ts-touch-target"))||44)/2),out=[];
  D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow()))return;var P=worldToScreen(p.pos.x,p.pos.y);if(P.x+r>a.l-m&&P.x-r<a.l+a.w+m&&P.y+r>a.t-m&&P.y-r<a.t+a.h+m&&out.indexOf(p.id)<0)out.push(p.id)});
  if(!marksOnly)(WORLD.placed||[]).forEach(function(L){if(L.hidden)return;if(L.x+L.w>a.l-m&&L.x<a.l+a.w+m&&L.y+L.h>a.t-m&&L.y<a.t+a.h+m&&out.indexOf(L.id)<0)out.push(L.id)});return out}
function wallLabelsDraw(e){var L0=WORLD.labels;WORLD.labels=[];WORLD.placed=[];if(!L0.length)return;var o=D.wall.displacement,u=1/e.sc,c=e.ctx,C=worldColours();
  var items=L0.map(function(q,i){return{id:q.p?q.p.id:"l"+i,x:q.box.x,y:q.box.y,w:q.box.w,h:q.box.h,ax:q.p?q.p.pos.x:q.box.x,ay:q.p?q.p.pos.y:q.box.y,r:q.P.size_pt/2*q.k,pri:q.p?levelRank(q.p):LEVEL_RANK_NONE}});
  var obs=items.filter(function(it,i){return L0[i].p&&placePresence(L0[i].p)!=="region"}).map(function(it){return{id:it.id,x:it.ax,y:it.ay,r:it.r}}).concat(modelWallBoxes(),wlAzuBoxes(),pipe("world.labelChrome",[],e));
  var res=labelsPlace(items,obs,worldBand({m:6,units:e}),o,u,{x0:-e.g.ox/e.sc,x1:(e.W-e.g.ox)/e.sc,y0:-e.g.oy/e.sc,y1:(e.H-e.g.oy)/e.sc});
  // round P10.6 (call 137 b): a feature reads where the labels landed (the welcome: a label with no free spot beside Azu moves Azu)
  emit("wall.labelsPlaced",items,res,obs);
  L0.forEach(function(q,i){var r=res[i],P=q.P,k=q.k,b={x:r.x,y:r.y,w:q.box.w,h:q.box.h},y=b.y+b.h/2;WORLD.placed.push({fam:P.label_style==="plate"?{family:"content",ground:"paper",face:P.label_face==="display"?"display":"body",shape:C.drawn&&C.wobble>0?"drawn":C.motif==="soft"?"pill":"arch"}:null,id:items[i].id,text:q.text,x:(b.x*e.sc+e.g.ox),y:(b.y*e.sc+e.g.oy),w:b.w*e.sc,h:b.h*e.sc,hidden:r.hidden,off:!!r.off,moved:r.moved,
      /* round L1c: its ink and its words' size on the phone, for the contrast walk (components/ds-scenes.js) */
      ink:P.label_style==="plate"||P.label_style==="chip"?C.labelInk:C.mode==="light"?c32(WALL_ART.under,1):c32(WALL_ART.white,1),px:q.pt*k*e.sc,
      /* round V1d: the words' own box (the plate's or chip's padding off; the halo text's smaller lead), for the contrast walk */
      tb:(function(){var px=q.pt*k*e.sc,pl=P.label_style==="plate"||P.label_style==="chip"?q.padX:q.padX*0.3,dd=(q.dot||0)+(q.dg||0);return{x:(b.x+pl+dd)*e.sc+e.g.ox,y:y*e.sc+e.g.oy-px/2,w:(b.w-2*pl-dd)*e.sc,h:px}})()});
    /* round V7f2: a name meeting an open control hides (the Label class hides under controls: one band rule, never a corner peeking out) */
    var L1=WORLD.placed[WORLD.placed.length-1];if(!r.hidden&&worldClassOf("labels").hide==="hide"&&worldBoxUnder({l:L1.x,t:L1.y,w:L1.w,h:L1.h}))r.hidden=L1.hidden=true;if(r.hidden)return;
    c.save();c.globalAlpha=q.alpha;
    if(o.enabled&&o.leader_lines_enabled&&q.p&&r.moved>o.leader_line_min_distance_px){var tx=Math.max(b.x,Math.min(b.x+b.w,q.p.pos.x)),ty=Math.max(b.y,Math.min(b.y+b.h,q.p.pos.y));
      c.save();c.globalAlpha=q.alpha*o.leader_line_opacity;c.strokeStyle=C.labelInk;c.lineWidth=1.2*k;if(o.leader_line_style==="dashed")c.setLineDash([3*k,3*k]);c.beginPath();c.moveTo(q.p.pos.x,q.p.pos.y);
      if(o.leader_line_style==="elbow")c.lineTo(q.p.pos.x,ty);c.lineTo(tx,ty);c.stroke();c.restore()}
    c.font=wallLabelFont(P,q.pt,k);c.textBaseline="middle";
    if(P.label_style==="plate"){wallPlateDraw(c,b,q,C,e);if(q.dot)wallCatDot(c,b.x+q.padX+q.dot/2,y,q);if(!LAB.inkHide)c.fillText(q.text,b.x+q.padX+(q.dot?q.dot+q.dg:0),y+0.5*k)}
    else if(P.label_style==="chip"){c.save();c.shadowColor=c32(WALL_ART.black,0.25);c.shadowBlur=6*k*e.sc*e.dpr;c.shadowOffsetY=1.5*k*e.sc*e.dpr;c.fillStyle=C.label;c.beginPath();c.roundRect(b.x,b.y,b.w,b.h,b.h/2);c.fill();c.restore();
      c.fillStyle=C.labelInk;if(!LAB.inkHide)c.fillText(q.text,b.x+q.padX,y+0.5*k)}
    else{c.lineJoin="round";c.lineWidth=4*k;c.strokeStyle=C.mode==="light"?c32(WALL_ART.white,0.92):c32(WALL_ART.night,0.85);c.strokeText(q.text,b.x+q.padX*0.3,y);c.fillStyle=C.mode==="light"?c32(WALL_ART.under,1):c32(WALL_ART.white,1);if(!LAB.inkHide)c.fillText(q.text,b.x+q.padX*0.3,y)}
    c.restore()})}

/* ----- a tap on the wall: the place under the finger (a point within half the touch target, else the smallest region it falls in) ----- */
function worldHit(sx,sy){var best=null,bd=1e9,tt=(parseFloat(themeVar("--ts-touch-target"))||48)/2,w=worldFromScreen(sx,sy),pl=D.wall.plane;
  var hid=function(p){var t=firstAnswer("world.placeTime",p,performance.now()/1000);return!!t&&t.a<0.5};
  D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow())||hid(p))return;var pres=placePresence(p);if(pres!=="region"){var s=worldToScreen(p.pos.x,p.pos.y),d=Math.hypot(s.x-sx,s.y-sy);if(d<=tt&&d<bd){bd=d;best=p}}});
  if(best)return best;var area=1e12;
  D.wall.pois.forEach(function(p){if(!scopeShown(p,scopeNow())||placePresence(p)==="point"||hid(p))return;p.world.shapes.forEach(function(sh){var g=wallShape(sh,pl.pxcm);if(!g.closed||!wallInside(g.pts,w.x,w.y))return;var b=wallBox(g.pts),a=(b.x1-b.x0)*(b.y1-b.y0);if(a<area){area=a;best=p}})});
  return best}
/* a tap is a move under 10 px (BLOCKS_MAP's fixed rule): a drag of the wall never taps a place */
var worldDown=null;
ph.addEventListener("pointerdown",function(e){worldDown={x:e.clientX,y:e.clientY}},true);
/* round P10.1: a feature may answer a tap first (world.tap: a route's stop tapped is a jump, another place a detour, a bead of the route's
   line Continue: world/wall-route.js, world/route-way.js), also during a tour; else no tap during a tour, as before */
ph.addEventListener("click",function(e){if(!worldOn()||ui.stop!=="closed"||overlayOn("ask"))return;var t=e.target;if(!(t===document.getElementById("camera")||t.id==="world"||t.closest("#wall")&&!t.closest(".mk")))return;
  if(worldDown&&Math.hypot(e.clientX-worldDown.x,e.clientY-worldDown.y)>=10)return;
  var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,sx=(e.clientX-r.left)/q,sy=(e.clientY-r.top)/q,p=worldHit(sx,sy);
  if(firstAnswer("world.tap",p,sx,sy)===true){e.stopPropagation();return}if(G.on)return;
  if(p)tapOpen(p.id);else if(ui.tap)tapClose();e.stopPropagation()},true);

/* ----- the phone: the layer follows every paint and every camera move; a profile change (mode, motion) redraws ----- */
on("renderPhone.after",function(){var was=WORLD.on;WORLD.on=worldOn();if(WORLD.on&&!was)worldReveal();else worldKick()});
on("camPaint.after",function(){worldKick()});
on("profileChanged",function(){worldKick()});
on("configChanged",function(){worldKick()});
/* without a network (services/offline.js, round L2c): the wall is on the phone */
offlineFormDef("wall",{name:"The wall, the markers, the cards and their pictures",owner:"world/world.js",screens:["main","explore","card"],forms:{}});
