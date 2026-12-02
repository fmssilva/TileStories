/* 360 (merge P5.1, call 58 c, MEDIA_MAP §2.2; the merge plan §5 call 14's media line: "360 by dragging, turning the phone an option"):
   ONE 360 component, a 2:1 picture on the inside of a sphere (64 × 32, PanoramaSphereRule), drawn by the stage (media/stage.js), its
   hosts never changing it:
   - inline: the card's 360 Panorama block (a strip in the Media frame) and its page; a drag turns it (the card scrolls on a vertical move
     until the drag has gone across), a pinch zooms;
   - full screen: the screen "pano" (always dark), opened by the inline host's ⤢ and by On tap's 360 button; a drag turns it both ways.
   No wall host: a 360 is around the visitor, not on the wall. Its look (Library › 5.2, the panorama element's look): Look around by
   Dragging (the default) or Turning the phone (the phone's turn adds to the drag; with no sensor, dragging only). Its configuration is
   the card's 360 Panorama block (b.c: the picture, the start heading; Places › 3.3.7, its block's foldout), On tap reading it by its key; one view
   state per block key. The self-test never loads three.js: the host shows the picture flat. Unity: PanoramaBlockView (its takeover
   display the full screen), PanoramaViewRule (fov 70, 40-100; pitch ±85), PanoramaGyroRule, DeviceAttitude, EquirectRule.
   At rest (merge P6.5: a 360 says what it is before the tap, never a picture with a round button like the video): its frame runs to the
   card's edges (a panorama is around the visitor), its tag "360 view", the drag hint, and its view sweeps slowly round (Sweeping, the
   default: 6°/s while in view and untouched for 2 s; never under Calm or Reduced, the motion service; Still an option on 4.3); its one
   control is the shared Full screen at the frame's corner. Unity: PanoramaSweepRule (the camera's yaw at rest). */

/* the 2:1 pictures the Lab holds: Unity's own sample (CardMedia/panoramas), copied by build.py to assets/media/ */
/* the panoramas are records of the Media Library (core/media.js, kind "panorama": Unity's sample room) */
/* PanoramaViewRule's numbers: the field of view and its range, the pitch held */
var PANO_FOV=70,PANO_FOVS=[40,100],PANO_PITCH=85;
/* PanoramaSweepRule's numbers: the sweep at rest (deg/s), its resume after a touch (ms), a tick (s: the stage draws on demand) */
var PANO_SWEEP=6,PANO_RESUME=2000,PANO_SWEEP_TICK=0.05;
/* ----- the rule (pure): a drag of dx, dy px at the field of view fov turns the view (a px is fov/400 of a degree: the picture follows
   the finger), the yaw wrapping 0-360, the pitch held ±85; a zoom step held 40-100 ----- */
function panoView(st,dx,dy){var k=st.fov/400;return{yaw:((st.yaw-dx*k)%360+360)%360,pitch:Math.max(-PANO_PITCH,Math.min(PANO_PITCH,st.pitch+dy*k)),fov:st.fov}}
function panoZoomBy(st,f){return{yaw:st.yaw,pitch:st.pitch,fov:Math.max(PANO_FOVS[0],Math.min(PANO_FOVS[1],st.fov*f))}}

/* ----- the configuration: the card's 360 Panorama block, by its key ----- */
function panoBlockOf(pointId,key){return modelCard(pointId).filter(function(b){return b.kind==="panorama_360"&&(!key||b.id===key)})[0]||null}
function panoCfg(c,pointId){c=c||{};var pt=pointId||c.point||(ui.m&&ui.m.poi)||"painting",b=c.pano?null:panoBlockOf(pt,c.key);if(b)c=Object.assign({key:b.id},b.c||{});
  return{key:c.key||"demo360",point:pt,pano:c.pano||"media:tiled_room_360",start:+c.start||0}}
/* one view state per block (its hosts share it), plus the phone's turn while Turning the phone is on */
var PANO_STATE={};
function panoState(cfg){var s=PANO_STATE[cfg.key];if(!s||s.start!==cfg.start||s.pano!==cfg.pano)s=PANO_STATE[cfg.key]={yaw:cfg.start,pitch:0,fov:PANO_FOV,start:cfg.start,pano:cfg.pano,gyro:null,touched:0};return s}
/* ----- the sweep at rest: an inline host in view, ready and untouched for 2 s turns slowly; never under Calm or Reduced (an ambient
   loop the visitor did not start: the motion service) ----- */
