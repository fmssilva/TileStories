/* The wall's file hosts (round P9.3, calls 114-115; study _4.4 §4.1, §4.7, §9.5): the Wall Life templates that play a record (a use's
   media: `media:<id>`), each down the fixed ladder (core/media.js mediaRung: the file, its code twin, its still, never silent: the use's
   line says which rung plays and why, lifeHostNow). Canvas and WebGL only (the Unity lint: no CSS mask or blend).
   - Living panel (part "video"): a stacked-alpha MP4 (colour on top, matte below) decoded through the stage's one WebGL renderer
     (media/stage.js) into the wall canvas at the record's box: the matte feathered at the box's edge, the grout re-laid (the wall's own
     joints kept over the clip, so the grid never swims), the palette locked to the wall's art (the style guide's colours), frame 0
     grown from the wall (a crossfade over cross_s). One video decoder at a time. Unity: VideoPlayer -> RenderTexture -> a stacked-alpha
     Shader Graph on the region's mesh (the grout and the palette LUT one sub-graph), VP8 WebM with Keep Alpha the fallback.
   - The flow looks (part "flow", H1): the wall's own picture displaced along a flow field (clouds drifting, water flowing), two phases
     crossfaded so it loops with no seam; the period divides 60 s, so the whole loops at 60 s exactly; the grout re-laid and the palette
     locked as the video's. The Living panel's code twin. Unity: a Shader Graph flow map on the region's mesh.
   - Depth layers (part "layers"): each layer drawn at its cm off the wall through the camera's projection (camProject, then back onto
     the wall's plane: a quad at its z, true parallax as the phone moves or turns); flat under Reduce Motion. Unity: quads at z under
     the wall root.
   - A sound on a region (part "sound"): its record looped through an HRTF PannerNode at the region (left / right and up / down from
     the screen's middle, its distance from the camera's zoom); silent when the visitor's Sounds is Off or the tour is muted (and says
     so), low at Calm, kept under Reduce Motion (a sound is not motion). Unity: AudioSource (spatialBlend 1) + Steam Audio.
   - A figure passing takes a sprite sheet (its frames at its fps along the path), its code sprite the twin.
   - A mask with its reveal map (round P9.4, H2c: the quake's cracks): the mask's colour over the wall where the reveal map's time is
     within the progress k (alpha = mask.a * clamp((k - r) / soft + 1, 0, 1)), through the stage's WebGL over the part of the wall on the
     screen. Unity: a transparent unlit Shader Graph on a quad over the wall (_Progress from the WallScene Timeline's track).
   - The visitor's label: a file that plays shows its label over its box (Animated with AI, or Reconstruction), its tap How we know.
   The Editor's review (media/make.js) plays a take that is not approved yet on its use (ui.mkReview: the ladder's preview). */

/* a use's box on the wall (wall units): its placement's own box, its place's named part, or its anchor shape's box */
function lifeBox(o){var pl=o.u.placement||{};if(pl.box)return{x0:pl.box[0],y0:pl.box[1],x1:pl.box[2],y1:pl.box[3]};
  if(pl.part&&o.p){var q=(o.p.world.parts||[]).filter(function(x){return x.key===pl.part})[0];if(q&&q.box)return q.box}
  var sh=lifeShape(o);return sh?wallBox(wallShape(sh,D.wall.plane.pxcm).pts):null}
/* a record's box (its fits.box), else the use's */
function whRecBox(rec,o){var b=rec&&rec.fits&&rec.fits.box;return b?{x0:b[0],y0:b[1],x1:b[2],y1:b[3]}:lifeBox(o)}
var WH={v:{},img:{},snd:{},gl:null,pal:null,playing:"",rung:{},labels:{},frame:0};
/* the use's record (its media), the review's take in its place while the Editor reviews it */
function whRec(o){var R=ui.mkReview;if(R&&R.use===o.u.id)return R.take?mediaRec("media:"+R.take):null;return o.u.media?mediaRec(o.u.media):null}
/* the ladder now for a use: the gate's form (Calm, Reduce Motion), the phone's tier, the file's load, the one decoder */
function whRung(s,rec){var f=s.r.fx.form,V=rec&&WH.v[rec.id],R=ui.mkReview,
    mo=motionNow(),ctx={preview:!!(R&&rec&&R.take===rec.id),tier:LAB.deviceTier,calm:!mo.reduce&&(f==="calm"||f==="still"||!!mo.calm),reduce:!!mo.reduce,failed:!!(V&&V.state==="failed"),loading:!!(rec&&rec.kind==="video"&&(!V||V.state==="loading")),
      busy:!!(rec&&rec.kind==="video"&&WH.playing&&WH.playing!==rec.id&&WH.v[WH.playing]&&WH.v[WH.playing].last>=WH.frame-1)};
  if(rec&&rec.kind==="video"&&!V&&!isSelfTest()&&mediaRung(rec,Object.assign({},ctx,{loading:false})).rung==="file")whVideoEl(rec);
  var g=mediaRung(rec,ctx);if(!rec&&s.r.o.part==="video"){var mk=mediaMakeForTemplate("video");g.twin=mk&&mk.twin?"look:"+mk.twin:"";if(!g.twin){g.rung="hidden"}}
  WH.rung[s.o.u.id]={rung:g.rung,why:g.why,rec:rec?rec.id:"",twin:g.twin};return g}

