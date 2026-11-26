/* Main AR (merge P4.2, call 14's screens line, call 53 a; from the frozen World Lab's 31_main.js mainChrome, BAR, nearPoi, wallAway,
   minimap): the router's screen "main", the wall the visitor looks at, and its chrome while no card is open. Its parts, each an
   option of App › Screens › Main AR screen (D.app.main), each on the shared components:
   - the finding parts: one search field (places first, then the question handed to Ask about the view), its voice and filter buttons,
     the category filter (chips that dim the other places on the wall and the pointers), "Near …" (the place nearest the screen's centre);
   - Where am I: the wall mini-map (the panorama, the camera's window, the places' dots; a tap turns there), by default only while the
     phone points away from the wall, with Help's hint ("Point your phone at the tiles");
   - the action bar (the navigation bar component, glass): 2-5 of the app's destinations, the guide's ✦ in its raised middle slot
     (world/guide-button.js draws the ✦; it stands there while the bar shows);
   - the zoom buttons (Unity's zoom_settings.show_ui_buttons), Pointing (world/pointing.js).
   Lab only: the preview bar's Phone · Scene switch (LAB.screen): Scene is W's Wall view, the wall without the app's chrome, every
   shape outlined. Unity: one UI Toolkit screen over the camera (UI/Screen/Main, new), NavBarView, MinimapView, SearchUIHost. */
D.app.main={search:{at:"top",voice:true,filter:true},lenses:{at:"filter"},minimap:{at:"lost",dots:true},near:"search",
  buttons:{items:["explore","azu","you","",""]},hints:{tracking:true},zoom:{buttons:false}};
ui.catFilter="all";ui.catOpen=false;ui.mapOpen=false;ui.mainQ="";
/* the action bar's catalogue: what each button is and where it goes (Unity: one ScriptableObject row each); the default bar is W's
   Explore · ✦ · You (call 55 a): Settings lives inside You */
var MAIN_BAR={explore:{icon:"list",word:"explore_open",go:function(){goScreen("explore");renderPhone(false)}},
  azu:{icon:"sparkles",word:"main_bar_guide",go:null},
  tours:{icon:"tour",word:"main_bar_tours",go:function(){goScreen("explore");renderPhone(false)}},
  map:{icon:"compass",word:"main_bar_map",go:function(){ui.mapOpen=!ui.mapOpen;renderPhone(false)}},
  you:{icon:"user",word:"main_bar_you",go:function(){goScreen("you");renderPhone(false)}},
  album:{icon:"grid",word:"album_title",go:function(){goScreen("album");renderPhone(false)}},
  settings:{icon:"gear",word:"main_bar_settings",go:function(){openOverlay("settings");renderPhone(true)}}};
/* the chrome shows on the main screen with the camera, while no card, tour, tap or panel covers the wall (the ✦ menu keeps it) */
function mainOn(){return ui.view==="main"&&ui.stop==="closed"&&cameraOn()&&LAB.screen!=="scene"&&!G.on&&!ui.tap&&!overlayOn("ask")&&!overlayOn("settings")&&!overlayOn("contents")}
function mainBarItems(){return(D.app.main.buttons.items||[]).filter(function(k){return MAIN_BAR[k]}).slice(0,5)}
/* the ✦ stands in the bar's middle slot when the bar offers the guide */
function mainBarHasGuide(){return mainOn()&&mainBarItems().indexOf("azu")>=0}
/* the places a visitor may find on this wall (the authored wall's places on the panorama, a Lab wall's points) */
function mainPlaces(){return LAB.wall==="lisbon"?D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return{id:p.id,name:L(p.name),cat:p.category,x:s.x,y:s.y,place:p}}):
  (D.wall.wallPois||[]).map(function(p){var s=poiScreen(p);return{id:p.id,name:L(p.name),cat:"",x:s.x,y:s.y,place:null}})}
/* the place nearest the screen's centre, close enough to it (W: within 22 % of the screen's width) */
function mainNear(){if(camAway())return null;var W=ph.offsetWidth,H=ph.offsetHeight,best=null,bd=W*0.22;mainPlaces().forEach(function(p){var d=Math.hypot(p.x-W/2,p.y-H/2);if(d<bd){bd=d;best=p}});return best}
/* the category filter lets a place through */
function mainCatOk(p){return ui.catFilter==="all"||!p||p.category===ui.catFilter}
/* the search: places whose name holds the words first, then the question for Ask about the view */
function mainResults(q){q=(q||"").trim().toLowerCase();if(!q)return[];var hits=mainPlaces().filter(function(p){return p.name.toLowerCase().indexOf(q)>=0}).slice(0,4);return hits}

