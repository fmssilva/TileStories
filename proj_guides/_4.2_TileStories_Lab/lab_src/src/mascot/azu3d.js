/* Azu as a 3D model: the GLB drawn by three.js; the source, a clip, Import, Generate from a picture; the look-at and the lean, posed
   from code after the clips (P8.0); the one canvas moved to the host where Azu acts. */

/* a model's bytes, the one way a model is loaded: its script assets/mascot/<id>.glb.js (build.py) registers them, base64, in
   window.AZ3D_GLB under the model's id; loaded by <script> on demand, the chosen model only, so it works from the local server, from
   disk (file://) and from the published artifact (which serves no .glb). The registry's copy is dropped once decoded (the parsed
   model is cached). Unity: the mascot is an imported asset. */
function az3dBytes(m){return new Promise(function(res,rej){var R=window.AZ3D_GLB||(window.AZ3D_GLB={});
  function take(){var b64=R[m.id];if(!b64)return rej(new Error(m.glb+".js registered no model "+m.id));delete R[m.id];
    var bin=atob(b64),u=new Uint8Array(bin.length);for(var i=0;i<bin.length;i++)u[i]=bin.charCodeAt(i);res(u.buffer)}
  if(R[m.id])return take();
  var e=document.createElement("script");e.src=m.glb+".js";e.onload=function(){e.remove();take()};e.onerror=function(){e.remove();rej(new Error(m.glb+".js: not found"))};document.head.appendChild(e)})}
/* what a mascot GLB must hold (the contract of _3.7 section 1): the clips, the morphs, the front arm as its own mesh */
var AZ3D_CLIPS=["idle","talk","listen","think","point","walk","wave"],AZ3D_MORPHS=["Blink","Open","Wide","Round"];
/* the bones the look-at and the lean pose when a model names none of its own (an imported GLB): the Blender rig's, then Mixamo's */
var AZ3D_BONES={head:["head","mixamorig:Head"],body:["body","mixamorig:Spine"]};
/* the look's geometry on the phone: the head's point in the figure's box (from its top), the depth that turns a distance on the phone
   into an angle (atan2(dx, Z)), and how much of the head's turn the body leans (tuned by eye on the captures) */