/* ----- the file loads: a video element per record (muted, inline, looped unless once), a picture per file ----- */
function whVideoEl(rec){var V=WH.v[rec.id];if(V)return V;var el=document.createElement("video");el.muted=true;el.playsInline=true;el.preload="auto";el.crossOrigin="anonymous";el.loop=(rec.format||{}).loop!=="once";
  V=WH.v[rec.id]={el:el,state:"loading",why:"",last:-1,plays:0};
  el.addEventListener("canplay",function(){if(V.state!=="ready"){V.state="ready";worldKick()}});
  el.addEventListener("error",function(){V.state="failed";V.why="the file did not load ("+mediaUrl(rec)+")";worldKick()});
  el.src=mediaUrl(rec);el.load();return V}
function whImg(src){var I=WH.img[src];if(I)return I;var im=new Image();I=WH.img[src]={im:im,ok:false,failed:false};im.onload=function(){I.ok=true;worldKick()};im.onerror=function(){I.failed=true};im.src=mediaFileUrl(src);return I}

/* ----- the wall's palette (the style guide: the colours of the wall's own art, mediaPaletteOf over its picture) ----- */
function whPalette(){if(WH.pal)return WH.pal;if(!LIFE.img||!LIFE.img.complete||!LIFE.img.naturalWidth)return null;try{var c=document.createElement("canvas");c.width=96;c.height=66;var x=c.getContext("2d");x.drawImage(LIFE.img,0,0,96,66);
  WH.pal=mediaPaletteOf(x.getImageData(0,0,96,66).data,6)}catch(e){WH.pal=null}return WH.pal}

/* ----- the WebGL pass (the stage's one renderer): a quad over the box, a shader per host, drawn into a canvas the box's size on the
   phone, then onto the wall canvas at the box (wall units). The wall's picture and the grid are uniforms; the box's wall point of a
   fragment is box.xy + uv * box.size (uv.y up) ----- */
var WH_VS="varying vec2 vUv;void main(){vUv=uv;gl_Position=projectionMatrix*modelViewMatrix*vec4(position,1.0);}";
var WH_FS_COMMON="uniform sampler2D uWall;uniform vec4 uBox;uniform vec2 uPl;uniform vec3 uGrid;uniform float uGrout;uniform float uPalK;uniform vec3 uPal[6];uniform float uFeather;uniform float uMix;varying vec2 vUv;"+
  "vec2 wpt(){return vec2(uBox.x+vUv.x*(uBox.z-uBox.x),uBox.y+(1.0-vUv.y)*(uBox.w-uBox.y));}"+
  "vec3 wall(vec2 p){return texture2D(uWall,vec2(p.x/uPl.x,1.0-p.y/uPl.y)).rgb;}"+
  "vec3 palLock(vec3 c){float best=1e9;vec3 n=c;for(int i=0;i<6;i++){vec3 d=c-uPal[i];float e=dot(d,d);if(e<best){best=e;n=uPal[i];}}return mix(c,n,uPalK);}"+
  // the grout: within a joint's half width of the tile grid the wall's own pixel shows (alpha 0 there)
  "float grout(vec2 p){vec2 g=abs(fract((p-uGrid.yz)/uGrid.x+0.5)-0.5)*uGrid.x;return 1.0-smoothstep(0.45,1.25,min(g.x,g.y));}"+
  "float feather(vec2 p){float d=min(min(p.x-uBox.x,uBox.z-p.x),min(p.y-uBox.y,uBox.w-p.y));return uFeather>0.0?smoothstep(0.0,uFeather,d):1.0;}";
var WH_FS_VIDEO=WH_FS_COMMON+"uniform sampler2D uMap;void main(){vec2 p=wpt();vec3 c=texture2D(uMap,vec2(vUv.x,0.5+0.5*vUv.y)).rgb;float a=texture2D(uMap,vec2(vUv.x,0.5*vUv.y)).r;"+
  "c=palLock(c);a*=feather(p)*uMix*(1.0-uGrout*grout(p));c=linearToOutputTexel(vec4(c,1.0)).rgb;gl_FragColor=vec4(c*a,a);}";
/* the mask's hairlines kept at least about a pixel on the screen (round P9.4: at the wall's framing a crack is under a mask pixel): the
   most opaque of five taps over the output pixel's footprint (uFoot, in the texture's uv), the mask sampled without mipmaps */