/* ----- the chrome's parts ----- */
/* the field's placeholder: "Near …" the place nearest the centre (when the option is on and a place is near), else the plain one */
function mainSearchPh(np){return D.app.main.near==="search"&&np?nameIn(TXT("main_near"),"{0}",np.name):TXT("main_search_ph")}
function mainSearch(){var Sr=D.app.main.search;if(Sr.at==="off")return"";var ph1=mainSearchPh(mainNear());
  return'<div class="mn-search">'+compHtml("panel",{kind:"glass",bare:true,hook:"mn-searchp",html:uiIcon("search")+'<input data-visitor class="mn-q" type="search" autocomplete="off" aria-label="'+TXH("main_search_ph")+'" placeholder="'+esc(ph1)+'" value="'+esc(ui.mainQ)+'">'+
    (Sr.voice?compHtml("iconButton",{icon:"mic",size:"s",aria:TXT("main_voice"),attrs:' data-main="voice"'}):"")+(Sr.filter?compHtml("iconButton",{icon:"sliders",size:"s",aria:TXT("main_filter"),attrs:' data-main="filter" aria-pressed="'+(ui.catOpen||ui.catFilter!=="all")+'"'}):"")})+
    '<div class="mn-results">'+mainResultsHtml()+'</div></div>'}
function mainResultsHtml(){var q=ui.mainQ.trim();if(!q)return"";var hits=mainResults(q);
  return compHtml("panel",{kind:"glass",bare:true,hook:"mn-resp",html:compHtml("list",{rows:hits.map(function(p){return{lead:{icon:"pin"},title:p.name,line:p.place?L(wallCat(p.place).name):"",lineIcon:p.place?wallCat(p.place).symbol:"",attrs:' data-mainplace="'+esc(p.id)+'" tabindex="0"'}}).concat([{lead:{icon:"spark"},title:nameIn(TXT("main_ask_q"),"{0}",q),line:TXT("main_ask_line"),attrs:' data-mainask="1" tabindex="0"'}])})})}
function mainLenses(){var M=D.app.main;if(M.lenses.at==="off"||M.lenses.at==="filter"&&!ui.catOpen&&ui.catFilter==="all"||LAB.wall!=="lisbon")return"";
  return compHtml("chipRow",{layout:"scroll",hook:"mn-lens",chips:[compHtml("chip",{label:TXT("main_cat_all"),on:ui.catFilter==="all",attrs:' data-maincat="all"'})].concat(D.wall.cats.map(function(c){return compHtml("chip",{label:L(c.name),icon:c.symbol,on:ui.catFilter===c.key,attrs:' data-maincat="'+c.key+'"'})}))})}
/* the mini-map: the wall's picture, the camera's window (the screen's corners back on the wall), the places' dots */
function mainMinimap(){var M=D.app.main,at=M.minimap.at,pm=prefOf("minimap");if(pm==="off")return"";if(pm==="always"&&at==="lost")at="bottom";if(at==="off"||at==="lost"&&!camAway()&&!ui.mapOpen)return"";var g=camGeom(),W=g.W,H=g.H,c=[[0,0],[W,0],[W,H],[0,H]].map(function(q){var f=camUnproject(q[0],q[1]);return[(f.x-g.ox)/g.dw*100,(f.y-g.oy)/g.dh*100]}),
    cl=function(v){return Math.max(-5,Math.min(105,v))},xs=c.map(function(q){return cl(q[0])}),ys=c.map(function(q){return cl(q[1])}),x0=Math.min.apply(null,xs),y0=Math.min.apply(null,ys);
  var dots=M.minimap.dots?mainPlaces().map(function(p){var u=p.place?p.place.pos.x/D.wall.plane.w*100:null,v=p.place?p.place.pos.y/D.wall.plane.h*100:null;if(u==null){var w=(D.wall.wallPois||[]).filter(function(q){return q.id===p.id})[0];u=w.u*100;v=w.v*100}
    return'<i class="mn-dot'+(mainCatOk(p.place)?"":" dim")+'" style="left:'+u.toFixed(1)+'%;top:'+v.toFixed(1)+'%"></i>'}).join(""):"";
  return'<button type="button" class="mn-map'+(at==="top"?" top":"")+'" data-main="map" aria-label="'+TXH("main_map")+'"><span class="mn-pic" style="background-image:url('+curWall().img()+');aspect-ratio:'+curWall().w+' / '+curWall().h+'">'+
    '<span class="mn-view" style="left:'+x0.toFixed(1)+'%;top:'+y0.toFixed(1)+'%;width:'+(Math.max.apply(null,xs)-x0).toFixed(1)+'%;height:'+(Math.max.apply(null,ys)-y0).toFixed(1)+'%"></span>'+dots+'</span></button>'}