var PANO_SWEEPING=0;
function panoSweepKick(){if(!PANO_SWEEPING&&!isSelfTest())PANO_SWEEPING=requestAnimationFrame(panoSweepTick)}
function panoSweepTick(now){PANO_SWEEPING=0;if(motionOf("ambient loop")!=="play"){panoSweepTick.at=0;return}
  var any=false,last=panoSweepTick.at||now,dt=Math.min(0.2,(now-last)/1000),tick=!panoSweepTick.at||dt>=PANO_SWEEP_TICK;if(tick)panoSweepTick.at=now;
  ph.querySelectorAll('[data-pano="inline"].ts-pano--ready[data-rest="sweep"]').forEach(function(h){var r=h.getBoundingClientRect(),sb=scr.getBoundingClientRect();
    if(r.bottom<sb.top||r.top>sb.bottom||(ui.view!=="main"&&ui.view!=="democard")||ui.stop==="closed"||ui.stop==="peek")return;
    var cfg=panoCfg(JSON.parse(h.dataset.cfg||"{}")),st=panoState(cfg);any=true;if(!tick||performance.now()-st.touched<PANO_RESUME)return;st.yaw=(st.yaw+PANO_SWEEP*dt)%360;panoRedraw(cfg.key)});
  if(any)PANO_SWEEPING=requestAnimationFrame(panoSweepTick);else panoSweepTick.at=0}

/* ----- drawing: one sphere, its picture as a texture (loaded once) ----- */
var PANO_SCENE=null;
function panoScene(){if(PANO_SCENE)return PANO_SCENE;var T=STAGE.T,sc=new T.Scene(),g=new T.SphereGeometry(10,64,32);g.scale(-1,1,1);
  var mesh=new T.Mesh(g,new T.MeshBasicMaterial({color:0xffffff}));sc.add(mesh);return PANO_SCENE={scene:sc,mesh:mesh,cam:new T.PerspectiveCamera(PANO_FOV,1,0.1,50)}}
function panoPaint(cv,cfg,st){return stageTexture(mediaSrc(cfg.pano)).then(function(tex){if(!cv.isConnected||!stageFit(cv))return;var Sn=panoScene(),T=STAGE.T,g=st.gyro||{a:0,b:0},
    y=(st.yaw+g.a)*Math.PI/180,p=Math.max(-PANO_PITCH,Math.min(PANO_PITCH,st.pitch+g.b))*Math.PI/180;
  Sn.mesh.material.map=tex;Sn.mesh.material.needsUpdate=true;Sn.cam.fov=st.fov;Sn.cam.aspect=cv.width/cv.height;Sn.cam.updateProjectionMatrix();
  Sn.cam.lookAt(Math.sin(y)*Math.cos(p),Math.sin(p),-Math.cos(y)*Math.cos(p));stageDraw(cv,Sn.scene,Sn.cam);
  var h=cv.closest("[data-pano]");if(h)h.classList.add("ts-pano--ready")})}
function panoMountAll(onlyNew){if(isSelfTest())return;ph.querySelectorAll("[data-pano] canvas").forEach(function(cv){var host=cv.closest("[data-pano]"),cfg=panoCfg(JSON.parse(host.dataset.cfg||"{}"));
  if(!stageNear(host)||onlyNew&&host.classList.contains("ts-pano--ready"))return;
  panoPaint(cv,cfg,panoState(cfg)).then(panoSweepKick).catch(function(e){MODEL_WHY[cfg.key]="the panorama did not load ("+String(e&&e.message||e)+")"})});panoGyro();panoSweepKick()}
STAGE_MOUNTS.push(panoMountAll);
function panoRedraw(key){ph.querySelectorAll("[data-pano] canvas").forEach(function(cv){var cfg=panoCfg(JSON.parse(cv.closest("[data-pano]").dataset.cfg||"{}"));if(cfg.key===key&&!isSelfTest())panoPaint(cv,cfg,panoState(cfg)).catch(function(){})})}