var WH_FS_MASK=WH_FS_COMMON+"uniform sampler2D uMap;uniform sampler2D uRev;uniform float uK;uniform float uSoft;uniform vec2 uFoot;"+
  "vec4 tapMax(vec2 q){vec4 c=texture2D(uMap,q);vec2 d=uFoot*0.35;vec4 t;t=texture2D(uMap,q+vec2(d.x,0.0));if(t.a>c.a)c=t;t=texture2D(uMap,q-vec2(d.x,0.0));if(t.a>c.a)c=t;t=texture2D(uMap,q+vec2(0.0,d.y));if(t.a>c.a)c=t;t=texture2D(uMap,q-vec2(0.0,d.y));if(t.a>c.a)c=t;return c;}"+
  "void main(){vec2 p=wpt();vec2 q=vec2(p.x/uPl.x,1.0-p.y/uPl.y);vec4 c=tapMax(q);float r=texture2D(uRev,q).r;"+
  "float a=c.a*clamp((uK-r)/uSoft+1.0,0.0,1.0)*uMix;vec3 o=linearToOutputTexel(vec4(c.rgb,1.0)).rgb;gl_FragColor=vec4(o*a,a);}";
var WH_FS_FLOW=WH_FS_COMMON+"uniform float uT;uniform float uP;uniform float uAmp;uniform float uField;"+
  "float h(vec2 q){return fract(sin(dot(q,vec2(127.1,311.7)))*43758.5453);}float nz(vec2 q){vec2 i=floor(q),f=fract(q);f=f*f*(3.0-2.0*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+vec2(1,1)),f.x),f.y);}"+
  "vec2 flowAt(vec2 p){float a=nz(p*(uField>0.5?0.06:0.025))*6.2832;return uField>0.5?normalize(vec2(1.0,0.0)+vec2(0.45*cos(a),0.18*sin(a))):normalize(vec2(1.0,0.0)+vec2(0.3*cos(a),0.3*sin(a)));}"+
  "void main(){vec2 p=wpt();vec2 F=flowAt(p);float o=nz(p*0.09);float p0=fract(uT/uP+o),p1=fract(uT/uP+o+0.5);float w=abs(1.0-2.0*p0);"+
  "vec3 c=mix(wall(p-F*(p0-0.5)*uAmp),wall(p-F*(p1-0.5)*uAmp),w);c=palLock(c);float a=feather(p)*uMix*(1.0-uGrout*grout(p));c=linearToOutputTexel(vec4(c,1.0)).rgb;gl_FragColor=vec4(c*a,a);}";
function whGL(){if(WH.gl)return WH.gl;var T=STAGE.T,cam=new T.OrthographicCamera(0,1,1,0,-1,1),geo=new T.PlaneGeometry(1,1);geo.translate(0.5,0.5,0);
  var uni=function(){return{uWall:{value:null},uBox:{value:new T.Vector4()},uPl:{value:new T.Vector2()},uGrid:{value:new T.Vector3()},uGrout:{value:1},uPalK:{value:0.5},uPal:{value:[0,1,2,3,4,5].map(function(){return new T.Vector3()})},uFeather:{value:0},uMix:{value:1}}};
  var mk=function(fs,extra){return new T.ShaderMaterial({uniforms:Object.assign(uni(),extra),vertexShader:WH_VS,fragmentShader:fs,transparent:true,premultipliedAlpha:true,depthTest:false})};
  var mask=mk(WH_FS_MASK,{uMap:{value:null},uRev:{value:null},uK:{value:0},uSoft:{value:0.015},uFoot:{value:new T.Vector2()}}),vid=mk(WH_FS_VIDEO,{uMap:{value:null}}),flow=mk(WH_FS_FLOW,{uT:{value:0},uP:{value:6},uAmp:{value:2},uField:{value:0}}),sc=new T.Scene(),mesh=new T.Mesh(geo,vid);sc.add(mesh);
  WH.gl={T:T,cam:cam,sc:sc,mesh:mesh,vid:vid,flow:flow,mask:mask,cv:{},wall:null,tex:{},files:{}};stageTexture(WALLS.lisbon.img()).then(function(t){WH.gl.wall=t;worldKick()})
    // opened from disk (file://) the wall's picture cannot be read into WebGL (the browser's CORS rule for file://): the hosts stay with
    // their code twins (whGLReady false), as the rest of the page does from disk; never an unhandled rejection (test10c, core P10.0)
    .catch(function(){WH.gl.wallFailed=true});return WH.gl}
/* the GL pass can run: three.js loaded (asked once), the wall's picture a texture; the self-test never loads it */
function whGLReady(){if(isSelfTest())return false;if(!STAGE.T){stageLib().then(worldKick).catch(function(){});return false}var g=whGL();return!!g.wall}
/* the shared uniforms: the box, the plane, the grid, the grout, the palette and its lock, the feather, the crossfade */
function whUniforms(m,b,o){var u=m.uniforms,pl=D.wall.plane,t=D.wall.tiles||{cm:14,ox:0,oy:0},pal=whPalette()||[[200,210,230],[40,70,150]];
  u.uWall.value=WH.gl.wall;u.uBox.value.set(b.x0,b.y0,b.x1,b.y1);u.uPl.value.set(pl.w,pl.h);u.uGrid.value.set(t.cm*pl.pxcm,+t.ox||0,+t.oy||0);
  u.uGrout.value=o.grout?1:0;u.uPalK.value=o.palk||0;u.uFeather.value=(o.feather_cm||0)*pl.pxcm;u.uMix.value=o.mix==null?1:o.mix;
  /* the palette in the shader's linear light (the textures are decoded from sRGB; the result encoded back) */
  for(var i=0;i<6;i++){var c=pal[Math.min(i,pal.length-1)],k=new STAGE.T.Color().setRGB(c[0]/255,c[1]/255,c[2]/255,STAGE.T.SRGBColorSpace);u.uPal.value[i].set(k.r,k.g,k.b)}}
