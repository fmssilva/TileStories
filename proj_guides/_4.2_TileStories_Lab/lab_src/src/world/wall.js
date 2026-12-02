/* The wall behind the card (wallLayer) and the test walls: Ribeira and Belém, pan and zoom (WALLS, camGeom, camPaint); each drag or zoom is the phone moving (phone.moved). Ask about the view > Azu comments links to the guidance that says them (Guide › 7.4 Azu speaks up › Content › What's in view). */
function wallLayer(){var w=document.getElementById("wall");if(!w){w=document.createElement("div");w.id="wall";w.className="wall";ph.insertBefore(w,ph.firstChild.nextSibling)}
  w.innerHTML='<button class="mk" type="button" data-marker="painting" style="left:52%;top:30%" aria-label="The Ribeira Palace"><span>'+sicon("info",20)+'</span><b>The Ribeira Palace</b></button><button class="mk dim" type="button" style="left:22%;top:58%" aria-label="Lisbon Cathedral"><span>'+sicon("star",18)+'</span><b>Lisbon Cathedral</b></button>';
  emit("wallLayer.after",w);return w}
/* the Lab opens on the authored wall, the Lisbon 1755 panorama (call 53 a), framed on the Ribeira Palace and the Twin-tower church */
LAB.wall="lisbon";ui.camX=.82;ui.camY=.5;ui.camZoom=1.1;
/* the Lab walls (B's two pictures, on the Wall switch after the panorama): the card's own (the Ribeira painting) and a test wall with many points (the Belém
   stretch of the Grande Panorama de Lisboa, Museu Nacional do Azulejo; photo CC0, Gerda Arendt, Wikimedia Commons) */
var WALLS={ribeira:{media:"media:paco_gallery_1",img:function(){return mediaSrc(this.media)},w:720,h:414,pois:D.wall.wallPois},
  belem:{media:"media:wall_belem",img:function(){return mediaSrc(this.media)},w:2400,h:1837,pois:[
    {id:"belem",name:T("Belém Tower","Torre de Belém"),u:.344,v:.55,year:1514},{id:"jeronimos",name:T("Jerónimos Monastery","Mosteiro dos Jerónimos"),u:.92,v:.37,year:1501},
    {id:"bomsucesso",name:T("The convent with the dome","O convento da cúpula"),u:.61,v:.48},{id:"ermida",name:T("The chapel on the hill","A ermida no alto"),u:.707,v:.2},
    {id:"cadaval",name:T("A noble estate","Uma quinta nobre"),u:.164,v:.36},{id:"bridge",name:T("The stone bridge","A ponte de pedra"),u:.234,v:.566},
    {id:"caravel",name:T("A ship with a lateen sail","Um barco de vela latina"),u:.5,v:.66},{id:"ship2",name:T("A ship on the Tagus","Um barco no Tejo"),u:.828,v:.61},
    {id:"palace",name:T("A palace by the river","Um palácio junto ao rio"),u:.81,v:.5},{id:"houses",name:T("Houses on the hill","Casas na encosta"),u:.39,v:.39},
    {id:"tagus",name:T("The Tagus","O Tejo"),u:.66,v:.72}]}};
function curWall(){return WALLS[LAB.wall]||WALLS.ribeira}
/* the pan kept in its range: the picture's edges (0 to 1), or wider where a feature lets the view pass them (cam.panRange: the hunt, so a
   find at the wall's foot reaches the ring in the middle, as in AR the phone simply points lower) */
function camPanClamp(v){var r=firstAnswer("cam.panRange")||[0,1];return Math.max(r[0],Math.min(r[1],v))}
/* the zoom kept in its range (1 to 3.2); a feature may hold it (cam.zoomLock: the Lab's Real length, one section a frame, world/route-way.js)
   or widen it (cam.zoomRange: the show's good spot lets the visitor step back further than the picture's frame, world/show-watch.js) */
