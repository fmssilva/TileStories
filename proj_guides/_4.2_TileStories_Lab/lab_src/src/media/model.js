/* 3D (merge P5.1, call 58 c, MEDIA_MAP §2.1; the merge plan §5 call 14's media line): ONE 3D component, its hosts never changing it:
   - inline: the card's 3D Model block (a 4:3 Media frame) and its page; a horizontal drag turns it, a pinch zooms (the look's
     Visitor may turn / zoom), Auto-spin turns it slowly until a touch and again 2 s after (TurntableRule: 12°/s); a vertical drag
     scrolls the card;
   - full screen: the screen "model" (always dark: the viewer's rule), opened by the inline host's ⤢ and by On tap's 3D button; a drag
     turns it both ways (pitch held ±80°);
   - the wall: the model stands at its place on the wall (W's "3D here", B's "See it in the room"): a use of the look kind "model on
     wall" (core/effects.js: Stands, The lost building rises; Library › 5.2), on its place (Places › the POI › On the wall, 3.3.5), its
     placement naming the card block by its key and its height; a drag turns it, yaw only and upright (a fixed rule on the wall); its
     look says whether the visitor may turn it. Its rise (a clip rising through the model, then it stands) plays when the wall shows
     it, through effectResolve and the gate: Calm a fade, Reduced the model shown at once.
   ONE configuration, the card's 3D Model block (b.c: the model, its fallback picture, the start yaw, Show it on the wall; Places › 3.3.7, its block's foldout
   Media); On tap and the wall read it by its key (MEDIA_MAP decision 2), and ONE turntable state per block key, so a turn in the card
   carries to the full screen and the wall. Drawn by the stage (media/stage.js): one renderer, each host a canvas, on demand. Until the
   model is ready (and always in the self-test) the host shows the block's fallback picture; a model that fails says so on its row (3.3.7).
   Unity: ModelTurntableBlockView + CardPreviewStage (inline, its takeover display the full screen, a RenderTexture), ArPlacementService
   (the wall, a URP mesh at the POI), TurntableRule, ModelFitRule; PROPOSED fields start_yaw, on_wall on model_3d, the look kind. */

/* the models are records of the Media Library (core/media.js, kind "model": Unity's sample arch, a stand-in until a heritage model is
   made, the merge plan §5 item 14); build.py copies its file to assets/media/ with its .glb.js. A model moves, so its record names its
   still: the picture every host shows while the model loads, where it cannot load, and in a still capture */
/* TurntableRule's numbers: the spin's speed, its resume after a touch, the zoom's and the pitch's ranges */
var MODEL_SPIN=12,MODEL_RESUME=2000,MODEL_ZOOM=[1,3],MODEL_PITCH=80,MODEL_SPIN_TICK=0.05;
/* ModelFitRule, as a distance from the model's bounding sphere: Yaw safe (whole as it turns), Sphere (the sphere touches the frame), At
   rest (its box as it rests, closer), Visible (a scan sized to what is seen, closer still) */
var MODEL_FIT={yaw:1.08,sphere:1,rest:0.86,visible:0.74};
/* ----- the rules (pure) ----- */
/* a drag of dx, dy px turns the model: half a degree a px, the yaw wrapping 0-360, the pitch held ±80 (none on the wall: yaw only) */
function modelTurn(st,dx,dy,yawOnly){var y=((st.yaw+dx*0.5)%360+360)%360,p=yawOnly?st.pitch:Math.max(-MODEL_PITCH,Math.min(MODEL_PITCH,st.pitch+dy*0.5));return{yaw:y,pitch:p,zoom:st.zoom}}
/* a wheel step (or a pinch's ratio) zooms, held 1-3 */
function modelZoomBy(st,f){return{yaw:st.yaw,pitch:st.pitch,zoom:Math.max(MODEL_ZOOM[0],Math.min(MODEL_ZOOM[1],st.zoom*f))}}
/* the rise's clip at time t of d seconds: how much of the model is shown (0-1, eased out); d 0: all of it */
function modelRiseAt(t,d){if(!(d>0))return 1;var k=Math.max(0,Math.min(1,t/d));return 1-Math.pow(1-k,3)}
/* (80 → 100 % · The map, step 0) the sink's clip shown at t of d seconds: an ease-in-out from 1 to 0, so the model is seen going down
   over the whole sink (the rise's ease-out played backwards kept it standing until its last tenths, then dropped it at once) */
function modelSinkAt(t,d){if(!(d>0))return 0;var k=Math.max(0,Math.min(1,t/d));return 1-k*k*(3-2*k)}