/* draw the material over box b on the wall canvas (its pixels: the box on the phone, at most 768 a side) */
function whPaint(e,key,m,b,alpha){var g=WH.gl,cv=g.cv[key]||(g.cv[key]=document.createElement("canvas")),k=e.sc*e.dpr,w=Math.max(2,Math.min(768,Math.round((b.x1-b.x0)*k))),h=Math.max(2,Math.min(768,Math.round((b.y1-b.y0)*k)));
  if(cv.width!==w||cv.height!==h){cv.width=w;cv.height=h}g.mesh.material=m;stageDraw(cv,g.sc,g.cam);var c=e.ctx;c.save();c.globalAlpha=alpha==null?1:alpha;c.drawImage(cv,b.x0,b.y0,b.x1-b.x0,b.y1-b.y0);c.restore();return cv}

/* ----- the Living panel: the file (its box), else its code twin (a flow look on the use's box), else its still ----- */
function lifeVideo(e,s,now){var R=ui.mkReview;if(R&&R.side&&R.job&&R.use===s.o.u.id)return whSideBySide(e,s,now,R);var rec=whRec(s.o),g=whRung(s,rec),ub=lifeBox(s.o);s.host=g.rung;
  if(g.rung==="file")return whVideoDraw(e,s,rec,whRecBox(rec,s.o),now);
  if(g.rung==="twin")return whTwinDraw(e,s,g.twin,ub,now);
  if(g.rung==="still"&&mediaRec(g.still)&&mediaRec(g.still).kind==="picture"){var I=whImg(mediaRec(g.still).file),b=whRecBox(rec,s.o);if(I.ok&&b)e.ctx.drawImage(I.im,b.x0,b.y0,b.x1-b.x0,b.y1-b.y0)}}
function whVideoDraw(e,s,rec,b,now,o){if(!b)return;var V=whVideoEl(rec);V.last=WH.frame;if(V.state!=="ready"||!whGLReady()){WORLD.busy=true;return}
  if(!(o&&o.side)){if(WH.playing&&WH.playing!==rec.id&&WH.v[WH.playing])WH.v[WH.playing].el.pause();WH.playing=rec.id}
  // a clip timed by its caller (the scene's fall: from the part's start), sought when it drifts
  if(o&&o.at!=null){var at=Math.max(0,Math.min((V.el.duration||0)-0.05,o.at));if(Math.abs(V.el.currentTime-at)>0.3)V.el.currentTime=at}
  if(V.el.paused){var pr=V.el.play();if(pr&&pr.catch)pr.catch(function(){});V.plays++;if(!V.t0)V.t0=now}
  var T=STAGE.T,G=WH.gl,tex=G.tex[rec.id]||(G.tex[rec.id]=new T.VideoTexture(V.el));tex.colorSpace=T.SRGBColorSpace;tex.needsUpdate=true;var v=s?s.r.o:{},f=rec.fits||{},cross=+((o&&o.cross_s)!=null?o.cross_s:v.cross_s)||0;
  G.vid.uniforms.uMap.value=tex;whUniforms(G.vid,b,{grout:f.grout&&v.grout!==false,palk:f.palette?(v.palette_lock!=null?v.palette_lock:0.6):0,feather_cm:f.feather_cm!=null?f.feather_cm:v.feather_cm,mix:cross>0?Math.min(1,(now-V.t0)/cross):1});
  whPaint(e,"v:"+rec.id,G.vid,b,o&&o.alpha);V.drawn=(V.drawn||0)+1;V.t=Math.round(V.el.currentTime*100)/100;WORLD.busy=true;
  if(s&&mediaLabel(rec)!=="none")WH.labels[s.o.u.id]={rec:rec.id,box:b}}
/* the review's side by side (the Editor's Make media, Lab only): every take of the job in a row of copies across the region, each over
   its own frame 0 (the wall's crop), the code twin last; the decoders all play (a review, never a visitor) */