function camZoomClamp(z){var f=firstAnswer("cam.zoomLock");if(f!=null)return f;var r=firstAnswer("cam.zoomRange")||[1,3.2];return Math.max(r[0],Math.min(r[1],z))}
/* the camera: the wall's picture as the phone sees it, panned (camX, camY) and zoomed (camZoom: nearer the wall) */
function camGeom(){var wl=curWall(),W=ph.offsetWidth,H=ph.offsetHeight,k=Math.max(W/wl.w,H/wl.h)*ui.camZoom,dw=wl.w*k,dh=wl.h*k;return{W:W,H:H,dw:dw,dh:dh,ox:(W-dw)*ui.camX,oy:(H-dh)*ui.camY}}
/* the distance along the wall from where the visitor stands to a place (round P10.7c, study _4.6 §5.2: moved from the route's rtFar, now
   the route's, search's and the summary card's): "→ 2 m" (Fun: "→ 3 big steps"), "" when the wall's scale is not verified (Places › 3.1:
   a wrong scale never shows a wrong distance), no camera, or there. Unity (PROPOSED): WallGeometry's distance */
function wallFar(place){var w=rtWall(),h=rtHere(),p=placeById(place);if(!w.verified||h==null||!p)return"";var m=routeMetres(p.pos,w)-h,a=Math.abs(m);if(a<0.5)return"";
  return(m<0?"← ":"→ ")+(audTrait("distance")==="steps"?fmt(TXT("rt_far_steps"),fmtNum(Math.max(1,Math.round(a/ROUTE_WAY.step_m)))):fmt(TXT("rt_far_m"),fmtNum(Math.round(a))))}
/* the visitor's place along the authored wall (the Wall Locator's You, merge P6.0): the middle of what the camera sees, as a share of the
   wall's width (0 to 1); null when the camera is off or sees another wall. Unity: the AR camera's pose projected on WallConfigData's plane */
function visitorAlongWall(){if(!cameraOn()||LAB.wall!=="lisbon")return null;var g=camGeom();return g.dw?Math.max(0,Math.min(1,(g.W/2-g.ox)/g.dw)):null}
/* the picture painted in the flat frame, the layer turned by the camera's pose (world/camera.js camPlace: from the side its box grows past the screen);
   a wall of copies (the Lab's long wall, world/long-wall.js) repeats its one picture side by side */
function camPaint(){var c=document.getElementById("camera");if(c&&ui.view==="main"&&wallPictureOn()){var g=camGeom(),m=camPlace(c),wl=curWall(),n=wl.copies||1;c.style.backgroundImage="url("+(n>1?wl.tileImg():wl.img())+")";
  c.style.backgroundSize=n>1?(g.dw/n).toFixed(2)+"px "+g.dh.toFixed(2)+"px":g.dw.toFixed(0)+"px "+g.dh.toFixed(0)+"px";c.style.backgroundRepeat=n>1?"repeat-x":"";c.style.backgroundPosition=(g.ox+m.x).toFixed(n>1?2:0)+"px "+(g.oy+m.y).toFixed(n>1?2:0)+"px"}emit("camPaint.after")}
on("renderPhone.before",function(keep){D.wall.wallPois=curWall().pois});on("renderPhone.after",function(keep){camPaint();ph.classList.toggle("testwall",LAB.wall!=="ribeira");camLayer();fabLayer()});
/* the Belém test wall's points are its markers, always shown (the card's wall keeps its own marker; the panorama's places are drawn by
   the world layer, world/world.js) */
on("camLayer.after",function(){var pins=ph.querySelector(".campins");if(pins&&LAB.wall==="belem"&&ui.stop==="closed"&&ui.view==="main")pins.hidden=false;
  /* the guide's button opens Ask about the view (its menu names the middle point): no pill while the panel is closed */
  var a=ph.querySelector(".camask");if(a&&!overlayOn("ask"))a.remove()});