function mainHint(){if(!D.app.main.hints.tracking||!camAway())return"";return'<div class="mn-hint">'+compHtml("panel",{kind:"glass",lead:uiIcon("scan"),title:TXT("main_hint"),body:esc(TXT("main_hint_line")),hook:"mn-hintp"})+'</div>'}
function mainZoom(){if(!D.app.main.zoom.buttons)return"";return'<div class="mn-zoom">'+compHtml("iconButton",{icon:"add",aria:TXT("main_zoom_in"),attrs:' data-main="zin"'})+compHtml("iconButton",{icon:"minus",aria:TXT("main_zoom_out"),attrs:' data-main="zout"'})+'</div>'}
function mainBar(){var its=mainBarItems();if(its.length<2)return"";
  return'<div class="mn-bar">'+compHtml("navBar",{fill:"glass",indicator:"none",iconColour:"neutral",labels:"both",items:its.map(function(k){return{id:k,label:TXT(MAIN_BAR[k].word),icon:k==="azu"?"":uiIcon(MAIN_BAR[k].icon),colour:"ink"}})})+'</div>'}
/* the chrome, laid over the wall (one layer, .mainc; Pointing draws its pointers in it) */
function mainChrome(){return'<div class="mainc" data-items="'+mainBarItems().length+'"><div class="mn-top">'+mainSearch()+mainLenses()+'</div>'+mainHint()+mainMinimap()+mainZoom()+pointersHtml()+mainBar()+'</div>'}
function mainPaint(){var o=ph.querySelector(".mainc");if(o)o.remove();ph.classList.toggle("mainbar",mainBarHasGuide());ph.classList.toggle("on-scene",LAB.screen==="scene"&&ui.view==="main");
  /* a tour on the wall keeps only the pointers (call 113 c: dimmed like the markers, under the balloon; world/world-tour.js answers) */
  var only=!mainOn()&&firstAnswer("main.pointersOnly")===true;if(!mainOn()&&!only)return;
  var d=document.createElement("div");d.innerHTML=only?'<div class="mainc mainc--ptr">'+pointersHtml()+'</div>':mainChrome();var el=d.firstChild,w=document.getElementById("wall");ph.insertBefore(el,w?w.nextSibling:null);pointersFit(el)}
on("renderPhone.after",function(){mainPaint();if(mainBarHasGuide()&&!ph.querySelector(".gbtn-wrap"))fabLayer()});
/* the camera moved: the parts that read it follow (Near, the map's window, the hint, the pointers), the field keeps its focus */
on("camPaint.after",function(){if(!mainOn())return;var a=document.activeElement,typing=a&&a.classList&&a.classList.contains("mn-q");if(typing)return;mainPaint()});
on("configChanged",function(){if(ui.view==="main")mainPaint()});on("tap.opened",function(){mainPaint();fabLayer()});on("tap.closed",function(){mainPaint();fabLayer()});on("profileChanged",function(){if(ui.view==="main")mainPaint()});

/* ----- what the visitor does ----- */
/* a found place: the camera turns to it (frontal, its point at the screen's centre) and its On tap opens; a Lab wall's point: Ask names it */
function mainGoPlace(id){ui.mainQ="";var p=D.wall.pois.filter(function(x){return x.id===id})[0];if(LAB.wall==="lisbon"&&p){var g=camGeom(),pl=D.wall.plane,sx=g.W-g.dw,sy=g.H-g.dh;ui.camYaw=ui.camPitch=ui.camRoll=0;
    if(sx)ui.camX=Math.max(0,Math.min(1,(g.W/2-p.pos.x/pl.w*g.dw)/sx));if(sy)ui.camY=Math.max(0,Math.min(1,(g.H/2-p.pos.y/pl.h*g.dh)/sy));emit("phone.moved");camPaint();renderPhone(false);tapOpen(id);return}
  renderPhone(false);var w=(D.wall.wallPois||[]).filter(function(x){return x.id===id})[0];if(w)camAsk(L(w.name))}