var AZ3D_HEAD_Y=0.3,AZ3D_LOOK_Z=140,AZ3D_LEAN_K=0.5;
var Azu3D=(function(){var T=null,GL=null,cv=null,R=null,scene=null,cam=null,model=null,mixer=null,acts={},raf=0,last=0,bones={head:null,body:null},
    LK={yaw:0,pitch:0,lean:0,key:"",to:null},clipQ=null,clipB=null,
    st={ready:false,failed:false,err:"",loading:null,clip:"",force:null,forceTill:0,mouth:{Open:0,Wide:0,Round:0},to:{Open:0,Wide:0,Round:0},blinkT:0,nextBlink:0,frames:0,src:"built-in",info:null};
  /* three.js from the stage (media/stage.js: the one place it is loaded, pinned at 0.160.0); the mascot keeps its own renderer (its clips, morphs and mouth) */
  function lib(){return T?Promise.resolve():stageLib().then(function(s){T=s.T;GL=s.GLTF})}
  function view(){cv=document.createElement("canvas");cv.className="azgl az3d";cv.width=cv.height=256;
    R=new T.WebGLRenderer({canvas:cv,alpha:true,antialias:true,preserveDrawingBuffer:true});R.setPixelRatio(1);R.setSize(256,256,false);R.outputColorSpace=T.SRGBColorSpace;
    scene=new T.Scene();cam=new T.PerspectiveCamera(28,1,.05,50);scene.add(new T.HemisphereLight(0xffffff,0x8090b0,1.7));var d=new T.DirectionalLight(0xffffff,1.5);d.position.set(-1.5,2.5,3);scene.add(d)}
  /* the box from each mesh's own geometry in its rest (bind) pose: Box3.setFromObject would skin a SkinnedMesh with bones not yet posed */
  function bounds(root){var box=new T.Box3();root.updateMatrixWorld(true);root.traverse(function(o){if(o.isMesh&&o.geometry){o.geometry.computeBoundingBox();box.union(o.geometry.boundingBox.clone().applyMatrix4(o.matrixWorld))}});return box}
  function parse(buf){return new Promise(function(res,rej){new GL().parse(buf,"",res,rej)})}
  /* each model is decoded and parsed once; a switch back reuses it */
  var cache={};
  function get(m){if(cache[m.id])return Promise.resolve(cache[m.id]);
    return az3dBytes(m).then(function(buf){st.parses=(st.parses||0)+1;return parse(buf)}).then(function(g){cache[m.id]=g;return g})}
  /* what a GLB holds, against the contract: each missing part is named */
  function check(g){var clips=g.animations.map(function(a){return a.name}),morphs=[],meshes=[],front=false;
    g.scene.traverse(function(o){if(o.isMesh){meshes.push(o.name);if(/armfront|front_?arm/i.test(o.name))front=true;Object.keys(o.morphTargetDictionary||{}).forEach(function(k){if(morphs.indexOf(k)<0)morphs.push(k)})}});
    var sz=bounds(g.scene).getSize(new T.Vector3());
    return{clips:clips,morphs:morphs,meshes:meshes.length,front:front,size:[sz.x,sz.y,sz.z],missClips:AZ3D_CLIPS.filter(function(c){return clips.indexOf(c)<0}),missMorphs:AZ3D_MORPHS.filter(function(k){return morphs.indexOf(k)<0})}}
  /* the head and the body bones: the model's own names (models.js, read from its GLB; three.js drops the ":" of a node's name), else the
     two rigs' names; a model without them does no look-at or lean. Each keeps its bind pose (the clips write over it each frame) */
  function findBones(want){var out={head:null,body:null};["head","body"].forEach(function(k){[want&&want[k]].concat(AZ3D_BONES[k]).some(function(n){
      var o=n&&model.getObjectByName(T.PropertyBinding.sanitizeNodeName(n));if(o&&o.isBone){out[k]=o;if(!o.userData.azRest)o.userData.azRest=o.quaternion.clone();return true}return false})});return out}
  function use(g,src,want){if(model)scene.remove(model);model=g.scene;scene.add(model);bones=findBones(want);LK={yaw:0,pitch:0,lean:0,key:"",to:null};
    var box=bounds(model),c=box.getCenter(new T.Vector3()),sz=box.getSize(new T.Vector3()),h=Math.max(sz.y,sz.x)*1.15;
    cam.position.set(c.x,c.y,c.z+sz.z/2+h/2/Math.tan(14*Math.PI/180));cam.lookAt(c);
    mixer=new T.AnimationMixer(model);acts={};g.animations.forEach(function(a){var x=mixer.clipAction(a);if(a.name==="point"){x.setLoop(T.LoopOnce);x.clampWhenFinished=true}acts[a.name]=x});
    st.clip="";st.src=src;st.info=check(g);st.bones={head:bones.head&&bones.head.name,body:bones.body&&bones.body.name};play("idle",0)}
  function morph(name,v){if(!model)return;model.traverse(function(o){var i=o.morphTargetDictionary&&o.morphTargetDictionary[name];if(i!==undefined)o.morphTargetInfluences[i]=v})}
  function play(name,fade){if(!acts[name])name=acts.idle?"idle":Object.keys(acts)[0];if(!name||name===st.clip)return;var nx=acts[name],cu=acts[st.clip];
    nx.reset().play();if(cu&&fade){nx.crossFadeFrom(cu,fade,false)}else if(cu)cu.stop();st.clip=name}
  /* the look-at and the lean (gestures look and lean; Unity: LateUpdate rotations of the head and the spine, or Animation Rigging's
     Multi-Aim Constraint, clamped, on an additive layer): after the mixer, each bone turned in the world by its angle (yaw about the up
     axis, pitch about the screen's horizontal, the lean about the view axis), so the clip's own motion stays under it. Eased toward the
     target (the record's ease_s); the still form (Reduce Motion) sets the angles at once and keeps them until the target changes */
  function turn(b,q){var pq=b.parent.getWorldQuaternion(new T.Quaternion());b.quaternion.premultiply(pq.clone().invert().multiply(q).multiply(pq))}
  function pose(dt,now){if(!bones.head&&!bones.body)return;var a=az3dAim(cv,now,LK.key),L=LK,D2R=Math.PI/180;
    if(a.form==="still"){if(a.key!==L.key){L.yaw=a.yaw;L.pitch=a.pitch;L.lean=a.lean}}
    else{var k=1-Math.exp(-dt/Math.max(.01,a.ease)),kl=1-Math.exp(-dt/Math.max(.01,a.easeLean));L.yaw+=(a.yaw-L.yaw)*k;L.pitch+=(a.pitch-L.pitch)*k;L.lean+=(a.lean-L.lean)*kl}
    L.key=a.key;L.to=a;model.updateMatrixWorld(true);
    if(bones.body){clipB=bones.body.getWorldQuaternion(new T.Quaternion())}if(bones.body&&L.lean){turn(bones.body,new T.Quaternion().setFromAxisAngle(new T.Vector3(0,0,1),-L.lean*D2R));bones.body.updateMatrixWorld(true)}
    if(bones.head){clipQ=bones.head.getWorldQuaternion(new T.Quaternion());
      if(L.yaw||L.pitch)turn(bones.head,new T.Quaternion().setFromAxisAngle(new T.Vector3(0,1,0),L.yaw*D2R).multiply(new T.Quaternion().setFromAxisAngle(new T.Vector3(1,0,0),-L.pitch*D2R)))}}
  function frame(now){raf=0;if(!cv||!cv.isConnected||!model)return;var dt=Math.min(.05,(now-(last||now))/1000);last=now;
    var want=st.force&&now<st.forceTill?st.force:az3dWant(),still=motionOf("mascot")!=="play"||want==="idle"&&motionOf("ambient loop")!=="play";play(want,.25);
    ["head","body"].forEach(function(k){if(bones[k])bones[k].quaternion.copy(bones[k].userData.azRest)});if(still){mixer.setTime(0)}else mixer.update(dt);pose(dt,now);
    Object.keys(st.mouth).forEach(function(k){st.mouth[k]+=(st.to[k]-st.mouth[k])*Math.min(1,dt*18);morph(k,st.mouth[k])});
    if(now>st.nextBlink){st.blinkT=now;st.nextBlink=now+2500+Math.random()*2500}morph("Blink",!still&&now-st.blinkT<140?1:0);
    R.render(scene,cam);st.frames++;raf=requestAnimationFrame(frame)}
  return{
    load:function(){if(st.loading)return st.loading;if(isSelfTest()){st.failed=true;st.err="not loaded in the self-test";return st.loading=Promise.resolve()}var m=az3dModel();st.loading=lib().then(function(){view();return get(m)})
      .then(function(g){use(g,m.name,m.bones);st.model=m.id;st.ready=true;az3dPlace();if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()}).catch(function(e){st.failed=true;st.err=String(e&&e.message||e);console.warn("Azu3D",e);if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()});return st.loading},
    /* Import: a GLB from the developer's computer, checked against the contract; it replaces the built-in one when it has clips */
    importFile:function(file){return lib().then(function(){if(!cv)view();return file.arrayBuffer()}).then(parse).then(function(g){var info=check(g);if(g.animations.length){use(g,file.name);st.model=az3dModel().id;st.ready=true;az3dPlace()}st.lastImport={name:file.name,info:info};return info})
      .catch(function(e){st.lastImport={name:file.name,err:String(e&&e.message||e)};return null})},
    /* the Editor picked another model: parse it (once) and draw it; an imported file stays until the next pick */
    sync:function(){var m=az3dModel();if(!st.ready||st.swapping||st.model===m.id)return;st.swapping=true;
      get(m).then(function(g){use(g,m.name,m.bones);st.model=m.id;st.swapping=false;if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()}).catch(function(e){st.swapping=false;st.model=m.id;st.err=String(e&&e.message||e);console.warn("Azu3D",e)})},
    canvas:function(){return st.ready?cv:null},start:function(){if(st.ready&&!raf)raf=requestAnimationFrame(frame)},
    /* a continuous mouth (mascot/mouth.js: Azure's facial curves, or the loudness): the morphs ease to these each frame */
    mouthTo:function(o,w,r){st.to={Open:o||0,Wide:w||0,Round:r||0}},
    viseme:function(shape){var m={A:{Open:1},E:{Wide:.8,Open:.3},O:{Round:1},big:{Open:.8,Wide:.3},chew:{Open:.4},surprised:{Round:.8,Open:.3}}[shape]||{};st.to={Open:m.Open||0,Wide:m.Wide||0,Round:m.Round||0}},
    force:function(clip,ms){st.force=clip;st.forceTill=performance.now()+(ms||3000)},
    /* how much of the frame the whole model takes: the largest |x| or |y| of its box's corners on the screen (1 = the edge) */
    fits:function(){if(!model)return null;var b=bounds(model),m=0;[b.min.x,b.max.x].forEach(function(x){[b.min.y,b.max.y].forEach(function(y){[b.min.z,b.max.z].forEach(function(z){var v=new T.Vector3(x,y,z).project(cam);m=Math.max(m,Math.abs(v.x),Math.abs(v.y))})})});return m},
    /* the look now: the angles applied (degrees), the target's, its source and key, the form, the bones */
    look:function(){return{yaw:LK.yaw,pitch:LK.pitch,lean:LK.lean,to:LK.to,key:LK.key,bones:st.bones||null}},
    /* the turns measured on the bones: the head's world rotation now against its rotation before the look (the clip and the lean), as
       the angles that turn the view axis (+z, toward the visitor); the body's against its clip pose, as its up axis' tilt to the screen's
       right; null without a head bone */
    aim:function(){if(!bones.head||!clipQ)return null;var q=bones.head.getWorldQuaternion(new T.Quaternion()).multiply(clipQ.clone().invert()),v=new T.Vector3(0,0,1).applyQuaternion(q),R2D=180/Math.PI,out={yaw:Math.atan2(v.x,v.z)*R2D,pitch:Math.atan2(v.y,Math.hypot(v.x,v.z))*R2D,clip:clipQ.toArray()};
      if(bones.body&&clipB){var u=new T.Vector3(0,1,0).applyQuaternion(bones.body.getWorldQuaternion(new T.Quaternion()).multiply(clipB.clone().invert()));out.lean=Math.atan2(u.x,u.y)*R2D}return out},
    state:function(){return st},morphNow:function(name){var v=null;if(model)model.traverse(function(o){var i=o.morphTargetDictionary&&o.morphTargetDictionary[name];if(i!==undefined)v=o.morphTargetInfluences[i]});return v},
    pixel:function(){if(!R)return null;var g=R.getContext(),px=new Uint8Array(4);g.readPixels(128,128,1,1,g.RGBA,g.UNSIGNED_BYTE,px);return Array.from(px)}}})();