/* ----- the component's frame: the picture flat under the canvas (the fallback), the hint, ⤢ inline ----- */
function panoHtml(cfg,o,host){o=o||{};var full=host==="full",gyro=o.gyro==="on",rest=full?"":o.rest||kopt("panorama_360","rest");
  var over='<canvas class="ts-pano__cv" aria-hidden="true"></canvas><span class="ts-pano__hint">'+compHtml("badge",{text:TXT(gyro?"panorama_360_gyro_hint":"panorama_360_drag_hint"),tag:true})+'</span>';
  var attrs=' data-pano="'+host+'" data-cfg="'+esc(JSON.stringify({key:cfg.key,point:cfg.point}))+'" data-gyro="'+(gyro?"on":"off")+'" data-heading="'+cfg.start+'"'+(rest?' data-rest="'+rest+'"':"")+' role="img" aria-label="'+TXH("pano_name")+'"';
  return compHtml("media",{cls:"ts-pano ts-pano--"+host,attrs:attrs,pic:'<img class="ts-pano__flat" alt="" src="'+mediaSrc(cfg.pano)+'">',over:over,fill:full,wide:!full,bleed:full?"":"bleed",
    tag:full?"":kindName("panorama_360"),control:full?"":"expand",ctl:{aria:TXT("pano_full"),attrs:' data-panofull="1"'}})}
on("renderEl.answer",function(a){if(a.kind!=="panorama")return;var c=a.c&&Object.keys(a.c).length?a.c:null,h=panoHtml(panoCfg(c),a.style&&a.style.o,"inline");return a.still?h:wrapMv(h,entranceOf(a.style||{}),a.i)});
on("renderPhone.after",function(){panoMountAll()});

/* ----- the gestures: a drag turns it (inline: once it has gone across, so a vertical swipe still scrolls the card), a pinch zooms ----- */
ph.addEventListener("pointerdown",function(e){var h=e.target.closest&&e.target.closest("[data-pano]");if(!h||e.target.closest("button"))return;try{h.setPointerCapture(e.pointerId)}catch(x){}
  var cfg=panoCfg(JSON.parse(h.dataset.cfg||"{}")),st=panoState(cfg),x0=e.clientX,y0=e.clientY,k=ph.getBoundingClientRect().width/ph.offsetWidth,moved=false;
  var mv=function(ev){var dx=(ev.clientX-x0)/k,dy=(ev.clientY-y0)/k;if(!moved&&!tapMoved(dx,dy))return;moved=true;x0=ev.clientX;y0=ev.clientY;var n=panoView(st,dx,h.dataset.pano==="full"?dy:0);st.yaw=n.yaw;st.pitch=n.pitch;panoRedraw(cfg.key)},
    up=function(){h.removeEventListener("pointermove",mv);h.removeEventListener("pointerup",up);h.removeEventListener("pointercancel",up);st.touched=performance.now();if(moved){h.dataset.dragged="1";feedback("slide")}panoSweepKick()};
  h.addEventListener("pointermove",mv);h.addEventListener("pointerup",up);h.addEventListener("pointercancel",up)},true);
/* the wheel zooms full screen; on the card only a pinch does (a trackpad's pinch is a wheel with Ctrl): a plain wheel over the card's
   panorama scrolls the card, never stops it (the visitor's scroll and the guide's "Moving on" read it) */
ph.addEventListener("wheel",function(e){var h=e.target.closest&&e.target.closest("[data-pano]");if(!h||h.dataset.pano!=="full"&&!e.ctrlKey)return;e.preventDefault();var cfg=panoCfg(JSON.parse(h.dataset.cfg||"{}")),st=panoState(cfg),n=panoZoomBy(st,e.deltaY<0?1/1.1:1.1);st.fov=n.fov;panoRedraw(cfg.key)},{passive:false});
ph.addEventListener("click",function(e){var h=e.target.closest&&e.target.closest("[data-pano]");if(h&&h.dataset.dragged){delete h.dataset.dragged;e.stopPropagation();e.preventDefault()}},true);
/* Turning the phone (the look's option): the phone's turn adds to the drag's view (deviceorientation's alpha and beta, from where the
   phone was when the view opened); no sensor event: dragging only, as a phone without one */