/* ----- the configuration: the card's 3D Model block, by its key ----- */
/* a point's card (the open point's is D.poi's) */
function modelCard(pointId){var cur=ui.m&&ui.m.poi||"painting";return pointId&&pointId!==cur&&POINTS[pointId]?POINTS[pointId].card||[]:D.poi.card}
/* a point's 3D Model block (by its key when one is named), else null */
function modelBlockOf(pointId,key){return modelCard(pointId).filter(function(b){return b.kind==="model_3d"&&(!key||b.id===key)})[0]||null}
/* one configuration over the element's sample: {key, point, model, fallback, start_yaw, on_wall} */
function modelCfg(c,pointId){c=c||{};var pt=pointId||c.point||(ui.m&&ui.m.poi)||"painting",b=c.model?null:modelBlockOf(pt,c.key);if(b)c=Object.assign({key:b.id},b.c||{});
  return{key:c.key||"demo",point:pt,model:c.model||"media:azulejo_arch",start_yaw:+c.start_yaw||0,on_wall:c.on_wall||"on"}}
function modelEntry(ref){var r=mediaRec(ref);return r&&r.kind==="model"?{id:r.id,name:r.name,glb:r.file}:null}
/* the still a model's hosts show under it (its record's) */
function modelStill(cfg){var r=mediaRec(cfg.model);return r&&r.still||""}
/* the one turntable state of a block (its hosts share it): {yaw, pitch, zoom, touched} */
var MODEL_STATE={};
function modelState(cfg){var s=MODEL_STATE[cfg.key];if(!s||s.start!==cfg.start_yaw||s.model!==cfg.model)s=MODEL_STATE[cfg.key]={yaw:cfg.start_yaw,pitch:0,zoom:1,touched:0,start:cfg.start_yaw,model:cfg.model};return s}
/* why a host shows its fallback picture now ("" when the model is drawn): the self-test, loading, or the failure in words */
var MODEL_WHY={};

/* ----- drawing: a scene per model (parsed once, media/stage.js), the camera fitted to the model's sphere (Yaw safe) ----- */
var MODEL_SCENES={};
function modelScene(id){var m=modelEntry(id);if(!m)return Promise.reject(new Error("no model "+id));
  return MODEL_SCENES[id]||(MODEL_SCENES[id]=stageModel(m).then(function(g){var T=STAGE.T,sc=new T.Scene(),root=new T.Group(),mdl=g.scene;
    sc.add(new T.HemisphereLight(0xffffff,0x8a7a66,1.6));var d=new T.DirectionalLight(0xffffff,1.4);d.position.set(-1.5,2.5,3);sc.add(d);
    var box=new T.Box3().setFromObject(mdl),c=box.getCenter(new T.Vector3()),sz=box.getSize(new T.Vector3());mdl.position.sub(c);root.add(mdl);sc.add(root);
    return{scene:sc,root:root,r:sz.length()/2,h:sz.y,cam:new T.PerspectiveCamera(30,1,0.01,100),clip:new T.Plane(new T.Vector3(0,-1,0),0)}}).catch(function(e){delete MODEL_SCENES[id];throw e}))}
/* draw one host: its canvas, the configuration, the state (the camera fitted to the narrower of its two fields of view: a tall full
   screen fits the model across); o.wall: upright, seen from a little above; o.rise: the clip shown (0-1) */
function modelPaint(cv,cfg,st,o){o=o||{};return modelScene(cfg.model).then(function(Sn){if(!cv.isConnected||!stageFit(cv))return;var T=STAGE.T,R=stageRenderer(),pitch=o.wall?8:st.pitch,
    host=cv.closest("[data-m3d]"),fit=MODEL_FIT[o.wall?"yaw":host&&host.dataset.fit||"yaw"]||1,half=Math.min(15,Math.atan(Math.tan(15*Math.PI/180)*cv.width/cv.height)*180/Math.PI),dist=Sn.r/Math.sin(half*Math.PI/180)*fit/(o.wall?1:st.zoom),a=pitch*Math.PI/180;
  Sn.root.rotation.set(0,st.yaw*Math.PI/180,0);Sn.cam.aspect=cv.width/cv.height;Sn.cam.position.set(0,Math.sin(a)*dist,Math.cos(a)*dist);Sn.cam.lookAt(0,0,0);Sn.cam.updateProjectionMatrix();
  var f=o.rise==null?1:o.rise;Sn.clip.constant=-Sn.h/2+Sn.h*f+1e-4;R.clippingPlanes=f<1?[Sn.clip]:[];stageDraw(cv,Sn.scene,Sn.cam);R.clippingPlanes=[];
  if(host)host.classList.add("ts-model--ready");MODEL_WHY[cfg.key]=""})}
/* every host canvas in the phone, drawn (a fallback stays where the model cannot be: the self-test never loads three.js) */
function modelMountAll(onlyNew){ph.querySelectorAll("canvas[data-m3dcv]").forEach(function(cv){var host=cv.closest("[data-m3d]"),cfg=modelCfg(JSON.parse(host.dataset.cfg||"{}"));
  if(!stageNear(host)||onlyNew&&host.classList.contains("ts-model--ready"))return;
  if(isSelfTest()){MODEL_WHY[cfg.key]="the self-test shows the fallback picture";return}if(!MODEL_WHY[cfg.key])MODEL_WHY[cfg.key]="loading";
  modelPaint(cv,cfg,modelState(cfg)).catch(function(e){MODEL_WHY[cfg.key]="the model did not load ("+String(e&&e.message||e)+")";if(ed.querySelector('[data-fo="pl:m3d"]'))renderEditorLater()})});
  modelSpinKick()}