function az3dOn(){return pv("D.guide.azuStyle")==="glb"}
/* the guide's state picks the clip: the same states the other sources show */
/* the guide's state picks the clip: the same states the other sources show; the gestures (think, point, wave) only while the director
   has them in play (mascot/director.js) */
function az3dWant(){var m=ph.querySelector(".mascot"),ts=m&&m.dataset.state,now=performance.now();
  if(G.azWalk||ph.querySelector(".azwalker:not(.arrived)"))return"walk";if(ts==="listening")return"listen";if(gestureIn("think")||(G.azThinkTill||0)>now)return"think";
  if(m&&m.classList.contains("pointing")||gestureIn("point"))return"point";if(gestureIn("wave"))return"wave";if(ts==="speaking")return"talk";return"idle"}
/* what the head looks at, as the angles it turns to (degrees, clamped): the Editor's ▶ (its point, 2.5 s); for 1.5 s a thing the visitor taps; during a tour the part being
   told (the point the figure points at, guide/dock.js's G.azLookAt); a tip's target while the canvas is the tip's figure; else the
   visitor (0, 0). A point on the phone becomes the camera's angles from the head's point on the figure (AZ3D_HEAD_Y, AZ3D_LOOK_Z); the
   lean follows the turn (AZ3D_LEAN_K). Each through the director (look, lean): Mascot Off, the motion's form, the liveliness' gain. A new
   target is one decision of each */