/* a question the places do not answer goes to Ask about the view, as typed */
function mainAsk(q){ui.mainQ="";renderPhone(false);camAsk(q)}
ph.addEventListener("input",function(e){var t=e.target;if(!t.classList||!t.classList.contains("mn-q"))return;ui.mainQ=t.value;var r=ph.querySelector(".mn-results");if(r)r.innerHTML=mainResultsHtml()},true);
ph.addEventListener("keydown",function(e){var t=e.target;if(e.key!=="Enter"||!t.classList||!t.classList.contains("mn-q"))return;e.preventDefault();var q=t.value.trim();if(!q)return;var h=mainResults(q);if(h.length)mainGoPlace(h[0].id);else mainAsk(q)},true);
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".mainc"))return;
  var pl=t.closest("[data-mainplace]");if(pl){e.stopPropagation();feedback("tap");mainGoPlace(pl.dataset.mainplace);return}
  if(t.closest("[data-mainask]")){e.stopPropagation();mainAsk(ui.mainQ.trim());return}
  var c=t.closest("[data-maincat]");if(c){e.stopPropagation();ui.catFilter=c.dataset.maincat;renderPhone(false);worldKick();return}
  var it=t.closest("[data-navsec]");if(it&&MAIN_BAR[it.dataset.navsec]&&MAIN_BAR[it.dataset.navsec].go){e.stopPropagation();feedback("tap");MAIN_BAR[it.dataset.navsec].go();return}
  var b=t.closest("[data-main]");if(!b)return;e.stopPropagation();var k=b.dataset.main;
  if(k==="filter"){ui.catOpen=!ui.catOpen;renderPhone(false)}
  else if(k==="voice"){ui.mainQ="";openOverlay("ask");renderPhone(true);emit("view.opened","the search's voice")}
  else if(k==="zin"||k==="zout"){ui.camZoom=Math.max(1,Math.min(3.2,ui.camZoom*(k==="zin"?1.25:0.8)));emit("phone.moved");camPaint();camLayer()}
  else if(k==="map"){var r=b.getBoundingClientRect(),fx=(e.clientX-r.left)/r.width,fy=(e.clientY-r.top)/r.height,g=camGeom(),sx=g.W-g.dw,sy=g.H-g.dh;ui.camYaw=ui.camPitch=ui.camRoll=0;
    if(sx)ui.camX=Math.max(0,Math.min(1,(g.W/2-fx*g.dw)/sx));if(sy)ui.camY=Math.max(0,Math.min(1,(g.H/2-fy*g.dh)/sy));ui.mapOpen=false;emit("phone.moved");camPaint();renderPhone(false)}},true);

/* ----- Lab only: the preview bar's Phone · Scene switch (LAB.screen) ----- */
on("ptool.html",function(h){return h+'<button type="button" data-pt="scene" aria-pressed="'+(LAB.screen==="scene")+'" title="'+TXH("pbar_tip_scene")+'">'+TXH(LAB.screen==="scene"?"pbar_scene":"pbar_phone_scene")+'</button>'});
function sceneSet(on){LAB.screen=on?"scene":"phone";if(on){if(ui.tap)tapClose();goScreen("main",{stop:"closed"});closeOverlays()}renderPhone(false);worldKick()}
document.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-pt="scene"]');if(!b)return;e.stopPropagation();e.preventDefault();sceneSet(LAB.screen!=="scene")},true);

/* the self-test's signature: the chrome as drawn for the bar's options (its words, its parts, the bar's items) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.(main|pointing)/))return;var un=viewAs("main"),st=ui.stop,keep=[ui.mapOpen,ui.catOpen,ui.camYaw];ui.stop="closed";ui.mapOpen=true;ui.catOpen=true;
  try{cx.main=mainChrome()+"#bar:"+mainBarItems().join(",")+"#near:"+mainSearchPh({name:"…"});ui.camYaw=70;cx.main+="#away:"+mainHint()}finally{ui.stop=st;ui.mapOpen=keep[0];ui.catOpen=keep[1];ui.camYaw=keep[2];un()}});
on("modelSig.sig",function(s,cx){return s+(cx.main||"")});
COMP["ap:main"]=["Screens","Main AR screen"];
