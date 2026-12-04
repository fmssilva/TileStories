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
/* (P8.2: celebrate, shrug, whisper and sit keyed on every model by rig_meshy.py's add_clips; the clips played once and held at their
   last frame: AZ3D_ONCE) */
/* (P8.3: knock, the Attention family's forward reach knocking twice, keyed the same way) */
var AZ3D_CLIPS=["idle","talk","listen","think","point","walk","wave","celebrate","shrug","whisper","sit","knock"],AZ3D_MORPHS=["Blink","Open","Wide","Round"],AZ3D_ONCE=["point","celebrate","shrug","knock"];
/* the bones the look-at and the lean pose when a model names none of its own (an imported GLB): the Blender rig's, then Mixamo's */
var AZ3D_BONES={head:["head","mixamorig:Head"],body:["body","mixamorig:Spine"]};
/* the look's geometry on the phone: the head's point in the figure's box (from its top), the depth that turns a distance on the phone
   into an angle (atan2(dx, Z)), and how much of the head's turn the body leans (tuned by eye on the captures) */
var AZ3D_HEAD_Y=0.3,AZ3D_LOOK_Z=140,AZ3D_LEAN_K=0.5;
var Azu3D=(function(){var T=null,GL=null,cv=null,R=null,scene=null,cam=null,model=null,mixer=null,acts={},raf=0,last=0,bones={head:null,body:null},
    LK={yaw:0,pitch:0,lean:0,key:"",to:null},ST={yaw:0,tilt:0,lean:0,head:0,drop:0,bend:0,grow:1,key:"",to:null},clipQ=null,clipB=null,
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
  /* the front arm (the GLB's own mesh, _3.7 section 1): drawn alone in a second pass for the sit (call 96 b) */
  var fronts=[];
  function use(g,src,want){if(model)scene.remove(model);model=g.scene;scene.add(model);bones=findBones(want);fronts=[];model.traverse(function(o){if(o.isMesh&&/armfront|front_?arm/i.test(o.name))fronts.push(o)});LK={yaw:0,pitch:0,lean:0,key:"",to:null};ST={yaw:0,tilt:0,lean:0,head:0,drop:0,bend:0,grow:1,key:"",to:null};
    if(!model.userData.azY0)model.userData.azY0={y:model.position.y,ry:model.rotation.y,rz:model.rotation.z};
    var box=bounds(model),c=box.getCenter(new T.Vector3()),sz=box.getSize(new T.Vector3()),h=Math.max(sz.y,sz.x)*1.15;st.height=sz.y;
    cam.position.set(c.x,c.y,c.z+sz.z/2+h/2/Math.tan(14*Math.PI/180));cam.lookAt(c);
    /* its feet on the canvas (a share of its height): every growth scales about them (call 102 b: it grows in place, never off it) */
    cam.updateMatrixWorld(true);var fv=new T.Vector3(c.x,box.min.y,c.z).project(cam);st.feet=Math.max(.5,Math.min(1,(1-fv.y)/2));if(cv)cv.style.setProperty("--az-feet",(st.feet*100).toFixed(1)+"%");
    mixer=new T.AnimationMixer(model);acts={};g.animations.forEach(function(a){var x=mixer.clipAction(a);if(AZ3D_ONCE.indexOf(a.name)>=0){x.setLoop(T.LoopOnce);x.clampWhenFinished=true}acts[a.name]=x});
    st.clip="";st.src=src;st.info=check(g);st.bones={head:bones.head&&bones.head.name,body:bones.body&&bones.body.name};play("idle",0);if(G.azProp)propPut(G.azProp.id)}
  function morph(name,v){if(!model)return;model.traverse(function(o){var i=o.morphTargetDictionary&&o.morphTargetDictionary[name];if(i!==undefined)o.morphTargetInfluences[i]=v})}
  /* a clip's weight: how much of it plays over the rest pose (a gesture's Calm form or the liveliness' gain: celebrate smaller); 1 else */
  function play(name,fade,w){if(!acts[name])name=acts.idle?"idle":Object.keys(acts)[0];if(!name||name===st.clip)return;var nx=acts[name],cu=acts[st.clip];
    nx.setEffectiveWeight(w==null?1:w);nx.reset().play();if(cu&&fade){nx.crossFadeFrom(cu,fade,false)}else if(cu)cu.stop();st.clip=name}
  /* the look-at and the lean (gestures look and lean; Unity: LateUpdate rotations of the head and the spine, or Animation Rigging's
     Multi-Aim Constraint, clamped, on an additive layer): after the mixer, each bone turned in the world by its angle (yaw about the up
     axis, pitch about the screen's horizontal, the lean about the view axis), so the clip's own motion stays under it. Eased toward the
     target (the record's ease_s); the still form (Reduce Motion) sets the angles at once and keeps them until the target changes */
  function turn(b,q){var pq=b.parent.getWorldQuaternion(new T.Quaternion());b.quaternion.premultiply(pq.clone().invert().multiply(q).multiply(pq))}
  /* the placement's stance (P8.1, the gestures edge, sit and hop; Unity: the root's yaw and position and the spine's rotation in
     LateUpdate, the hop's crouch / air / land the Animator's): the root turned side on (its yaw about the up axis), dropped for a crouch
     (a share of the model's height: never a scale), the body leaning in the screen's plane (toward +x, degrees) and bent forward (about
     the screen's horizontal), the head's base turn (toward +x); eased like the look, set at once under Reduce Motion. The growth (P8.3:
     Come closer and the knock, toward the glass; call 102 b: an Expression gesture; Unity: the RawImage's scale, its pivot at the feet)
     is the canvas' scale about the figure's feet, at most 1.25 */
  function stance(dt,now){var s=az3dStance(cv,now),D2R=Math.PI/180,k=s.form==="still"||s.key!==ST.key&&s.at?1:1-Math.exp(-dt/Math.max(.01,s.ease)),z=model.userData.azY0;
    ["yaw","tilt","lean","head","drop","bend","grow"].forEach(function(n){ST[n]+=(s[n]-ST[n])*k;if(Math.abs(ST[n]-s[n])<1e-3)ST[n]=s[n]});ST.key=s.key;ST.to=s;
    var sc=Math.min(1.25,ST.grow+(s.pulse||0));cv.style.scale=sc!==1?sc.toFixed(3):"";model.rotation.y=z.ry+ST.yaw*D2R;model.rotation.z=z.rz-ST.tilt*D2R;model.position.y=z.y-ST.drop*(st.height||1)}
  function pose(dt,now){stance(dt,now);if(!bones.head&&!bones.body)return;var a=az3dAim(cv,now,LK.key),L=LK,D2R=Math.PI/180;
    if(a.form==="still"){if(a.key!==L.key){L.yaw=a.yaw;L.pitch=a.pitch;L.lean=a.lean}}
    else{var k=1-Math.exp(-dt/Math.max(.01,a.ease)),kl=1-Math.exp(-dt/Math.max(.01,a.easeLean));L.yaw+=(a.yaw-L.yaw)*k;L.pitch+=(a.pitch-L.pitch)*k;L.lean+=(a.lean-L.lean)*kl}
    L.key=a.key;L.to=a;model.updateMatrixWorld(true);
    if(bones.body){clipB=bones.body.getWorldQuaternion(new T.Quaternion())}if(bones.body&&(L.lean||ST.lean||ST.bend)){turn(bones.body,new T.Quaternion().setFromAxisAngle(new T.Vector3(0,0,1),-(L.lean+ST.lean)*D2R).multiply(new T.Quaternion().setFromAxisAngle(new T.Vector3(1,0,0),ST.bend*D2R)));bones.body.updateMatrixWorld(true)}
    if(bones.head){clipQ=bones.head.getWorldQuaternion(new T.Quaternion());
      if(L.yaw||L.pitch||ST.head)turn(bones.head,new T.Quaternion().setFromAxisAngle(new T.Vector3(0,1,0),(L.yaw+ST.head)*D2R).multiply(new T.Quaternion().setFromAxisAngle(new T.Vector3(1,0,0),-L.pitch*D2R)))}}
  function frame(now){raf=0;if(!cv||!cv.isConnected||!model)return;var dt=Math.min(.05,(now-(last||now))/1000);last=now;
    var want=st.force&&now<st.forceTill?st.force:az3dWant(),still=motionOf("mascot")!=="play"||want==="idle"&&motionOf("ambient loop")!=="play",c=G.gs.cur,
      gw=c&&c.o&&c.o.clip===want?c.o:null;play(want,.25,gw&&gw.weight!=null?gw.weight:1);
    /* the mixer writes a bone only when its value changed since its last write (three.js PropertyMixer): so after each render the head
       and the body go back to what the clip gave them (azClip), never to the rest pose, or a held pose (a still form, a frozen frame,
       listen's tilt) would lose its head and body after its first frame */
    /* under Reduce Motion a clip holds its still pose (the record's still_t: celebrate's landed pose, arms up), else its first frame; a
       freeze (the prints, the tests) holds a share of the clip's time */
    var len=acts[st.clip]?acts[st.clip].getClip().duration:0;
    /* (a clip played once is paused at its end: a held time must move it again) */
    if(st.freeze!=null||still){if(acts[st.clip])acts[st.clip].paused=false;mixer.setTime((st.freeze!=null?st.freeze:gw&&gw.still_t||0)*len)}else mixer.update(dt);
    ["head","body"].forEach(function(k){if(bones[k])bones[k].userData.azClip=bones[k].quaternion.clone()});pose(dt,now);
    Object.keys(st.mouth).forEach(function(k){st.mouth[k]+=(st.to[k]-st.mouth[k])*Math.min(1,dt*18);morph(k,st.mouth[k])});
    if(now>st.nextBlink){st.blinkT=now;st.nextBlink=now+2500+Math.random()*2500}morph("Blink",!still&&now-st.blinkT<140?1:0);
    /* the head bone's place on the canvas (a share of its width and height), as drawn: what a tip's bubble follows through a hop's
       crouch and lean (guidance/present.js's gdBubFollow; Unity: the head Transform projected each frame) */
    if(bones.head){var hv=bones.head.getWorldPosition(new T.Vector3()).project(cam);st.headAt={x:(hv.x+1)/2,y:(1-hv.y)/2}}
    propTick(now);frontPass();R.render(scene,cam);["head","body"].forEach(function(k){if(!bones[k])return;bones[k].userData.azPosed=bones[k].getWorldQuaternion(new T.Quaternion());if(bones[k].userData.azClip)bones[k].quaternion.copy(bones[k].userData.azClip)});st.frames++;raf=requestAnimationFrame(frame)}
  /* the sit's second pass (call 96 b; Unity: the MascotFront camera, its culling mask the front arm's layer): the front-arm mesh alone,
     the same camera and pose, copied into the sit's front box (.azsit-front, over the card); the full figure is drawn after it */
  function armOnly(fn){var hid=[];model.traverse(function(o){if(o.isMesh&&fronts.indexOf(o)<0&&o.visible){o.visible=false;hid.push(o)}});try{R.render(scene,cam);return fn()}finally{hid.forEach(function(o){o.visible=true})}}
  /* round P10.11 (call 190 a): the prop the guide wears (mascot/props.js azPropMesh, Unity MascotProp): built in the head's units, set
     in the world at the top of the head (the model's top over the head bone: the head's height its unit), then parented to the head
     bone keeping that place, so it follows every turn and clip; a model with no head bone carries it on its root. Its drop onto the
     head (PROP_RULES; none when still) plays in the frame */
  var prop=null;
  function propPut(id){if(prop){if(prop.parent)prop.parent.remove(prop);prop=null}st.prop=id||"";st.propOn="";if(!id||!model)return;var g=azPropMesh(T,id);if(!g)return;
    model.updateMatrixWorld(true);var box=bounds(model),top=box.max.y,hb=bones.head?bones.head.getWorldPosition(new T.Vector3()):box.getCenter(new T.Vector3()),h=Math.max(.05,(top-hb.y)||box.getSize(new T.Vector3()).y*.3);
    g.position.set(hb.x,top-h*.02,hb.z);g.scale.setScalar(h);scene.add(g);g.updateMatrixWorld(true);(bones.head||model).attach(g);g.userData.azS=g.scale.clone();g.userData.azP=g.position.clone();prop=g;st.propOn=bones.head?"head":"root";st.propT0=performance.now()}
  function propTick(now){if(!prop)return;var a=G.azProp,k=a&&!a.still?Math.min(1,(now-st.propT0)/(PROP_RULES.drop_s*1000)):1,e=.6+.4*k+PROP_RULES.over*Math.sin(Math.PI*k),s=prop.userData.azS;
    prop.scale.set(s.x*e,s.y*e,s.z*e)}
  function frontPass(){var f=cv.parentNode&&cv.parentNode.classList.contains("azpeek-in")&&ph.querySelector(".azsit-front");if(!f||!fronts.length)return;
    var c=f.querySelector("canvas");if(!c){c=document.createElement("canvas");c.className="az3d-front";c.width=cv.width;c.height=cv.height;f.appendChild(c)}
    armOnly(function(){var x=c.getContext("2d");x.clearRect(0,0,c.width,c.height);x.drawImage(cv,0,0)})}
  return{
    load:function(){if(st.loading)return st.loading;if(isSelfTest()){st.failed=true;st.err="not loaded in the self-test";return st.loading=Promise.resolve()}var m=az3dModel();st.loading=lib().then(function(){view();return get(m)})
      .then(function(g){use(g,m.name,m.bones);st.model=m.id;st.ready=true;az3dPlace();if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()}).catch(function(e){st.failed=true;st.err=String(e&&e.message||e);console.warn("Azu3D",e);if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()});return st.loading},
    /* Import: a GLB from the developer's computer, checked against the contract; it replaces the built-in one when it has clips */
    importFile:function(file){return lib().then(function(){if(!cv)view();return file.arrayBuffer()}).then(parse).then(function(g){var info=check(g);if(g.animations.length){use(g,file.name);st.model=az3dModel().id;st.ready=true;az3dPlace()}st.lastImport={name:file.name,info:info};return info})
      .catch(function(e){st.lastImport={name:file.name,err:String(e&&e.message||e)};return null})},
    /* the Editor picked another model: parse it (once) and draw it; an imported file stays until the next pick */
    sync:function(){var m=az3dModel();if(!st.ready||st.swapping||st.model===m.id)return;st.swapping=true;
      get(m).then(function(g){use(g,m.name,m.bones);st.model=m.id;st.swapping=false;if(ed.querySelector('[data-fo="s7mascot"]'))renderEditorLater()}).catch(function(e){st.swapping=false;st.model=m.id;st.err=String(e&&e.message||e);console.warn("Azu3D",e)})},
    /* the prop worn now (mascot/props.js azPropWear / azPropOff; null takes it off); st.prop and st.propOn ("head" | "root") say it */
    prop:function(id){st.prop=id||"";if(st.ready)propPut(id)},
    /* the prop's place in the model (tests, the Editor): its parent bone's name, its meshes, its world box's centre against the head bone */
    propInfo:function(){if(!prop)return null;var n=0;prop.traverse(function(o){if(o.isMesh)n++});var b=new T.Box3().setFromObject(prop),c=b.getCenter(new T.Vector3()),hb=bones.head?bones.head.getWorldPosition(new T.Vector3()):null;
      return{parent:prop.parent&&prop.parent.name||"",head:bones.head&&bones.head.name||"",meshes:n,above:hb?c.y-hb.y:null,scale:prop.scale.x}},
    canvas:function(){return st.ready?cv:null},start:function(){if(st.ready&&!raf)raf=requestAnimationFrame(frame)},
    /* a continuous mouth (mascot/mouth.js: Azure's facial curves, or the loudness): the morphs ease to these each frame */
    mouthTo:function(o,w,r){st.to={Open:o||0,Wide:w||0,Round:r||0}},
    viseme:function(shape){var m={A:{Open:1},E:{Wide:.8,Open:.3},O:{Round:1},big:{Open:.8,Wide:.3},chew:{Open:.4},surprised:{Round:.8,Open:.3}}[shape]||{};st.to={Open:m.Open||0,Wide:m.Wide||0,Round:m.Round||0}},
    force:function(clip,ms){st.force=clip;st.forceTill=performance.now()+(ms||3000)},
    /* hold the clip now at a share of its time (null: play on): the strips' and the tests' frames */
    freeze:function(t){st.freeze=t==null?null:t},
    /* the front arm's opaque part now, as a share of the canvas ({l, t, r, b}), the arm drawn alone in the current pose; null without the
       live model or a front-arm mesh (kept 300 ms: the sit asks it while it searches its spot) */
    frontFig:function(){if(!st.ready||!model||!fronts.length)return null;var now=performance.now();if(st.ff&&now-st.ffAt<300)return st.ff;
      var f=armOnly(function(){return gdFigPx(cv,cv.width,cv.height)});R.render(scene,cam);st.ff=f;st.ffAt=now;return f},
    /* how much of the frame the whole model takes: the largest |x| or |y| of its box's corners on the screen (1 = the edge) */
    fits:function(){if(!model)return null;var b=bounds(model),m=0;[b.min.x,b.max.x].forEach(function(x){[b.min.y,b.max.y].forEach(function(y){[b.min.z,b.max.z].forEach(function(z){var v=new T.Vector3(x,y,z).project(cam);m=Math.max(m,Math.abs(v.x),Math.abs(v.y))})})});return m},
    /* the look now: the angles applied (degrees), the target's, its source and key, the form, the bones */
    look:function(){return{yaw:LK.yaw,pitch:LK.pitch,lean:LK.lean,to:LK.to,key:LK.key,bones:st.bones||null}},
    /* the stance now (degrees and the drop's share of the height) and its target (az3dStance's) */
    stance:function(){return{yaw:ST.yaw,tilt:ST.tilt,lean:ST.lean,head:ST.head,drop:ST.drop,bend:ST.bend,grow:ST.grow,key:ST.key,to:ST.to}},
    /* the turns measured on the bones: the head's world rotation now against its rotation before the look (the clip and the lean), as
       the angles that turn the view axis (+z, toward the visitor); the body's against its clip pose, as its up axis' tilt to the screen's
       right; null without a head bone */
    /* (the pose as drawn: azPosed, kept at the render, before the bones go back to the clip's value) */
    aim:function(){if(!bones.head||!clipQ)return null;var q=(bones.head.userData.azPosed||bones.head.getWorldQuaternion(new T.Quaternion())).clone().multiply(clipQ.clone().invert()),v=new T.Vector3(0,0,1).applyQuaternion(q),R2D=180/Math.PI,out={yaw:Math.atan2(v.x,v.z)*R2D,pitch:Math.atan2(v.y,Math.hypot(v.x,v.z))*R2D,clip:clipQ.toArray()};
      if(bones.body&&clipB){var u=new T.Vector3(0,1,0).applyQuaternion((bones.body.userData.azPosed||bones.body.getWorldQuaternion(new T.Quaternion())).clone().multiply(clipB.clone().invert()));out.lean=Math.atan2(u.x,u.y)*R2D}return out},
    state:function(){return st},morphNow:function(name){var v=null;if(model)model.traverse(function(o){var i=o.morphTargetDictionary&&o.morphTargetDictionary[name];if(i!==undefined)v=o.morphTargetInfluences[i]});return v},
    pixel:function(){if(!R)return null;var g=R.getContext(),px=new Uint8Array(4);g.readPixels(128,128,1,1,g.RGBA,g.UNSIGNED_BYTE,px);return Array.from(px)}}})();