STAGE_MOUNTS.push(modelMountAll);
/* redraw every host of one block (a turn, a zoom, a spin tick) */
function modelRedraw(key){ph.querySelectorAll('[data-m3d] canvas[data-m3dcv]').forEach(function(cv){var cfg=modelCfg(JSON.parse(cv.closest("[data-m3d]").dataset.cfg||"{}"));if(cfg.key===key&&!isSelfTest())modelPaint(cv,cfg,modelState(cfg)).catch(function(){})});
  modelWallPaint(key)}

/* ----- the component's frame (inline and full screen): the fallback picture under the canvas, the hint, ⤢ inline ----- */
function modelHtml(cfg,o,host){o=o||{};var full=host==="full",lab=TXT(o.rotate==="off"?"model_look":"model_3d_hint");
  var over='<canvas class="ts-model__cv" data-m3dcv="1" aria-hidden="true"></canvas><span class="ts-model__hint">'+compHtml("badge",{text:lab,tag:true})+'</span>';
  var attrs=' data-m3d="'+host+'" data-media="'+esc(mediaId(cfg.model)||"")+'" data-cfg="'+esc(JSON.stringify({key:cfg.key,point:cfg.point}))+'" data-rotate="'+(o.rotate||"on")+'" data-zoom="'+(o.zoom||"on")+'" data-spin="'+(o.spin||"on")+'" data-fit="'+(o.fit||"yaw")+'" data-start="'+cfg.start_yaw+'" data-onwall="'+cfg.on_wall+'" data-model="'+esc(cfg.model)+'" role="img" aria-label="'+TXH("model_name")+'"';
  return compHtml("media",{cls:"ts-model ts-model--"+host,attrs:attrs,pic:'<img class="ts-model__fallback" alt="" src="'+mediaSrc(modelStill(cfg))+'">',over:over,fill:full,wide:!full,
    tag:full?"":kindName("model_3d"),control:full?"":"expand",ctl:{aria:TXT("model_full"),attrs:' data-m3dfull="1"'}})}
/* the element kind model_3d draws the component (its look the element's style; its configuration the block's, by its key) */
on("renderEl.answer",function(a){if(a.kind!=="model_3d")return;var c=a.c&&Object.keys(a.c).length?a.c:null,h=modelHtml(modelCfg(c),a.style&&a.style.o,"inline");return a.still?h:wrapMv(h,entranceOf(a.style||{}),a.i)});
on("renderPhone.after",function(){modelMountAll();modelWallPlace()});

/* ----- Auto-spin: the inline host turns slowly while in view, untouched for 2 s; never under Calm or Reduced (an ambient loop the
   visitor did not start: the motion service) ----- */
var MODEL_SPINNING=0;
function modelSpinKick(){if(!MODEL_SPINNING&&!isSelfTest())MODEL_SPINNING=requestAnimationFrame(modelSpinTick)}
function modelSpinTick(now){MODEL_SPINNING=0;if(motionOf("ambient loop")!=="play"){modelSpinTick.at=0;return}
  /* a spin tick every 1/20 s, not every frame (the stage draws on demand: one render a tick) */
  var any=false,last=modelSpinTick.at||now,dt=Math.min(0.2,(now-last)/1000),tick=!modelSpinTick.at||dt>=MODEL_SPIN_TICK;if(tick)modelSpinTick.at=now;
  ph.querySelectorAll('[data-m3d="inline"].ts-model--ready[data-spin="on"]').forEach(function(h){var r=h.getBoundingClientRect(),sb=scr.getBoundingClientRect();if(r.bottom<sb.top||r.top>sb.bottom||ui.view!=="main"||ui.stop==="closed"||ui.stop==="peek")return;
    var cfg=modelCfg(JSON.parse(h.dataset.cfg)),st=modelState(cfg);any=true;if(!tick||performance.now()-st.touched<MODEL_RESUME)return;st.yaw=(st.yaw+MODEL_SPIN*dt)%360;modelPaint(h.querySelector("canvas"),cfg,st).catch(function(){})});
  if(any)MODEL_SPINNING=requestAnimationFrame(modelSpinTick);else modelSpinTick.at=0}

/* ----- the gestures: a drag turns (inline: across only, the card scrolls on a vertical move; full screen: both ways; the wall: yaw
   only), the wheel zooms (not on the wall) ----- */