function az3dAim(cv,now,was){var gl=gestureMay("look"),gn=gestureMay("lean"),t=G.gs.tap,x=null,y=null,src="front",key="front",R2D=180/Math.PI,host=cv&&cv.parentNode;
  var dm=G.gs.demo;if(dm&&now-dm.at<dm.ms){x=dm.x;y=dm.y;src="demo";key="demo@"+Math.round(dm.at)}
  else if(t&&now-t.at<1500){x=t.x;y=t.y;src="tap";key="tap@"+Math.round(t.at)}
  else if(G.azLookAt&&now-G.azLookAt.at<400&&host&&host.classList.contains("mascot")){x=G.azLookAt.x;y=G.azLookAt.y;src="told";key=G.azLookAt.key}
  else if(host&&host.classList.contains("azfab")&&G.gd&&G.gd.cur&&G.gd.az){var M=gdTarget(G.gd.cur.item);if(M){x=M.x;y=M.y;src="tip";key="tip:"+G.gd.cur.item.id}}
  var a={yaw:0,pitch:0,lean:0,key:key,src:src,form:gl.form,ease:gl.o.ease_s,easeLean:gn.o.ease_s,x:x,y:y},cl=function(v,m){return Math.max(-m,Math.min(m,v))};
  if(x!=null&&cv&&cv.isConnected){var r=gdPR(cv),dx=x-(r.l+r.r)/2,dy=y-(r.t+(r.b-r.t)*AZ3D_HEAD_Y),ry=Math.atan2(dx,AZ3D_LOOK_Z)*R2D;
    a.raw={yaw:ry,pitch:Math.atan2(-dy,AZ3D_LOOK_Z)*R2D};
    if(gl.ok){a.yaw=cl(ry*gl.gain.size,gl.o.yaw_deg);a.pitch=cl(a.raw.pitch*gl.gain.size,gl.o.pitch_deg)}if(gn.ok)a.lean=cl(ry*AZ3D_LEAN_K*gn.gain.size,gn.o.lean_deg)}
  if(key!==was&&key!=="front"&&src!=="demo"){gesturePlay("look",{why:"toward "+({tap:"a tap",told:"the part told",tip:"the tip's target"})[src]});gesturePlay("lean",{why:"toward "+({tap:"a tap",told:"the part told",tip:"the tip's target"})[src]})}
  return a}