/* the guide's state picks the clip; a gesture's clip only while the director has it in play (mascot/director.js): think, wave,
   celebrate, shrug, whisper; on a block's edge the sit (its arms over the edge), which the tour's point does not take from it */
function az3dWant(){var m=ph.querySelector(".mascot"),ts=m&&m.dataset.state,now=performance.now(),c=gestureNow(),g=c&&gestureOf(c.id);
  if(G.azWalk||ph.querySelector(".azwalker:not(.arrived)"))return"walk";if(ts==="listening")return"listen";if((G.azThinkTill||0)>now)return"think";
  if(c&&c.id==="remind")return now-c.at<(c.o.look_s||0)*1000?"idle":"point";
  if(g&&g.o.does==="clip"&&c.id!=="point")return g.o.clip;
  if(G.azSit&&G.azSit.hold&&ph.querySelector(".azsit .azpeek-in canvas"))return"sit";
  if(m&&m.classList.contains("pointing")||gestureIn("point"))return"point";if(ts==="speaking")return"talk";return"idle"}
/* what the head looks at, as the angles it turns to (degrees, clamped): the Editor's ▶ (its point, 2.5 s); for 1.5 s a thing the visitor taps; during a tour the part being
   told (the point the figure points at, guide/dock.js's G.azLookAt); a tip's target while the canvas is the tip's figure; else the
   visitor (0, 0). A point on the phone becomes the camera's angles from the head's point on the figure (AZ3D_HEAD_Y, AZ3D_LOOK_Z); the
   lean follows the turn (AZ3D_LEAN_K). Each through the director (look, lean): Mascot Off, the motion's form, the liveliness' gain. A new
   target is one decision of each */