ph.addEventListener("pointerdown",function(e){var h=e.target.closest&&e.target.closest("[data-m3d],[data-m3dwall]");if(!h||e.target.closest("button"))return;
  var wall=!!h.dataset.m3dwall,cfg=wall?modelWallCfg(h.dataset.m3dwall):modelCfg(JSON.parse(h.dataset.cfg||"{}")),may=h.dataset.rotate!=="off";if(!cfg||!may)return;
  /* a drag on the wall's model turns it (the wall's own pan leaves .ts-model-wall alone: world/wall.js) */
  if(wall)e.preventDefault();try{h.setPointerCapture(e.pointerId)}catch(x){}
  var st=modelState(cfg),x0=e.clientX,y0=e.clientY,k=ph.getBoundingClientRect().width/ph.offsetWidth,moved=false;st.touched=performance.now();
  var mv=function(ev){var dx=(ev.clientX-x0)/k,dy=(ev.clientY-y0)/k;if(!moved&&!tapMoved(dx,dy))return;moved=true;x0=ev.clientX;y0=ev.clientY;
      var n=modelTurn(st,dx,dy,wall||h.dataset.m3d==="inline");st.yaw=n.yaw;st.pitch=n.pitch;st.touched=performance.now();modelRedraw(cfg.key)},
    up=function(){h.removeEventListener("pointermove",mv);h.removeEventListener("pointerup",up);h.removeEventListener("pointercancel",up);st.touched=performance.now();if(moved){h.dataset.dragged="1";feedback("slide")}modelSpinKick()};
  h.addEventListener("pointermove",mv);h.addEventListener("pointerup",up);h.addEventListener("pointercancel",up)},true);
/* the wheel zooms full screen and on the wall; on the card only a pinch does (Ctrl + wheel): a plain wheel scrolls the card */
ph.addEventListener("wheel",function(e){var h=e.target.closest&&e.target.closest("[data-m3d],[data-m3dwall]");if(!h||h.dataset.zoom!=="on"||h.dataset.m3d==="inline"&&!e.ctrlKey)return;e.preventDefault();var f=e.deltaY<0?1.1:1/1.1;
  /* on the wall the model grows where it stands (its own zoom: the card's frame keeps its own) */
  if(h.dataset.m3dwall){var w=MODEL_WALLZOOM[h.dataset.m3dwall]||1;MODEL_WALLZOOM[h.dataset.m3dwall]=Math.max(MODEL_ZOOM[0],Math.min(MODEL_ZOOM[1],w*f));modelWallPlace();return}
  var cfg=modelCfg(JSON.parse(h.dataset.cfg||"{}")),st=modelState(cfg),n=modelZoomBy(st,f);st.zoom=n.zoom;st.touched=performance.now();modelRedraw(cfg.key)},{passive:false});
/* the wall's own zoom per place (1-3), when its look lets the visitor zoom */
var MODEL_WALLZOOM={};
/* a drag's own click is swallowed (it turned the model, it did not tap the place under it) */
ph.addEventListener("click",function(e){var h=e.target.closest&&e.target.closest("[data-m3d],[data-m3dwall]");if(h&&h.dataset.dragged){delete h.dataset.dragged;e.stopPropagation();e.preventDefault()}},true);

/* ----- the full-screen host ----- */
ui.model=null;   // {point, key, from: "card" | "tap", place}: the 3D open full screen
function modelOpen(pointId,from,place,key){var pt=pointId||(ui.m&&ui.m.poi)||"painting",b=modelBlockOf(pt,key);ui.model={point:pt,key:b?b.id:key||"",from:from||"card",place:place||null};goScreen("model");renderPhone(false);emit("model.opened",ui.model)}
function modelScreen(){var m=ui.model||{},pt=m.point||(ui.m&&ui.m.poi)||"painting",b=modelBlockOf(pt,m.key),cfg=modelCfg(b?Object.assign({key:b.id},b.c):null,pt),st=kstyle("model_3d","model_3d");
  return mediaViewHtml(TXT("model_title"),mediaViewName(m,pt),modelHtml(cfg,st&&st.o,"full"))}
screenDef("model",{name:"3D, full screen",draw:modelScreen,over:"main"});
/* On tap's 3D (the router's action view, W's key model_screen): the place's 3D full screen, over the wall */
actionDef("model_screen",{name:"3D viewer",icon:"model3d",word:"tap_3d",scopes:["place"],offers:function(p){return!!modelBlockOf(p.card)},run:function(id,why,place){modelOpen(id,"tap",place);return true}});
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest("[data-m3dfull]")){e.stopPropagation();e.preventDefault();var h=t.closest("[data-m3d]"),c=JSON.parse(h.dataset.cfg||"{}");modelOpen(c.point,"card",null,c.key)}},true);