function whSideBySide(e,s,now,R){var ts=mkTakes(R.job),b0=ts[0]?whRecBox(ts[0],s.o):lifeBox(s.o);if(!b0)return;var pl=D.wall.plane,n=ts.length+1,gap=1.5*pl.pxcm,W0=b0.x1-b0.x0,H0=b0.y1-b0.y0,
    k=Math.min(1,(pl.w*0.96-(n-1)*gap)/(n*W0)),w=W0*k,h=H0*k,cy=(b0.y0+b0.y1)/2,x0=Math.max(pl.w*0.02,Math.min(pl.w*0.98-(n*w+(n-1)*gap),(b0.x0+b0.x1)/2-(n*w+(n-1)*gap)/2)),c=e.ctx,out=[];
  // each copy the region's size (smaller when the row would pass the wall's width), centred on the region's line
  var cell=function(i){return{x0:x0+i*(w+gap),y0:cy-h/2,x1:x0+i*(w+gap)+w,y1:cy+h/2}},frame0=function(b){if(!LIFE.img||!LIFE.img.complete)return;var q=LIFE.img.naturalWidth/pl.w;c.drawImage(LIFE.img,b0.x0*q,b0.y0*q,W0*q,H0*q,b.x0,b.y0,w,h);c.strokeStyle=c32(WALL_ART.white,0.9);c.lineWidth=0.4*pl.pxcm;c.strokeRect(b.x0,b.y0,w,h)};
  ts.forEach(function(r,i){var b=cell(i);frame0(b);whVideoDraw(e,null,r,b,now,{side:true});out.push(r.id)});
  var tb=cell(ts.length),mk=mediaMakeForTemplate("video");frame0(tb);whTwinDraw(e,s,ts[0]&&ts[0].fallback||"look:"+mk.twin,tb,now);out.push("code twin");
  s.host="side";WH.side={use:s.o.u.id,order:out,w:Math.round(w*10)/10,scale:Math.round(k*100)/100};WORLD.busy=true}
/* a code twin by its "look:<id>": a flow look drawn on the box (the twin's own Calm form: its resolve) */
function whTwinDraw(e,s,twin,b,now){var id=/^look:(.+)$/.exec(twin||"");if(!id||!b)return;var r=effectResolve({look:id[1],intensity:s.o.u.intensity});if(!r)return;
  if(r.o.part==="flow")whFlowDraw(e,r,b,now)}
/* ----- a mask with its reveal map (H2c): its two pictures as textures (the reveal one linear data), drawn at progress k over box b (the
   wall's part to draw, wall units); returns its state {state, k, drawn} (WH.mask[rec.id]) ----- */
function whFileTex(f,linear){var G=WH.gl,K=f+(linear?"|lin":"");if(G.files[K])return G.files[K];var E=G.files[K]={tex:null,failed:false};
  stageTexture(mediaFileUrl(f)).then(function(t){var T=STAGE.T;if(linear)t.colorSpace=T.NoColorSpace;else{t.minFilter=T.LinearFilter;t.generateMipmaps=false}t.needsUpdate=true;E.tex=t;worldKick()}).catch(function(){E.failed=true});return E}
function whMaskDraw(e,rec,k,b,alpha){WH.mask=WH.mask||{};var M=WH.mask[rec.id]||(WH.mask[rec.id]={state:"loading",k:0,drawn:0});if(!b||b.x1<=b.x0||b.y1<=b.y0)return M;if(!whGLReady()){WORLD.busy=true;return M}
  var F=rec.files||{},A=whFileTex(F.lab||rec.file,false),R=whFileTex(F.reveal,true);if(A.failed||R.failed){M.state="failed";return M}if(!A.tex||!R.tex){WORLD.busy=true;return M}
  var G=WH.gl,m=G.mask;m.uniforms.uMap.value=A.tex;m.uniforms.uRev.value=R.tex;m.uniforms.uK.value=k;m.uniforms.uSoft.value=+(rec.format||{}).soft||0.015;whUniforms(m,b,{grout:false,palk:0,feather_cm:0,mix:1});
  var pl=D.wall.plane,kk=e.sc*e.dpr,cw=Math.max(2,Math.min(768,Math.round((b.x1-b.x0)*kk))),ch=Math.max(2,Math.min(768,Math.round((b.y1-b.y0)*kk)));m.uniforms.uFoot.value.set((b.x1-b.x0)/pl.w/cw,(b.y1-b.y0)/pl.h/ch);
  whPaint(e,"m:"+rec.id,m,b,alpha);M.state="ready";M.k=Math.round(k*1000)/1000;M.drawn++;WORLD.busy=true;return M}
/* the part of the wall the world canvas shows (its margins in), within box B: what a whole-wall host draws */
function whOnScreen(e,B){var k=e.sc,x0=-(e.g.ox+e.m.x)/k,y0=-(e.g.oy+e.m.y)/k,x1=(e.W+e.m.x-e.g.ox)/k,y1=(e.H+e.m.y-e.g.oy)/k;return{x0:Math.max(B.x0,x0),y0:Math.max(B.y0,y0),x1:Math.min(B.x1,x1),y1:Math.min(B.y1,y1)}}
/* ----- H1: the flow look (its seconds within 60, so the loop has no seam) ----- */
function lifeFlow(e,s,now){var b=lifeBox(s.o);s.host="code";if(b)whFlowDraw(e,s.r,b,now)}
function whFlowDraw(e,r,b,now){if(r.fx&&r.fx.form==="still")return;if(!whGLReady()){WORLD.busy=true;return}var G=WH.gl,v=r.o,u=G.flow.uniforms,pl=D.wall.plane;
  u.uT.value=whFlowClock(now);u.uP.value=whFlowPeriod(v.period_s);u.uAmp.value=(+v.flow_cm||0)*pl.pxcm;u.uField.value=v.field==="water"?1:0;
  whUniforms(G.flow,b,{grout:v.grout!==false,palk:v.palette_lock||0,feather_cm:v.feather_cm,mix:1});whPaint(e,"f:"+r.id+":"+b.x0+","+b.y0,G.flow,b);WORLD.busy=true;WH.flowT=u.uT.value}