function az3dAim(cv,now,was){var gl=gestureMay("look"),gn=gestureMay("lean"),t=G.gs.tap,x=null,y=null,src="front",key="front",R2D=180/Math.PI,host=cv&&cv.parentNode;
  /* (P8.3: Remind looks at the visitor first, then at the thing again; the idle Look around turns the head left, right and back) */
  var cg=gestureNow(),rem=cg&&cg.id==="remind"&&now-cg.at<(cg.o.look_s||0)*1000,ard=cg&&cg.id==="around";
  var dm=G.gs.demo;if(rem){src="visitor";key="visitor@"+Math.round(cg.at)}else if(ard){src="idle";key="around@"+Math.round(cg.at)}
  else if(dm&&now-dm.at<dm.ms){x=dm.x;y=dm.y;src="demo";key="demo@"+Math.round(dm.at)}
  else if(t&&now-t.at<1500){x=t.x;y=t.y;src="tap";key="tap@"+Math.round(t.at)}
  else if(G.azLookAt&&now-G.azLookAt.at<400&&host&&(host.classList.contains("mascot")||host.classList.contains("az-wall"))){x=G.azLookAt.x;y=G.azLookAt.y;src="told";key=G.azLookAt.key}
  else if(host&&host.classList.contains("azfab")&&G.gd&&G.gd.cur&&G.gd.az){var M=gdTarget(G.gd.cur.item);if(M){x=M.x;y=M.y;src="tip";key="tip:"+G.gd.cur.item.id}}
  var a={yaw:0,pitch:0,lean:0,key:key,src:src,form:gl.form,ease:gl.o.ease_s,easeLean:gn.o.ease_s,x:x,y:y},cl=function(v,m){return Math.max(-m,Math.min(m,v))};
  /* the liveliness' gain is applied once: the director's clamps (o) are already at the gain, and the raw angle is scaled by the same
     gain, so clamp(g*raw, g*max) = g*clamp(raw, max): Calm turns g x the Lively turn for every target, near or far (tests/test12k) */
  if(x!=null&&cv&&cv.isConnected){var r=gdPR(cv),dx=x-(r.l+r.r)/2,dy=y-(r.t+(r.b-r.t)*AZ3D_HEAD_Y),ry=Math.atan2(dx,AZ3D_LOOK_Z)*R2D;
    a.raw={yaw:ry,pitch:Math.atan2(-dy,AZ3D_LOOK_Z)*R2D};
    if(gl.ok){a.yaw=cl(ry*gl.gain.size,gl.o.yaw_deg);a.pitch=cl(a.raw.pitch*gl.gain.size,gl.o.pitch_deg)}if(gn.ok)a.lean=cl(ry*AZ3D_LEAN_K*gn.gain.size,gn.o.lean_deg)}
  if(ard){var u=Math.max(0,Math.min(1,(now-cg.at)/((cg.o.dur_s||3)*1000))),sw=u<.4?-Math.sin(Math.PI*u/.8):u<.8?Math.sin(Math.PI*(u-.4)/.4)*.8:0;a.yaw=sw*cg.o.yaw_deg;a.pitch=(u<.8?1:0)*cg.o.pitch_deg*.5;a.ease=cg.o.ease_s}
  if(key!==was&&key!=="front"&&src!=="demo"&&src!=="idle"){var tw={tap:"a tap",told:"the part told",tip:"the tip's target",visitor:"the visitor (Remind)"}[src];gesturePlay("look",{why:"toward "+tw});gesturePlay("lean",{why:"toward "+tw})}
  return a}