/* ----- the wall host: each place's use of a "model on wall" look ----- */
/* the wall's 3D uses: {p, u, r} (the place, its use, the use resolved: its look's knobs and the gate's form) */
function modelWallUses(){var out=[];D.wall.pois.forEach(function(p){((p.world&&p.world.onWall)||[]).forEach(function(u){var r=effectResolve(u);if(r&&r.kind==="model on wall")out.push({p:p,u:u,r:r})})});return out}
/* a place's model on the wall: its use's block by its key, when the block says Show it on the wall */
function modelWallOf(placeId){var w=modelWallUses().filter(function(x){return x.p.id===placeId})[0];if(!w)return null;var b=modelBlockOf(w.p.card,w.u.placement&&w.u.placement.block);
  return b&&(b.c||{}).on_wall!=="off"?{w:w,cfg:modelCfg(Object.assign({key:b.id},b.c),w.p.card)}:null}
/* a centimetre of the real wall in wall units: the reference photo's scale, or another the wall declares (wall.cm: the Lab's Real
   length takes the plane as the 22.5 m panel, so a model keeps its real size against it; round P10.2) */
function modelWallCm(){return+firstAnswer("wall.cm")||D.wall.plane.pxcm}
function modelWallCfg(placeId){var m=modelWallOf(placeId);return m?m.cfg:null}
/* each standing model's box on the wall, in wall units (its base on its place, as tall as wide: the canvas's square, and its
   Reconstruction label's band over it): the labels keep clear of it (world/labels.js, call 62 d) */
function modelWallBoxes(){if(!(worldOn()&&ui.view==="main"&&ui.stop!=="full"))return[];var pl=D.wall.plane,lift=(parseFloat(themeVar("--ts-touch-target"))||44)*pl.w/camGeom().dw;return modelWallUses().filter(function(w){return modelWallOf(w.p.id)}).map(function(w){
  var h=(+((w.u.placement||{}).height_cm)||40)*modelWallCm()*(MODEL_WALLZOOM[w.p.id]||1);return{id:"m3d:"+w.p.id,box:{x:w.p.pos.x-h/2,y:w.p.pos.y-h-lift,w:h,h:h+lift}}})}
/* the rise, per place: {form, t0, d, how: "rise" | "fade" | "none"} once the wall has shown it this visit */
var MODEL_RISE={};
/* (round Time, part 3, M1) the sink, per place: {t0, d, how} while a model steps down with its place (the years swept past its Lost year):
   its clip going down into the tiles over the rise's time, an ease-in-out (modelSinkAt) (Calm: a fade out; Reduce Motion, or a still
   model: a cut, no sink at all) */
var MODEL_SINK={};
function modelWallSinking(placeId,m){var SK=MODEL_SINK[placeId];if(SK)return(performance.now()-SK.t0)/1000<SK.d?SK:null;
  // Reduce Motion: a cut (no sink); Calm: a fade out; else the rise's own way backwards
  var R=MODEL_RISE[placeId],mo=motionNow(),how=!R||mo.reduce?"none":mo.calm?"fade":R.how;if(how==="none"||!ph.querySelector('[data-m3dwall="'+placeId+'"]'))return null;
  SK=MODEL_SINK[placeId]={t0:performance.now(),d:R.d||+m.w.r.o.rise_s||0,how:how};if(!(SK.d>0)){delete MODEL_SINK[placeId];return null}emit("model.sink",{place:placeId,how:how});return SK}
function modelWallRise(placeId,m){var R=MODEL_RISE[placeId];if(R)return R;var o=m.w.r.o,form=m.w.r.fx.form,how=form==="still"?"none":o.rise||"none";
  R=MODEL_RISE[placeId]={form:form,how:how,t0:performance.now(),d:how==="none"?0:+o.rise_s||0};emit("model.rise",{place:placeId,how:how,form:form});return R}
/* each model on the wall: a canvas over the wall at its place (its base on the place's point, its height the use's), drawn; it shows
   while the wall is seen (not under the card at Full, nor over another screen). It and its Reconstruction label belong to the wall's
   layer: both sit before the card's screen (#scr) in the phone, so the card's sheet, rising to Peek or Half, always covers them and
   the wall's 3D never draws over the hero (call 77 d). Unity: the card is a UI Toolkit panel sorted above the camera's world-space
   content (the AR layer), so the model is under the sheet by draw order */