/* drag (both ways) and zoom (the wheel, or two fingers) stand in for moving the phone; each move emits phone.moved (the guidance waits for the phone to be still) */
var camPan=null,pinch=null,ptrs={};
ph.addEventListener("pointerdown",function(e){if(ui.stop!=="closed"||ui.view!=="main"||e.target.closest(".camask,.cpin,.mk,#ptool,button,input,.gbtn-wrap,.gbmenu,.gdbub,.gdock,.gdbeat,.gdstrip,.fd-pop,.mn-bar,.mn-hint,.ts-model-wall,.wt-ball,.wt-dock,.wt-cmp,.wt-fact,.mine-sheet,.vt-sheet"))return;ptrs[e.pointerId]={x:e.clientX,y:e.clientY};
  camDrag=null;var ids=Object.keys(ptrs);if(ids.length===2){var a=ptrs[ids[0]],b=ptrs[ids[1]];pinch={d:Math.hypot(a.x-b.x,a.y-b.y),z:ui.camZoom};camPan=null}else camPan={x:e.clientX,y:e.clientY,cx:ui.camX,cy:ui.camY};e.stopPropagation()},true);
ph.addEventListener("pointermove",function(e){if(!ptrs[e.pointerId])return;ptrs[e.pointerId]={x:e.clientX,y:e.clientY};var g=camGeom(),q=ph.getBoundingClientRect().width/ph.offsetWidth;
  if(pinch){var ids=Object.keys(ptrs),a=ptrs[ids[0]],b=ptrs[ids[1]];if(a&&b){ui.camZoom=camZoomClamp(pinch.z*Math.hypot(a.x-b.x,a.y-b.y)/pinch.d)}}
  else if(camPan){var sx=g.dw-g.W,sy=g.dh-g.H;if(sx>0)ui.camX=camPanClamp(camPan.cx-(e.clientX-camPan.x)/q/sx);if(sy>0)ui.camY=camPanClamp(camPan.cy-(e.clientY-camPan.y)/q/sy)}
  if(pinch||camPan)emit("phone.moved")
  camPaint();camLayer();e.stopPropagation()},true);
["pointerup","pointercancel"].forEach(function(t){ph.addEventListener(t,function(e){delete ptrs[e.pointerId];if(Object.keys(ptrs).length<2)pinch=null;if(!Object.keys(ptrs).length)camPan=null},true)});
ph.addEventListener("wheel",function(e){if(ui.stop!=="closed"||ui.view!=="main")return;e.preventDefault();ui.camZoom=camZoomClamp(ui.camZoom*(e.deltaY<0?1.1:1/1.1));emit("phone.moved");camPaint();camLayer()},{capture:true,passive:false});
/* camera-ask's own drag: the pan above replaces it */
camDrag=null;
/* Editor: Guide tab > Ask about the view gets the wall and What's in view's state (DC37, EDITOR_INDEX 7.5): the mascot's comments on the
   points in view are the guidance group What's in view; its one switch lives in Guide › 7.4 The mascot speaks up, so here it is a
   reference row (its state read only, "Edit in Guide › The mascot speaks up ›"), never a second control */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  var gp=D.guidance?gdGroupPath("inview"):null;
  addRows(d,"s7cam",(gp?edRefRow("The mascot comments",gp+"on","7.4","gd:g:inview"):"")+
    row("Wall (the Lab)",pseg("LAB.wall",["ribeira","belem","lisbon"],["Ribeira painting","Belém panorama (11 points)","Lisbon 1755 (the wall’s places)"]),"Ribeira: the card’s own wall. Belém: a test wall from the Grande Panorama de Lisboa (Museu Nacional do Azulejo; photo CC0, Gerda Arendt) with 11 points. Lisbon 1755: the authored wall’s own picture, its places drawn in their looks with their regions and Wall Life (Places › The wall). Drag pans, the wheel or two fingers zoom: the Lab’s stand-in for moving the phone nearer or farther."),"Try");
  return d.innerHTML});
on("modelSig.sig",function(h){return h+"#wall:"+LAB.wall});
/* each row's demo: the wall itself (The mascot comments is a reference row: no control, no demo) */
rowDemos({"LAB.wall":{wall:true,ring:"#wall"}});