/* the flow's clock: seconds within the 60 s loop (the Lab's tests may hold it: WH.flowAt) */
function whFlowClock(now){return WH.flowAt!=null?WH.flowAt:now%60}
/* a period that divides 60 s (6 s: ten cycles a minute), so the whole flow loops at 60 s with no seam */
function whFlowPeriod(p){p=Math.max(1,+p||6);var n=Math.max(1,Math.round(60/p));return 60/n}

/* ----- depth layers: each at its cm off the wall through the camera (a quad at its z), flat under Reduce Motion ----- */
function lifeLayers(e,s){var rec=whRec(s.o),g=whRung(s,rec);s.host=g.rung;if(g.rung!=="file"||!rec)return;var b=whRecBox(rec,s.o),L=(rec.files&&Array.isArray(rec.files.lab)?rec.files.lab:[{file:rec.file,cm:0}]),gr=rec.files&&rec.files.grout,
    flat=s.r.fx.form!=="full"&&s.r.fx.form!=="calm"||motionNow().reduce,o=worldOff("layers:"+s.o.u.id,e),x=o.getContext("2d"),pl=D.wall.plane,drawn=[],all=true;
  x.setTransform.apply(x,e.base);
  // back to front, each layer on its own box at its cm (true parallax as the phone turns), flat under Reduce Motion
  L.forEach(function(l){var I=whImg(l.file);if(!I.ok){all=false;return}var lb=l.box?{x0:l.box[0],y0:l.box[1],x1:l.box[2],y1:l.box[3]}:b,cm=flat?0:+l.cm||0,q=whLift(lb,cm);
    x.save();x.transform(q.a,q.b,q.c,q.d,q.e,q.f);x.drawImage(I.im,0,0,1,1);x.restore();drawn.push({cm:cm,x:Math.round(q.e*100)/100,y:Math.round(q.f*100)/100,w:Math.round(q.a*100)/100})});
  // the grout overlay last, never offset: the tile grid stays on the wall while the painting moves behind the glaze
  if(gr){var GI=whImg(gr.file);if(GI.ok)x.drawImage(GI.im,gr.box[0],gr.box[1],gr.box[2]-gr.box[0],gr.box[3]-gr.box[1]);else all=false}
  if(!all||!drawn.length){WORLD.busy=true;return}
  // the crop's left and right edges feathered (where a shifted layer ends)
  var fe=((rec.fits||{}).feather_cm||0)*pl.pxcm;if(fe>0){var gx=x.createLinearGradient(b.x0,0,b.x1,0),f=Math.min(0.45,fe/(b.x1-b.x0));gx.addColorStop(0,c32(WALL_ART.black,0));gx.addColorStop(f,c32(WALL_ART.black,1));gx.addColorStop(1-f,c32(WALL_ART.black,1));gx.addColorStop(1,c32(WALL_ART.black,0));
    x.globalCompositeOperation="destination-in";x.fillStyle=gx;x.fillRect(b.x0-pl.w,b.y0-pl.h,b.x1-b.x0+2*pl.w,b.y1-b.y0+2*pl.h);x.globalCompositeOperation="source-over"}
  var c=e.ctx;c.save();c.setTransform(1,0,0,1,0,0);c.drawImage(o,0,0);c.restore();
  WH.layers=WH.layers||{};WH.layers[s.o.u.id]={flat:flat,drawn:drawn,grout:!!gr};if(mediaLabel(rec)!=="none")WH.labels[s.o.u.id]={rec:rec.id,box:b}}
/* the box of a quad cm off the wall, as the camera sees it, back on the wall's plane (wall units): its three corners lifted at their z
   (camLift: the parallax of a part off the wall, zero from the front, so the layers sit registered on the wall seen straight on and part
   only as the phone moves or turns) and unprojected (an affine: a 2D canvas draws no perspective; the layers are small and near the wall) */
function whLift(b,cm){var g=camGeom(),pl=D.wall.plane,z=cm*pl.pxcm*g.dw/pl.w,P=function(x,y){var fx=g.ox+x/pl.w*g.dw,fy=g.oy+y/pl.h*g.dh,L=camLift(fx,fy,z),f=camUnproject(L.wall.x+L.x,L.wall.y+L.y);return{x:(f.x-g.ox)/g.dw*pl.w,y:(f.y-g.oy)/g.dh*pl.h}};
  var p0=P(b.x0,b.y0),p1=P(b.x1,b.y0),p2=P(b.x0,b.y1);return{a:p1.x-p0.x,b:p1.y-p0.y,c:p2.x-p0.x,d:p2.y-p0.y,e:p0.x,f:p0.y}}