function modelWallPlace(){var on=worldOn()&&ui.view==="main"&&ui.stop!=="full",keep={};
  // round B2 (call 184 b): a model follows the wall's time as its place does (before it was built, or once gone, it stands down)
  // (round Time, part 3, M1) a model whose place goes sinks into the tiles first (modelWallSinking), then it is gone
  if(on)modelWallUses().forEach(function(w){var m=modelWallOf(w.p.id);if(!m)return;var gone=!!firstAnswer("life.timeWait",{p:w.p,u:w.u}),sink=gone?modelWallSinking(w.p.id,m):null;
    if(!gone)delete MODEL_SINK[w.p.id];if(gone&&!sink){delete MODEL_SINK[w.p.id];return}keep[w.p.id]=1;var cv=ph.querySelector('[data-m3dwall="'+w.p.id+'"]');
    if(!cv){cv=document.createElement("canvas");cv.className="ts-model-wall";cv.dataset.m3dwall=w.p.id;cv.setAttribute("aria-hidden","true");ph.insertBefore(cv,scr)}
    cv.dataset.rotate=w.r.o.rotate===false?"off":"on";cv.dataset.zoom=w.r.o.zoom?"on":"off";if(!w.r.o.zoom)delete MODEL_WALLZOOM[w.p.id];
    var s=worldToScreen(w.p.pos.x,w.p.pos.y),g=camGeom(),pl=D.wall.plane,hpx=(+((w.u.placement||{}).height_cm)||40)*modelWallCm()*g.dw/pl.w*(MODEL_WALLZOOM[w.p.id]||1);
    cv.style.left=(s.x-hpx/2).toFixed(1)+"px";cv.style.top=(s.y-hpx).toFixed(1)+"px";cv.style.width=cv.style.height=hpx.toFixed(1)+"px";
    /* a reconstruction standing on the wall shows its label over the top of its box (P5.3: every reconstruction; its tap, How we know) */
    var rec=mediaRec(m.cfg.model),lb=ph.querySelector('[data-m3dlabel="'+w.p.id+'"]');
    if(mediaIsRecon(rec)){if(!lb){scr.insertAdjacentHTML("beforebegin",'<div class="ts-model-wall__label" data-m3dlabel="'+w.p.id+'">'+compHtml("recon",{id:rec.id,ai:mediaLabel(rec)==="reconstruction-ai"})+'</div>');lb=ph.querySelector('[data-m3dlabel="'+w.p.id+'"]')}
      var hu=hpx*pl.w/g.dw;modelLabelSpot("m3d:"+w.p.id,lb,{x0:w.p.pos.x-hu/2,y0:w.p.pos.y-hu,x1:w.p.pos.x+hu/2,y1:w.p.pos.y});
      // a model off the screen keeps no label pinned at the screen's edge
      lb.style.visibility=sink||((WH.labelAt||{})["m3d:"+w.p.id]||{under:[]}).under.length||s.x+hpx/2<0||s.x-hpx/2>ph.offsetWidth||s.y<0||s.y-hpx>ph.offsetHeight?"hidden":""}else if(lb)lb.remove()});
  ph.querySelectorAll("[data-m3dwall],[data-m3dlabel]").forEach(function(cv){if(!keep[cv.dataset.m3dwall||cv.dataset.m3dlabel])cv.remove()});
  Object.keys(keep).forEach(function(id){modelWallPaint(null,id)})}
/* the model's Reconstruction label's spot (round P10.0, P9.4's fix): centred over the model's top, in its band, when that covers no
   place's name nor marker; else the wall labels' spot rule (world/wall-hosts.js whLabelSpot: round the model's box, the first spot
   clear of the names and markers), so it never sits under the Twin-tower church's name. WH.labelAt says where. Unity: the label's
   anchor rule over the markers' screen rects */
function modelLabelSpot(id,el,box){var P=worldToScreen((box.x0+box.x1)/2,box.y0),w=(el.firstChild&&el.firstChild.offsetWidth)||120,h=(el.firstChild&&el.firstChild.offsetHeight)||28,
    mg=parseFloat(themeVar("--ts-space-4"))||16,x=Math.max(mg,Math.min(ph.offsetWidth-mg-w,P.x-w/2)),y=P.y,hits=worldPlacesUnder({l:x,t:y,w:w,h:h},2);
  // nor over an open control (the time control, the city bar, the loupe: world/wall-hosts.js whControlsUnder)
  if(hits.length||whControlsUnder({l:x,t:y,w:w,h:h}).length){whLabelSpot(id,el,box);return}el.style.left=x.toFixed(0)+"px";el.style.top=y.toFixed(1)+"px";el.style.visibility="";WH.labelAt=WH.labelAt||{};WH.labelAt[id]={at:"above-centre",hits:[],under:[]}}