/* the bones the model has, for the Editor's signals: {head, body} (true when found), null before the model is drawn */
function az3dBonesNow(){var b=Azu3D.state().bones;return b?{head:!!b.head,body:!!b.body}:null}
/* the one canvas goes where Azu acts (_3.9 §7): the walk to the wall, the peek from behind a block, the guide's mascot in a tour, the
   Azu beside the ✦ that the tips move (the tip's figure); they never show together (the ✦'s Azu is not drawn during a tour), and if two
   ask at once the first of that order takes it, the other shows its still. Where Azu does not act, mascotStill() (mascot/models.js).
   Unity: one RenderTexture camera on the mascot, its RawImage parented to the active host */
function az3dHost(){return ph.querySelector(".azwalker")||ph.querySelector(".azpeek-in")||ph.querySelector(".mascot")||(gbAzu()?ph.querySelector(".azfab"):null)}
/* a host the canvas left shows its own drawing again */
function az3dShow(h){h.querySelectorAll("svg,.azgl,.azstill").forEach(function(x){x.style.display=""})}
function az3dPlace(){if(!az3dOn()){var o=ph.querySelector(".az3d");if(o){var h=o.parentNode;o.remove();az3dShow(h)}return}var c=Azu3D.canvas();if(!c){Azu3D.load();return}Azu3D.sync();
  var host=az3dHost();if(!host)return;
  if(c.parentNode!==host){if(c.parentNode)az3dShow(c.parentNode);host.querySelectorAll("svg,.azgl:not(.az3d),.azstill").forEach(function(x){x.style.display="none"});host.insertBefore(c,host.firstChild)}
  if(host.classList.contains("mascot"))host.classList.add("light");Azu3D.start()}
setInterval(az3dPlace,150);
on("renderGuide.after",function(){az3dPlace()});
on("azMouth.after",function(m,shape){Azu3D.viseme(shape)});
/* the gestures today's callers start through the director: the wave as the tour starts (once its words show, so the reading signal
   sees them), think while the answer comes (G.busy); the tour's stop ends its wave */
on("startTour.after",function(){gesturePlay("wave")});
on("stopTour.before",function(){gestureEnd("wave","the tour stopped")});
on("renderGuide.after",function(){if(G.busy)gesturePlay("think");else gestureEnd("think","the answer came")});
/* the ✦'s Azu is drawn again with the guide button: the canvas goes back at once (no still between two of its frames) */
on("fabLayer.after",function(){az3dPlace()});