/* the placement's stance (P8.1): what the host's place asks of the figure, through the director (the gestures edge, sit, hop: Mascot
   Off, the motion's form, the liveliness' gain). The host carries its place (data-az-place: edge-left, edge-right, sit; the placers set
   it, mascot/placement.js); a hop in flight is G.azHop {host, at, ms, dir}. Returns the targets {yaw, lean, head, drop, bend} (degrees;
   drop a share of the height), its ease, its form and a key (a new place is one decision). The edge lean: side on (the root turned by
   root_yaw_deg: facing in, its back to the edge), the body pressed to the edge (lean_deg toward it), the
   face turned toward the screen's middle (face_deg from the front: the head turns by face - root). The hop: crouch, air, land by its
   phase (hopPhase). Unity: AzuStance (plain C#) read by the mascot's LateUpdate */
function az3dStance(cv,now){var host=cv&&cv.parentNode,pl=host&&host.dataset&&host.dataset.azPlace||"",out={yaw:0,tilt:0,lean:0,head:0,drop:0,bend:0,grow:1,ease:.25,form:"full",key:pl,at:0};
  if(/^edge-/.test(pl)){var d=gestureMay("edge");if(d.ok){var o=d.o,sd=pl==="edge-right"?1:-1,root=-sd*o.root_yaw_deg;
    out.form=d.form;out.ease=o.ease_s;out.yaw=root;out.tilt=sd*o.tilt_deg;out.lean=sd*o.lean_deg;out.head=-sd*o.face_deg-root}}
  /* (h.freeze: a phase held still, for the prints and the tests) */
  var h=G.azHop;if(h&&host&&h.host===host&&(h.freeze!=null||now<h.at+h.ms)){var dh=gestureMay("hop");if(dh.ok){var ph0=hopPhase(h.freeze!=null?h.freeze:(now-h.at)/h.ms),oh=dh.o;
    out.key="hop";out.ease=.05;out.form=dh.form;out.drop=ph0.crouch*oh.crouch;out.bend=ph0.crouch*oh.bend_deg-ph0.air*4;out.lean+=ph0.air*h.dir*oh.lean_deg}}
  /* (P8.3) Come closer and the knock: toward the glass, the body bent to the visitor and the figure grown (its gain, at most 1.25; none
     under Reduce Motion: the pose set at once); the idle weight shift: the root tips onto one side and dips, then settles */
  var cg=gestureNow();
  /* call 102 b: an Expression gesture grows the figure while it plays (mascot/expression.js's expGrowOf: its knob, Calm, Reduce Motion,
     the words the grown figure would cover), eased in over its start and back after its end */
  var gx=host&&host===az3dHost()?expGrowOf(cg,host):null;if(gx&&gx.k!==1){out.key+="|grow";out.ease=D.guide.gestureGrow.ease_s;out.grow=gx.k}
  if(cg&&host&&host===az3dHost()&&(cg.id==="closer"||cg.id==="knock")){var oc=cg.o,gs=gestureGainFor(guideLife()).size;
    out.key+="|"+cg.id;out.ease=oc.ease_s||.3;out.form=cg.form;out.bend+=oc.bend_deg||0;out.grow=cg.form==="still"?1:Math.min(1.25,1+((oc.scale||1)-1)*gs);
    /* each knock: a short push against the glass (a pulse on the scale, not eased; a held frame's share when frozen), none when still */
    if(cg.id==="knock"&&cg.form!=="still"){var fz=Azu3D.state().freeze,uk=fz!=null?fz:(now-cg.at)/((oc.dur_s||1.6)*1000);out.pulse=0.04*gs*Math.max(0,1-Math.abs(uk-oc.tap1)/.07,1-Math.abs(uk-oc.tap2)/.07)}}
  if(cg&&cg.id==="shift"){var us=Math.max(0,Math.min(1,(now-cg.at)/((cg.o.dur_s||2.4)*1000))),ws=Math.sin(Math.PI*us);out.key+="|shift";out.ease=.08;out.tilt+=(cg.o.side||1)*cg.o.tilt_deg*ws;out.drop+=(cg.o.drop||0)*ws}
  return out}
