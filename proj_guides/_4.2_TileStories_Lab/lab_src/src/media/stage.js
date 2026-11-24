/* The stage (merge P5.1, MEDIA_MAP §2.0; Unity: CardPreviewStage + ICardPreview, a RenderTexture per slot): the one place three.js is
   loaded (pinned at 0.160.0, from jsdelivr, once, on the first request: the 3D mascot asks it too) and the one WebGLRenderer every 3D
   and 360 host draws with. A host is a 2D canvas: the renderer draws the scene at the host's size, then drawImage copies the frame onto
   it (one WebGL context for the page, whatever the hosts; a browser caps them at about 16). Drawn on demand: after a gesture, a spin
   tick or a clip frame, never per frame when still. The self-test never loads it (every host shows its fallback picture there).
   A model's bytes come as the mascot's do (mascot/azu3d.js az3dBytes: its <id>.glb.js script, build.py), parsed once and cached. */
var THREE_URL="https://cdn.jsdelivr.net/npm/three@0.160.0/+esm",THREE_GLTF="https://cdn.jsdelivr.net/npm/three@0.160.0/examples/jsm/loaders/GLTFLoader.js/+esm";
var STAGE={T:null,GLTF:null,lib:null,R:null,models:{},parses:0,renders:0,textures:{},err:""};
/* ----- the full-screen frame every medium shares (Compare, 3D, 360): always dark (the viewer's rule), its line and the place's name
   at the top over a shade, the close; the medium fills the rest. A close goes back to where it was opened (the card, or the wall) ----- */
function mediaViewHtml(line,name,body){return'<div class="ts-media-view"><div class="ts-media-view__top"><span class="ts-media-view__words"><small class="'+compCls("type",["eyebrow"])+'">'+esc(line)+'</small><b>'+esc(name)+'</b></span>'+
  compHtml("iconButton",{icon:"close",kind:"glass",aria:TXT("close"),attrs:' data-mvclose="1"'})+'</div>'+body+'</div>'}
/* the name over a full-screen medium: the wall's place it was opened from, else the point's */
function mediaViewName(m,pt){var pl=m&&m.place&&D.wall.pois.filter(function(q){return q.id===m.place})[0];return pl?L(pl.name):(POINTS[pt]||{}).label||""}
var MEDIA_VIEWS={compare:"compare",model:"model",pano:"pano"};
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest("[data-mvclose]")||!MEDIA_VIEWS[ui.view])return;e.stopPropagation();e.preventDefault();ui[MEDIA_VIEWS[ui.view]]=null;back()},true);
/* three.js and its glTF loader, once (a promise every caller shares) */
function stageLib(){if(!STAGE.lib)STAGE.lib=Promise.all([import(THREE_URL),import(THREE_GLTF)]).then(function(m){STAGE.T=m[0];STAGE.GLTF=m[1].GLTFLoader;return STAGE})
  .catch(function(e){STAGE.err=String(e&&e.message||e);STAGE.lib=null;throw e});return STAGE.lib}
/* the one renderer, on its own canvas (never in the page) */
function stageRenderer(){var T=STAGE.T;if(!STAGE.R){STAGE.R=new T.WebGLRenderer({alpha:true,antialias:true,preserveDrawingBuffer:true});STAGE.R.setPixelRatio(1);STAGE.R.outputColorSpace=T.SRGBColorSpace;STAGE.R.localClippingEnabled=true}return STAGE.R}
/* a model by its entry {id, glb}: decoded and parsed once (STAGE.parses counts the parses: one per model whatever its hosts) */
function stageModel(m){if(STAGE.models[m.id])return STAGE.models[m.id];
  STAGE.models[m.id]=stageLib().then(function(){return az3dBytes(m)}).then(function(buf){STAGE.parses++;return new Promise(function(res,rej){new STAGE.GLTF().parse(buf,"",res,rej)})})
    .catch(function(e){delete STAGE.models[m.id];throw e});return STAGE.models[m.id]}
/* a picture as a texture, loaded once (the panorama's) */
function stageTexture(src){if(STAGE.textures[src])return STAGE.textures[src];
  STAGE.textures[src]=stageLib().then(function(){return new Promise(function(res,rej){new STAGE.T.TextureLoader().load(src,function(t){t.colorSpace=STAGE.T.SRGBColorSpace;res(t)},null,rej)})})
    .catch(function(e){delete STAGE.textures[src];throw e});return STAGE.textures[src]}
/* draw a scene through a camera into a host canvas (its own pixel size, at most 1024 px a side). The renderer's buffer only grows (to
   the largest host drawn so far) and each draw uses its bottom-left w x h corner (the viewport and the scissor): a resize reallocates
   the drawing buffer, its multisampling and its framebuffer, which cost about a second a draw on a software GPU (merge P6.8, the slow
   frames: a draw each spin or sweep tick, a host of another size each time). Unity: the RenderTexture per slot is made once */
function stageDraw(cv,scene,cam){var R=stageRenderer(),w=Math.max(1,Math.min(1024,cv.width)),h=Math.max(1,Math.min(1024,cv.height)),c=R.domElement;
  if(c.width<w||c.height<h)R.setSize(Math.max(c.width,w),Math.max(c.height,h),false);
  R.setViewport(0,0,w,h);R.setScissor(0,0,w,h);R.setScissorTest(true);R.render(scene,cam);
  var x=cv.getContext("2d");x.clearRect(0,0,cv.width,cv.height);x.drawImage(c,0,c.height-h,w,h,0,0,cv.width,cv.height);STAGE.renders++}
/* a host near the view: on the phone and within a screen of the card's scroll (MEDIA_MAP §3 "lazy": a host drawn only as it nears the
   view, so a card with a 3D and a 360 costs nothing until the visitor scrolls to them) */
function stageNear(host){if(!scr.contains(host))return true;var r=host.getBoundingClientRect(),b=scr.getBoundingClientRect(),h=b.height||1;return r.bottom>b.top-h&&r.top<b.bottom+h}
/* the card's scroll brings hosts near: each module's mount runs again (a frame at most), drawing only those not drawn yet */
var STAGE_MOUNTS=[],stageScrollRaf=0;
scr.addEventListener("scroll",function(){if(stageScrollRaf)return;stageScrollRaf=requestAnimationFrame(function(){stageScrollRaf=0;STAGE_MOUNTS.forEach(function(f){f(true)})})},{passive:true});
/* a host canvas sized to its box on the phone (the device's pixels, at most 2x) */
function stageFit(cv){var k=Math.min(2,window.devicePixelRatio||1),w=Math.round(cv.offsetWidth*k),h=Math.round(cv.offsetHeight*k);if(w&&h&&(cv.width!==w||cv.height!==h)){cv.width=w;cv.height=h}return w>0&&h>0}