/* ----- Editor: Guide tab > Azu: Mascot source, the 3D model's clips, Import, Generate from a picture ----- */
var AZ3D_GEN=[["Hyper3D Rodin","the add-on's shared trial key: no credit left on 2026-11-03","a Rodin key (Business plan) in the add-on"],
  ["Hunyuan 3D (Tencent)","about 20 a day on the web; 200 credits once on the API","a Tencent Cloud SecretId and SecretKey in the add-on; its licence may exclude the EU (check before use)"],
  ["Tripo","about 300 credits a month on the web (CC BY, not for commercial use)","a Tripo API key in the add-on"],
  ["Meshy","100 credits a month on the web (outputs CC BY 4.0)","the API starts at Pro (about $20 a month)"]];
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var r=rowEl(d,"s7mascot","Style");if(r)r.outerHTML=row("Mascot source",pseg("D.guide.azuStyle",["light","tile","glb"],["Tile of light","Tile (2.5D)","3D model (GLB)"]),"Tile of light: a glazed tile drawn by a shader (it turns to light to listen, think and travel). Tile (2.5D): the drawing. 3D model: a GLB with a skeleton, clips and morphs (built in Blender from the developer's picture), drawn by three.js here and by glTFast in Unity. Rive files and sprite sheets are other sources of the same contract (Unity import; the Lab does not draw them).");
  if(az3dOn()){var s=Azu3D.state(),i=s.info;
    addRows(d,"s7mascot",
      row("3D model",'<span class="uses">'+esc(s.failed?"Could not load three.js or the model ("+s.err+"): the guide shows the Tile of light.":!s.ready?"Loading…":s.src+" · clips: "+i.clips.join(", ")+" · morphs: "+i.morphs.join(", ")+(i.front?" · the front arm is its own mesh":"")+(s.bones&&s.bones.head?" · head bone: "+s.bones.head:" · no head bone: no look-at")+(s.bones&&s.bones.body?" · body bone: "+s.bones.body:" · no body bone: no lean"))+'</span>',"The guide's state picks the clip: idle; talk while it speaks; listen while the microphone is open; think while the answer comes; point when it points at a block; walk on the way to the wall; wave as the tour starts. The mouth opens with the words (the Open, Wide and Round morphs); it blinks every few seconds. Reduce Motion: still, no blink.",true)+
      row("Play a clip",'<div class="btnrow">'+AZ3D_CLIPS.map(function(c){return'<button class="del" type="button" data-az3d="'+c+'">'+c+'</button>'}).join("")+'</div>',"Plays the clip on the guide's mascot for three seconds (the guide opens if it is closed).",true)+
      row("Import…",'<label class="ubtn sm az3dimp">Choose a GLB…'+kFieldBare('type="file" accept=".glb,model/gltf-binary" data-az3dimport="1" hidden')+'</label>'+(s.lastImport?'<div class="uses az3dres">'+az3dReport(s.lastImport)+'</div>':""),"Checks a GLB against what the mascot needs: the clips (idle, talk, listen, think, point, walk, wave), the morphs (Blink, Open, Wide, Round), the front arm as its own mesh (drawn in front of the card), and its size. A file with clips replaces the chosen model in this Lab until another model is picked.",true)+
      row("Generate from a picture",'<table class="tbl az3dgen"><thead><tr><th>Generator</th><th>Free</th><th>To use it from Blender</th></tr></thead><tbody>'+AZ3D_GEN.map(function(g){return'<tr><td>'+esc(g[0])+'</td><td>'+esc(g[1])+'</td><td>'+esc(g[2])+'</td></tr>'}).join("")+'</tbody></table>',"A generator makes one textured model from the picture, in Blender (the blender-mcp add-on's AI Model Generation). There it gets its skeleton, clips and morphs, and is exported as a GLB to import here. The tile is modelled by script instead: a generator's tile is a lumpy slab with the face baked in.",true),"Walks to the wall")}
  return d.innerHTML});
function az3dReport(r){if(r.err)return esc(r.name+": not a GLB the loader can read ("+r.err+").");var i=r.info,p=[];
  p.push(i.missClips.length?"missing clips: "+i.missClips.join(", "):"all seven clips");p.push(i.missMorphs.length?"missing morphs: "+i.missMorphs.join(", "):"all four morphs");
  p.push(i.front?"the front arm is its own mesh":"no front-arm mesh (name one Azu_ArmFront) so the arm cannot be drawn in front of the card");p.push("size "+i.size.map(function(v){return v.toFixed(2)}).join(" × ")+" (1 = one tile; Unity scales it to 0.15 m on the wall)");
  return esc(r.name+": "+p.join(" · ")+".")}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-az3d]");if(!t)return;e.stopPropagation();if(!G.on){goScreen("main");if(ui.stop==="closed")sheetTo("half");renderPhone(false);startTour();pauseTour()}Azu3D.force(t.dataset.az3d,3000)},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.az3dimport||!t.files||!t.files[0])return;e.stopPropagation();Azu3D.importFile(t.files[0]).then(function(){renderEditorLater()})},true);
/* choosing the source loads the model (once) */
on("renderEditor.after",function(){if(az3dOn())Azu3D.load()});
/* the row's demo: the guide's Azu drawn by that source */
rowDemos({"D.guide.azuStyle":{tour:"g1",ring:".mascot"}});