/* a control opening or closing moves the labels round it (the frame's own placing follows for the hosts' labels) */
["tc.opened","tc.closed","tl.opened","tl.closed","ml.opened","ml.closed"].forEach(function(k){on(k,function(){if(ph.querySelector("[data-m3dwall]"))modelWallPlace();if(typeof worldKick==="function")worldKick()})});
/* draw the wall's models (one block's, one place's, or all); the rise runs its frames, then the model stands */
function modelWallPaint(key,placeId){if(isSelfTest())return;ph.querySelectorAll("[data-m3dwall]").forEach(function(cv){var id=cv.dataset.m3dwall,m=modelWallOf(id);if(!m||placeId&&id!==placeId||key&&m.cfg.key!==key)return;
  var R=modelWallRise(id,m),t=(performance.now()-R.t0)/1000,f=R.how==="rise"?modelRiseAt(t,R.d):1;cv.style.opacity=R.how==="fade"?String(modelRiseAt(t,R.d)):"";R.f=R.how==="fade"?modelRiseAt(t,R.d):f;
  // its sink: the clip going down over its whole time (modelSinkAt), then the canvas goes (modelWallPlace)
  var SK=MODEL_SINK[id],ts=SK?(performance.now()-SK.t0)/1000:0;if(SK){var g=modelSinkAt(ts,SK.d);f=SK.how==="rise"?g:1;cv.style.opacity=SK.how==="fade"?String(g):"";SK.f=g}
  modelPaint(cv,m.cfg,modelState(m.cfg),{wall:true,rise:(SK?SK.how:R.how)==="rise"?f:1}).then(function(){if(SK){if(ts<SK.d)requestAnimationFrame(function(){modelWallPaint(null,id)});else modelWallPlace();return}
    if((R.how==="rise"||R.how==="fade")&&t<R.d)requestAnimationFrame(function(){modelWallPaint(null,id)})}).catch(function(e){MODEL_WHY[m.cfg.key]="the model did not load ("+String(e&&e.message||e)+")"})})}
/* the rise plays again (the Editor's ▶ on its rows; the wall found again) */
function modelWallReplay(){MODEL_RISE={};modelWallPlace()}
on("camPaint.after",function(){if(ph.querySelector("[data-m3dwall]"))modelWallPlace()});
/* the state for the tests and the Editor: each place's model on the wall, its rise and why a host shows its fallback */
function modelNow(){return{parses:STAGE.parses,renders:STAGE.renders,why:MODEL_WHY,rise:MODEL_RISE,sink:MODEL_SINK,state:MODEL_STATE,wall:modelWallUses().map(function(w){return{place:w.p.id,look:w.u.look,form:w.r.fx.form}})}}

/* ----- a GLB on a part with its clip (round P9.3, study _4.4 §9.5): the wall slot takes a record and a clip name (the scene's fall
   track: H2's Blender roofline as a GLB), drawn by the stage into the wall's canvas over a box, its clip at t seconds (once, held at its
   end). Its rest box is fitted into the box, standing on the box's foot, seen straight on (orthographic: the wall's own view). The bytes:
   the file over this computer's server, else its .glb.js (build.py). Unity: glTFast + its Animation clip, the wall's mesh as occluder ----- */
var MODEL_CLIPS={},MODEL_CLIP_NOW={};
function modelClipBytes(rec){var u=mediaUrl(rec);return fetch(u).then(function(r){if(!r.ok)throw new Error(u+": "+r.status);return r.arrayBuffer()}).catch(function(){return az3dBytes({id:u.split("/").pop().replace(/\.glb$/,""),glb:u})})}
function modelClipScene(rec){return MODEL_CLIPS[rec.id]||(MODEL_CLIPS[rec.id]=stageLib().then(function(){return modelClipBytes(rec)}).then(function(buf){return new Promise(function(res,rej){new STAGE.GLTF().parse(buf,"",res,rej)})}).then(function(g){
    var T=STAGE.T,sc=new T.Scene();sc.add(new T.HemisphereLight(0xffffff,0x8a7a66,1.6));var d=new T.DirectionalLight(0xffffff,1.2);d.position.set(-1,2,3);sc.add(d);sc.add(g.scene);
    var clips={};(g.animations||[]).forEach(function(c){clips[c.name]=c});return{sc:sc,box:new T.Box3().setFromObject(g.scene),mixer:new T.AnimationMixer(g.scene),clips:clips,cam:new T.OrthographicCamera(-1,1,1,-1,-100,100),act:null,clip:null,cv:document.createElement("canvas")}})
  .catch(function(e){delete MODEL_CLIPS[rec.id];throw e}))}