/* the bones the model has, for the Editor's signals: {head, body} (true when found), null before the model is drawn */
function az3dBonesNow(){var b=Azu3D.state().bones;return b?{head:!!b.head,body:!!b.body}:null}
/* the one canvas goes where Azu acts (_3.9 §7): the walk to the wall, the peek from behind a block, the guide's mascot in a tour, the
   Azu beside the ✦ that the tips move (the tip's figure); they never show together (the ✦'s Azu is not drawn during a tour), and if two
   ask at once the first of that order takes it, the other shows its still. Where Azu does not act, mascotStill() (mascot/models.js).
   Unity: one RenderTexture camera on the mascot, its RawImage parented to the active host */
/* (call 102 a: with the guide's panel at Full the panel covers the tour's figure, so an Expression gesture plays on the panel's own small
   Azu, its avatar in the panel's head: the live canvas moves there while it plays (expAvatarActs), then back. Unity: the same
   RenderTexture shown in the avatar's element, no second camera) */
/* (round P10.11, call 190 a: a story's cameo card carries the guide's figure, .st-guide, in its costume: world/story-show.js) */
/* (round L2f: Hello's Azu, once formed from its tile, is the live 3D model: the first pages' .gdpg-azu, guidance/present.js) */
function az3dHost(){return ph.querySelector(".gdpg-art.gd-formed .gdpg-azu")||ph.querySelector(".azwalker")||ph.querySelector(".st-guide")||ph.querySelector(".azpeek-in")||(expAvatarActs()?expAvatar():null)||az3dShown(ph.querySelector(".mascot"))||(gbAzu()?ph.querySelector(".azfab"):null)}
/* a host out of the layout (round V1d: the tour's figure while the card is the Mini) never takes the model from the one shown */
function az3dShown(h){return h&&h.getClientRects().length?h:null}
/* a host the canvas left shows its own drawing again: the model's still (mascotStill()) */
function az3dShow(h){h.querySelectorAll(".azstill").forEach(function(x){x.style.display=""})}
/* the fallback: until the model draws (loading, the self-test, file://, three.js or WebGL failing) every host keeps its still */
function az3dPlace(){var c=Azu3D.canvas();if(!c){Azu3D.load();return}Azu3D.sync();
  var host=az3dHost();if(!host)return;
  if(c.parentNode!==host){if(c.parentNode)az3dShow(c.parentNode);host.querySelectorAll(".azstill").forEach(function(x){x.style.display="none"});host.insertBefore(c,host.firstChild)}
  if(host.classList.contains("mascot"))host.classList.add("live");Azu3D.start()}