var PANO_GYRO=null;
function panoGyro(){var want=!!ph.querySelector('[data-pano][data-gyro="on"]');if(want===!!PANO_GYRO)return;
  if(!want){window.removeEventListener("deviceorientation",PANO_GYRO);PANO_GYRO=null;return}
  var a0=null,b0=null;PANO_GYRO=function(ev){if(ev.alpha==null)return;if(a0===null){a0=ev.alpha;b0=ev.beta}
    ph.querySelectorAll('[data-pano][data-gyro="on"]').forEach(function(h){var cfg=panoCfg(JSON.parse(h.dataset.cfg||"{}")),st=panoState(cfg);st.gyro={a:-(ev.alpha-a0),b:(ev.beta-b0)};panoRedraw(cfg.key)})};
  window.addEventListener("deviceorientation",PANO_GYRO)}

/* ----- the full-screen host ----- */
ui.pano=null;   // {point, key, from: "card" | "tap", place}: the 360 open full screen
function panoOpen(pointId,from,place,key){var pt=pointId||(ui.m&&ui.m.poi)||"painting",b=panoBlockOf(pt,key);ui.pano={point:pt,key:b?b.id:key||"",from:from||"card",place:place||null};goScreen("pano");renderPhone(false);emit("pano.opened",ui.pano)}
function panoScreen(){var m=ui.pano||{},pt=m.point||(ui.m&&ui.m.poi)||"painting",b=panoBlockOf(pt,m.key),cfg=panoCfg(b?Object.assign({key:b.id},b.c):null,pt),st=kstyle("panorama_360","panorama");
  return mediaViewHtml(TXT("pano_title"),mediaViewName(m,pt),panoHtml(cfg,st&&st.o,"full"))}
screenDef("pano",{name:"360, full screen",draw:panoScreen,over:"main"});
/* On tap's 360 (the router's action view, W's key pano) */
actionDef("pano",{name:"360 view",icon:"compass",word:"tap_360",scopes:["place"],offers:function(p){return!!panoBlockOf(p.card)},run:function(id,why,place){panoOpen(id,"tap",place);return true}});
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest("[data-panofull]"))return;e.stopPropagation();e.preventDefault();var c=JSON.parse(t.closest("[data-pano]").dataset.cfg||"{}");panoOpen(c.point,"card",null,c.key)},true);
function panoNow(){return{state:PANO_STATE,gyro:!!PANO_GYRO,why:MODEL_WHY}}

/* ----- the Editor: the place's 360, in its block's foldout on Places › 3.3.7 ----- */
COMP["pl:pano"]=["Places","Media"];
blockMediaDef("panorama_360","pl:pano",function(b0,i0){var i=b0&&b0.kind==="panorama_360"?i0:-1;if(i<0)D.poi.card.forEach(function(b,j){if(i<0&&b.kind==="panorama_360")i=j});   /* drawn in its block's foldout (3.3.7, P6.5): that block */
  return fo("pl:pano",'360 <span class="sub">· this place\'s panorama: the card\'s 360 Panorama block and On tap\'s 360</span>',null,function(){
    if(i<0)return note("This place's card has no 360 Panorama block: add one in 3.3.7 Card to give it a 360 view.");
    var b=D.poi.card[i],P="D.poi.card."+i+".c.";b.c=b.c||{};
    return row("Panorama",psel(P+"pano",mediaOpts(["panorama"])),"A 2:1 picture all around (equirectangular). The Lab holds Unity's sample room.")+
      row("Start heading",pslider(P+"start",0,359,1),"Where the view looks first (degrees round from the picture's middle); every host starts there.")},2)});
rowDemos(function(key){var m=/^D\.poi\.card\.(\d+)\.c\.(pano|start)$/.exec(key);if(!m||(D.poi.card[+m[1]]||{}).kind!=="panorama_360")return;
  return{wait:0,act:function(){goScreen("main",{stop:"full"});renderPhone(false);var e=scr.querySelector('[data-ref="b:'+D.poi.card[+m[1]].id+'"]');if(e)e.scrollIntoView({block:"center"})},ring:'[data-ref="b:'+D.poi.card[+m[1]].id+'"] [data-pano]'}});
on("modelSig.before",function(cx){if(!sigWant(/pano|D\.poi\.card/))return;var un=viewAs("pano");try{cx.pano=panoScreen()}finally{un()}});
on("modelSig.sig",function(s,cx){return s+(cx.pano||"")});