/* draw a model record over box b (wall units) of the wall canvas, its clip at t s; returns its state {state, why, clip, t, dur, drawn} */
function modelClipDraw(e,rec,clip,t,b){var CS=MODEL_CLIP_NOW[rec.id]||(MODEL_CLIP_NOW[rec.id]={state:"loading",why:"",drawn:0});
  if(!CS.p&&!isSelfTest())CS.p=modelClipScene(rec).then(function(M){CS.M=M;CS.state="ready";worldKick()}).catch(function(err){CS.state="failed";CS.why=String(err&&err.message||err)});
  if(!CS.M)return CS;var M=CS.M,T=STAGE.T;
  if(M.clip!==clip){M.mixer.stopAllAction();M.act=M.clips[clip]?M.mixer.clipAction(M.clips[clip]):null;if(M.act){M.act.setLoop(T.LoopOnce,1);M.act.clampWhenFinished=true;M.act.play()}M.clip=clip}
  var dur=M.act?M.act.getClip().duration:0;M.mixer.setTime(Math.max(0,Math.min(dur-1e-3,t)));
  var sz=M.box.getSize(new T.Vector3()),c=M.box.getCenter(new T.Vector3()),bw=b.x1-b.x0,bh=b.y1-b.y0,s=Math.max(sz.x/bw,sz.y/bh),f=rec.fits||{},pl=D.wall.plane;
  // registered on the wall (fits.origin in wall units, the model in cm: +x right, +y up, the wall at z 0): the box's frame in cm;
  // else (a fixture) its rest box fitted into the box, standing on its foot
  if(f.origin&&f.units==="cm"){var u=1/pl.pxcm;M.cam.left=(b.x0-f.origin[0])*u;M.cam.right=(b.x1-f.origin[0])*u;M.cam.top=(f.origin[1]-b.y0)*u;M.cam.bottom=(f.origin[1]-b.y1)*u}
  else{M.cam.left=c.x-bw*s/2;M.cam.right=c.x+bw*s/2;M.cam.bottom=M.box.min.y;M.cam.top=M.box.min.y+bh*s}
  M.cam.position.set(0,0,Math.max(10,M.box.max.z+10));M.cam.near=-100;M.cam.far=200;M.cam.updateProjectionMatrix();
  var k=e.sc*e.dpr,w=Math.max(2,Math.min(768,Math.round(bw*k))),h=Math.max(2,Math.min(768,Math.round(bh*k)));if(M.cv.width!==w||M.cv.height!==h){M.cv.width=w;M.cv.height=h}
  stageDraw(M.cv,M.sc,M.cam);e.ctx.drawImage(M.cv,b.x0,b.y0,bw,bh);CS.drawn++;CS.clip=M.act?clip:"";CS.t=Math.round(Math.min(dur,t)*100)/100;CS.dur=dur;WORLD.busy=true;return CS}

/* ----- the Editor: the place's 3D, in its block's foldout on Places › 3.3.7 (its one configuration; the card's block, On tap and the wall read it) ----- */
COMP["pl:m3d"]=["Places","Media"];
blockMediaDef("model_3d","pl:m3d",function(b0,i0){var i=b0&&b0.kind==="model_3d"?i0:-1;if(i<0)D.poi.card.forEach(function(b,j){if(i<0&&b.kind==="model_3d")i=j});   /* drawn in its block's foldout (3.3.7, P6.5): that block */
  return fo("pl:m3d",'3D <span class="sub">· this place\'s model: the card\'s 3D Model block, On tap\'s 3D and the model on the wall</span>',null,function(){
    if(i<0)return note("This place's card has no 3D Model block: add one in 3.3.7 Card to give it a 3D model.");
    var b=D.poi.card[i],P="D.poi.card."+i+".c.",why=MODEL_WHY[b.id]||"";b.c=b.c||{};
    return(why?note("Shown now: the fallback picture ("+why+")."):"")+
      row("Model",psel(P+"model",mediaOpts(["model"])),"The 3D model (a GLB record of Library › 5.1). The Lab holds Unity's sample arch as a stand-in: the heritage model of a lost building is still to be made.")+
      edRefRow("Still · "+((mediaRec(modelStill(modelCfg(Object.assign({key:b.id},b.c))))||{name:"(none)"}).name),null,"5.1","ml:r:"+(mediaId(b.c.model||"media:azulejo_arch")||""))+
      row("Starting angle",pslider(P+"start_yaw",0,359,1),"Which side faces the visitor first (degrees); every host starts there, and a turn carries from one host to the next.")+
      row("Show it on the wall",pseg(P+"on_wall",["on","off"],["On","Off"]),"On: where a place on the wall uses this model (Places › that place › On the wall: Stands, or The lost building rises), it stands there. Off: the card and full screen only.")},2)});
rowDemos(function(key){var m=/^D\.poi\.card\.(\d+)\.c\.(model|start_yaw|on_wall)$/.exec(key);if(!m||(D.poi.card[+m[1]]||{}).kind!=="model_3d")return;
  if(m[2]==="on_wall")return{wall:true,wait:0,act:function(){if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);modelWallReplay()},ring:"[data-m3dwall]|#world"};
  return{wait:0,act:function(){goScreen("main",{stop:"full"});renderPhone(false);var e=scr.querySelector('[data-ref="b:'+D.poi.card[+m[1]].id+'"]');if(e)e.scrollIntoView({block:"center"})},ring:'[data-ref="b:'+D.poi.card[+m[1]].id+'"] [data-m3d]'}});
/* the self-test's signature: the full-screen host and the wall's models (their place, look, form and the block's Show it on the wall) */
on("modelSig.before",function(cx){if(!sigWant(/model_|start_yaw|on_wall|D\.poi\.card|onWall|D\.effects/))return;var un=viewAs("model");
  try{cx.m3d=modelScreen()+JSON.stringify(modelWallUses().map(function(w){var m=modelWallOf(w.p.id);return[w.p.id,w.u.look,w.u.placement,w.r.o,w.r.fx.form,m?m.cfg:null]}))}finally{un()}});
on("modelSig.sig",function(s,cx){return s+(cx.m3d||"")});