/* ----- a sound on a region: an HRTF panner at the region ----- */
function lifeSound(e,s){var rec=whRec(s.o),b=lifeBox(s.o),id=s.o.u.id,SN=WH.snd[id],why=wsSndSilent(),g=whRung(s,rec);s.host=g.rung;
  if(!rec||rec.kind!=="sound"){if(SN)whSoundStop(id);return}
  var P=b?worldToScreen((b.x0+b.x1)/2,(b.y0+b.y1)/2):{x:ph.offsetWidth/2,y:ph.offsetHeight/2},W=ph.offsetWidth,H=ph.offsetHeight,pos={x:(P.x-W/2)/(W/2)*2,y:-(P.y-H/2)/(H/2)*1.5,z:-1.6/Math.max(0.5,ui.camZoom||1)},
    vol=Math.max(0,Math.min(100,+s.r.o.vol||0))/100*(motionNow().calm?SCENE_CALM_SOUND:1);
  var rec2={id:id,clip:"media:"+rec.id,pos:{x:Math.round(pos.x*100)/100,y:Math.round(pos.y*100)/100,z:Math.round(pos.z*100)/100},vol:Math.round(vol*100)/100,why:why,playing:false,model:""};
  if(why||g.rung!=="file"){if(SN)whSoundStop(id);if(!why)rec2.why=g.why;WH.sndNow=WH.sndNow||{};WH.sndNow[id]=rec2;return}
  if(!SN){var buf=wsSndLoad("media:"+rec.id);if(!buf){rec2.why=buf===false?"its file did not load":"its file is still loading";WH.sndNow=WH.sndNow||{};WH.sndNow[id]=rec2;WORLD.busy=true;return}
    try{if(actx.state==="suspended")actx.resume();var src=actx.createBufferSource(),pn=actx.createPanner(),gn=actx.createGain();pn.panningModel="HRTF";pn.distanceModel="inverse";pn.refDistance=1;
      src.buffer=buf;src.loop=true;src.connect(pn);pn.connect(gn);gn.connect(actx.destination);src.start();SN=WH.snd[id]={src:src,pn:pn,gn:gn}}catch(x){rec2.why="Web Audio: "+x.message;WH.sndNow=WH.sndNow||{};WH.sndNow[id]=rec2;return}}
  try{var t=actx.currentTime;SN.pn.positionX.setTargetAtTime(pos.x,t,0.05);SN.pn.positionY.setTargetAtTime(pos.y,t,0.05);SN.pn.positionZ.setTargetAtTime(pos.z,t,0.05);SN.gn.gain.setTargetAtTime(vol,t,0.1)}catch(x){}
  rec2.playing=true;rec2.model=SN.pn.panningModel;WH.sndNow=WH.sndNow||{};WH.sndNow[id]=rec2;SN.last=WH.frame}
function whSoundStop(id){var SN=WH.snd[id];if(!SN)return;try{SN.gn.gain.setTargetAtTime(0,actx.currentTime,0.08);SN.src.stop(actx.currentTime+0.4)}catch(x){}delete WH.snd[id]}

/* ----- a figure passing with a sprite sheet: the frame of its fps at time t, the sheet's height the figure's size (its twin the code
   sprite: lifeAgent draws it when this answers false) ----- */
function whSheetAgent(c,s,sz,still){var rec=whRec(s.o);if(!rec||rec.kind!=="sprite")return false;var g=whRung(s,rec);s.host=g.rung;if(g.rung!=="file")return false;var I=whImg(rec.file);if(!I.ok)return false;
  var f=rec.format||{},n=Math.max(1,+f.frames||1),fw=I.im.naturalWidth/n,fh=I.im.naturalHeight,k=still?0:Math.floor(s.t*(+f.fps||6))%n,bx=rec.fits&&rec.fits.box,h=bx?bx[3]-bx[1]:sz*1.2,w=h*fw/fh;
  // a sheet drawn facing left turns with the path the other way (the template flips for the direction it moves)
  if(f.facing==="left")c.scale(-1,1);c.shadowBlur=0;c.drawImage(I.im,k*fw,0,fw,fh,-w/2,-h,w,h);WH.sheet=WH.sheet||{};WH.sheet[s.o.u.id]={frame:k,frames:n};if(mediaLabel(rec)!=="none")WH.labels[s.o.u.id]={rec:rec.id,box:null};return true}

/* the sheet's cover patch (its place on the wall with the figure taken out) under the moving figure, at its alpha: the figure is never
   seen twice, and at the run's ends the painted one crossfades back */
function whSheetCover(e,s,a){var rec=whRec(s.o),cv=rec&&rec.kind==="sprite"&&rec.fits&&rec.fits.cover;if(!cv||!cv.file||(WH.rung[s.o.u.id]||{}).rung!=="file")return;var I=whImg(cv.file);if(!I.ok)return;var b=cv.box,c=e.ctx;
  c.save();c.globalAlpha=a;c.drawImage(I.im,b[0],b[1],b[2]-b[0],b[3]-b[1]);c.restore();WH.cover=WH.cover||{};WH.cover[s.o.u.id]={rec:rec.id,a:Math.round(a*100)/100,frame:WH.frame}}
/* ----- each frame: the rung of each host, the videos and sounds not drawn this frame paused / stopped, the labels placed ----- */
function lifeHostsFrame(e,layer){if(layer==="under"){WH.frame++;WH.labels={};return}
  Object.keys(WH.v).forEach(function(k){var V=WH.v[k];if(V.last<WH.frame&&!V.el.paused){V.el.pause();if(WH.playing===k)WH.playing=""}});
  Object.keys(WH.snd).forEach(function(k){if(WH.snd[k].last<WH.frame)whSoundStop(k)});whLabelsPlace()}