setInterval(az3dPlace,150);
on("renderGuide.after",function(){az3dPlace()});
/* the gestures today's callers start through the director: the wave as the tour starts, think while the answer comes (G.busy); the
   tour's stop ends its wave. The wave arrives with the tour's first words (call 102 c, as a tip's gesture does: ctx.arrive): decided
   before they show, so it plays with the voice off too; after it the reading rule holds (a gesture that does not arrive with its words
   waits while the visitor reads them) */
on("startTour.before",function(){gesturePlay("wave",{arrive:true})});
on("stopTour.before",function(){gestureEnd("wave","the tour stopped")});
on("renderGuide.after",function(){if(G.busy)gesturePlay("think");else gestureEnd("think","the answer came")});
/* the ✦'s Azu is drawn again with the guide button: the canvas goes back at once (no still between two of its frames) */
on("fabLayer.after",function(){az3dPlace()});

/* ----- Editor: Guide tab > the mascot > Look's Model tools: the 3D model's clips, Import, Generate from a picture ----- */
var AZ3D_GEN=[["Hyper3D Rodin","the add-on's shared trial key: no credit left on 2026-11-03","a Rodin key (Business plan) in the add-on"],
  ["Hunyuan 3D (Tencent)","about 20 a day on the web; 200 credits once on the API","a Tencent Cloud SecretId and SecretKey in the add-on; its licence may exclude the EU (check before use)"],
  ["Tripo","about 300 credits a month on the web (CC BY, not for commercial use)","a Tripo API key in the add-on"],
  ["Meshy","100 credits a month on the web (outputs CC BY 4.0)","the API starts at Pro (about $20 a month)"]];
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var s=Azu3D.state(),i=s.info;
  addRows(d,"s7mascot",
      row("3D model",'<span class="uses">'+esc(s.failed?"Could not load three.js or the model ("+s.err+"): the guide shows the model's still picture.":!s.ready?"Loading…":s.src+" · clips: "+i.clips.join(", ")+" · morphs: "+i.morphs.join(", ")+(i.front?" · the front arm is its own mesh":"")+(s.bones&&s.bones.head?" · head bone: "+s.bones.head:" · no head bone: no look-at")+(s.bones&&s.bones.body?" · body bone: "+s.bones.body:" · no body bone: no lean"))+'</span>',"The guide's state picks the clip: idle; talk while it speaks; listen while the microphone is open; think while the answer comes; point when it points at a block; walk on the way to the wall; wave as the tour starts. The mouth opens with the words (the Open, Wide and Round morphs); it blinks every few seconds. Reduce Motion: still, no blink.",true)+
      row("Play a clip",'<div class="btnrow">'+AZ3D_CLIPS.map(function(c){return'<button class="del" type="button" data-az3d="'+c+'">'+c+'</button>'}).join("")+'</div>',"Plays the clip on the guide's mascot for three seconds (the guide opens if it is closed).",true)+
      row("Import…",'<label class="ubtn sm az3dimp">Choose a GLB…'+kFieldBare('type="file" accept=".glb,model/gltf-binary" data-az3dimport="1" hidden')+'</label>'+(s.lastImport?'<div class="uses az3dres">'+az3dReport(s.lastImport)+'</div>':""),"Checks a GLB against what the mascot needs: the clips (idle, talk, listen, think, point, walk, wave), the morphs (Blink, Open, Wide, Round), the front arm as its own mesh (drawn in front of the card), and its size. A file with clips replaces the chosen model in this Lab until another model is picked.",true)+
      row("Generate from a picture",'<table class="tbl az3dgen"><thead><tr><th>Generator</th><th>Free</th><th>To use it from Blender</th></tr></thead><tbody>'+AZ3D_GEN.map(function(g){return'<tr><td>'+esc(g[0])+'</td><td>'+esc(g[1])+'</td><td>'+esc(g[2])+'</td></tr>'}).join("")+'</tbody></table>',"A generator makes one textured model from the picture, in Blender (the blender-mcp add-on's AI Model Generation). There it gets its skeleton, clips and morphs, and is exported as a GLB to import here. The tile is modelled by script instead: a generator's tile is a lumpy slab with the face baked in.",true),"Walks to the wall");
  return d.innerHTML});