/* the visitor's label over a playing file's box (Animated with AI, Reconstruction): a component in the wall's layer, its tap How we know */
function whLabelsPlace(){var keep={};Object.keys(WH.labels).forEach(function(id){var L=WH.labels[id],rec=mediaRec("media:"+L.rec);if(!rec||!L.box)return;keep[id]=1;var el=ph.querySelector('[data-whlabel="'+id+'"]'),lab=mediaLabel(rec);
    if(!el||el.dataset.rec!==rec.id){if(el)el.remove();scr.insertAdjacentHTML("beforebegin",'<div class="wh-label" data-whlabel="'+id+'" data-rec="'+esc(rec.id)+'">'+compHtml("recon",{id:rec.id,ai:lab==="reconstruction-ai",anim:lab==="animated-ai"||lab==="ai",compact:false})+'</div>');el=ph.querySelector('[data-whlabel="'+id+'"]')}
    whLabelSpot(id,el,L.box)});
  ph.querySelectorAll("[data-whlabel]").forEach(function(el){if(!keep[el.dataset.whlabel]||!worldOn())el.remove()})}
/* the label's spot (round P9.4: while a take was reviewed, "Animated with AI" sat over the place's name): round the file's box, the first
   of above its left corner, above its right, inside its top left, inside its top right, below its left, below its right, that covers no
   place's name nor marker (worldPlacesUnder, the ✦'s rule), kept on the screen; none clear, the one that covers fewest. WH.labelAt says
   which and what it covers. Unity: the label's anchor rule over the markers' screen rects */
function whLabelSpot(id,el,box){var P=worldToScreen(box.x0,box.y0),Q=worldToScreen(box.x1,box.y1),mg=parseFloat(themeVar("--ts-space-2"))||8,w=el.offsetWidth||120,h=el.offsetHeight||28,W=ph.offsetWidth,H=ph.offsetHeight,g=mg/2,
    C=[["above-left",P.x,P.y-h-g],["above-right",Q.x-w,P.y-h-g],["inside-top-left",P.x+g,P.y+g],["inside-top-right",Q.x-w-g,P.y+g],["below-left",P.x,Q.y+g],["below-right",Q.x-w,Q.y+g]],best=null;
  // an open control outweighs any place: the spot clear of the controls first, then the one covering fewest names; pushed off its spots
  // by an open control onto a place's marker, it waits hidden instead (the control closes, it comes back)
  var pushed=false;C.forEach(function(c){if(best&&!best.hits.length&&!best.under.length)return;var x=Math.max(mg,Math.min(W-w-mg,c[1])),y=Math.max(mg,Math.min(H-h-mg,c[2])),R={l:x,t:y,w:w,h:h},hits=worldPlacesUnder(R,2),under=whControlsUnder(R);if(under.length)pushed=true;
    if(!best||under.length<best.under.length||under.length===best.under.length&&hits.length<best.hits.length)best={at:c[0],x:x,y:y,hits:hits,under:under}});
  var wait=best.under.length?best.under:pushed&&best.hits.length?["pushed"]:[];
  el.style.left=best.x.toFixed(0)+"px";el.style.top=best.y.toFixed(0)+"px";el.style.visibility=wait.length?"hidden":"";WH.labelAt=WH.labelAt||{};WH.labelAt[id]={at:best.at,hits:best.hits,under:wait}}
/* a wall label never sits over an open control (80 → 100 % · Time, part 2, the review's note: the model's "Reconstruction" chip read
   through the time panel's glass at the ruler's left end): the time control (the day's dial inside it), the city bar, the loupe. The
   controls' boxes on the phone that a label's box {l, t, w, h} meets; a label with no spot clear of them waits hidden until the control
   closes (the control is the focal point while it is open). Unity: the label's anchor rule over the open panels' rects */
var WH_CONTROLS=[[".tc","time"],[".ml-bar","city"],[".tlp","loupe"]];
function whControlsUnder(a){var out=[];WH_CONTROLS.forEach(function(c){var e=ph.querySelector(c[0]);if(!e||!e.offsetWidth)return;var l=e.offsetLeft,t=e.offsetTop;
  if(l<a.l+a.w&&l+e.offsetWidth>a.l&&t<a.t+a.h&&t+e.offsetHeight>a.t)out.push(c[1])});return out}
/* what each host plays now and why (the Editor's lines, the tests, the console) */
function lifeHostNow(){return{rung:WH.rung,video:Object.keys(WH.v).map(function(k){var V=WH.v[k];return{id:k,state:V.state,why:V.why,drawn:V.drawn||0,t:V.t||0,paused:V.el.paused,plays:V.plays}}),playing:WH.playing,
  layers:WH.layers||{},sound:WH.sndNow||{},sheet:WH.sheet||{},cover:WH.cover||{},flowT:WH.flowT,labels:Object.keys(WH.labels),labelAt:WH.labelAt||{},palette:WH.pal,side:WH.side||null}}