function az3dReport(r){if(r.err)return esc(r.name+": not a GLB the loader can read ("+r.err+").");var i=r.info,p=[];
  p.push(i.missClips.length?"missing clips: "+i.missClips.join(", "):"all "+AZ3D_CLIPS.length+" clips");p.push(i.missMorphs.length?"missing morphs: "+i.missMorphs.join(", "):"all four morphs");
  p.push(i.front?"the front arm is its own mesh":"no front-arm mesh (name one Azu_ArmFront) so the arm cannot be drawn in front of the card");p.push("size "+i.size.map(function(v){return v.toFixed(2)}).join(" × ")+" (1 = one tile; Unity scales it to 0.15 m on the wall)");
  return esc(r.name+": "+p.join(" · ")+".")}
ed.addEventListener("click",function(e){var t=e.target.closest("[data-az3d]");if(!t)return;e.stopPropagation();if(!G.on){goScreen("main");if(ui.stop==="closed")sheetTo("half");renderPhone(false);startTour();pauseTour()}Azu3D.force(t.dataset.az3d,3000)},true);
ed.addEventListener("change",function(e){var t=e.target;if(!t.dataset||!t.dataset.az3dimport||!t.files||!t.files[0])return;e.stopPropagation();Azu3D.importFile(t.files[0]).then(function(){renderEditorLater()})},true);
/* the Editor drawn loads the model (once) */
on("renderEditor.after",function(){Azu3D.load()});
