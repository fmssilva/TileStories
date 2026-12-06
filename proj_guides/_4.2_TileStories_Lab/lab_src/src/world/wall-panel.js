/* The wall panel (round V7f2, the V9 study and the V1f4 mockup; Unity WallPanelView, a world-space UIDocument): the world container, one
   component for every panel put on the wall beside a place. Its contents are On tap's float (world/on-tap.js) and the card on the wall
   (world/card-wall.js); each content keeps its own layout at its design width (the card: the phone's 390 px) and is scaled as a whole.
   The panel owns, from its client's class (world/world.js worldClassOf: On tap's In the world in 2.7, the card on the wall's in 4.9, each
   empty field the container's, Marker Config › 2.5):
   - the anchor (its place's marker, which never hides: world.anchorOf) and the line to it, at most the class's line (cm on the real wall);
   - the spot: one solver (wpSpotSolve: the side with the most free wall, kept while it fits) inside the one band (world/world.js worldBand);
   - its size: 60 cm on the real wall, between 20 and 60 % of the screen's width (worldSizePx), one scale for its content (wpScale);
   - its turn toward the camera: up to the class's cap (worldTurn, 30 deg by default; 0 lies on the wall, 90 always faces the phone);
   - the visitor's pinch (size), two-finger or mouse drag (move), double tap (back to its place); "wp.moved" tells the Mini, which shows
     Back to its place while it is moved;
   - hiding under an open control (the class's hide), and the ladder: markers and names under it give way (WORLD_LADDER).
   Unity: WallPanelView (UIDocument, PanelRenderMode.WorldSpace, worldSpaceSize 390 x h, the transform's scale from WallPanelSizeRule),
   WorldSpotRule, ScreenBandRule, WallPanelTurnRule, WorldLineView (a LineRenderer, TransformZ), EnhancedTouch for pinch and drag (Native). */

/* the design width every content is drawn at (the phone card's) */
var WP_DESIGN_W=390;
/* a client's panel width on the screen now (px): 60 cm at the visitor's distance, clamped to 20-60 % of the screen (c: "ontap" or "cardwall") */
function wpPanelPx(c){return worldSizePx(c||"cardwall",worldDistance(),ph.offsetWidth)}
/* the one scale of a client's content (design px -> screen px) */
function wpScale(c){return wpPanelPx(c)/WP_DESIGN_W}
/* the line's reach in the flat frame's px: a client's line, in cm on the real wall (the wall's scale: media/model.js modelWallCm); a client
   with no line of its own (Azu's balloon) the Wall panel's default */
function wpReachPx(c){var g=camGeom();return worldClassOf(c||"cardwall").line_cm*modelWallCm()*g.dw/D.wall.plane.w}
/* ----- the spot in the world (round M2; round V7f2: the wall panel's, every content's): where the panel stands, in the flat frame's px (the wall seen from the front at this pan and
   zoom: world/wall.js camGeom), so it stays on the wall as the phone turns ----- */
/* a wall box (units) in the flat frame's px */
function wpFlatBox(b){var g=camGeom(),pl=D.wall.plane;return{x:g.ox+b.x0/pl.w*g.dw,y:g.oy+b.y0/pl.h*g.dh,w:(b.x1-b.x0)/pl.w*g.dw,h:(b.y1-b.y0)/pl.h*g.dh}}
/* a screen element's box back on the flat frame (its corners through the pose onto the wall's plane) */
function wpFlatOfRect(r){var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,c=[[r.left,r.top],[r.right,r.top],[r.left,r.bottom],[r.right,r.bottom]].map(function(v){return camUnproject((v[0]-pr.left)/q,(v[1]-pr.top)/q)}),
    xs=c.map(function(v){return v.x}),ys=c.map(function(v){return v.y});return{x:Math.min.apply(null,xs),y:Math.min.apply(null,ys),w:Math.max.apply(null,xs)-Math.min.apply(null,xs),h:Math.max.apply(null,ys)-Math.min.apply(null,ys)}}
/* what the panel keeps clear of, in the flat frame's px: the place's box (its shapes that show, its marker, its standing model), the other
   places' markers and models, the guide's button, the notices' dock, the search, the bar and the bands over the wall's top (the route's
   strip, Today's city's bar and its direction) */
function wpObstacles(p){var g=camGeom(),pl=D.wall.plane,r=(parseFloat(themeVar("--ts-touch-target"))||48)/2,out=[{x:0,y:0,w:0,h:0,own:true}];
  var ob=wtPlaceBox(p);out[0]=Object.assign(wpFlatBox(ob),{own:true});
  D.wall.pois.forEach(function(q){if(q===p||!scopeShown(q,scopeNow()))return;var x=g.ox+q.pos.x/pl.w*g.dw,y=g.oy+q.pos.y/pl.h*g.dh;out.push({x:x-r,y:y-r,w:2*r,h:2*r})});
  modelWallBoxes().forEach(function(m){if(m.id!=="m3d:"+p.id)out.push(wpFlatBox({x0:m.box.x,y0:m.box.y,x1:m.box.x+m.box.w,y1:m.box.y+m.box.h}))});
  [].forEach.call(ph.querySelectorAll(".gbtn-wrap,.ts-sysdock,.mainc .mn-top,.mainc .mn-bar,.wstrip,.ml-bar,.gw-dir"),function(e){var b=e.getBoundingClientRect();if(b.width&&b.height)out.push(wpFlatOfRect(b))});return out}
/* the nearest point of a box to a point */
function wpNear(b,x,y){return{x:Math.max(b.x,Math.min(b.x+b.w,x)),y:Math.max(b.y,Math.min(b.y+b.h,y))}}
/* the one solver (Unity WorldSpotRule, from OnTapSpotRule): w, h the panel's px; o its look (place: auto / above / below; gap); maxPx the line's reach;
   extra: boxes of its own parts it keeps clear of (the composer's arc round the marker), or a callback (box, side) giving one candidate's
   own obstacles (the tour balloon: Azu's feet, round V7d3).
   For each side (right, left, above, below and the four corners; a look's Tag place keeps it above or below) and each slide along it (12 px steps, the middle first), the
   nearest offset whose box is clear of every obstacle and inside the band (its corners on the screen as the phone holds it); among the
   sides' first fits, the one with the most free wall round it wins, a shorter line next, the side shown before kept while it fits. None
   within maxPx: null (the docked card) */
var WP_SIDES=[["r",1,0],["l",-1,0],["t",0,-1],["b",0,1],["tr",1,-1],["tl",-1,-1],["br",1,1],["bl",-1,1]];
function wpSpotSolve(p,w,h,o,maxPx,prev,extra){var g=camGeom(),pl=D.wall.plane,A={x:g.ox+p.pos.x/pl.w*g.dw,y:g.oy+p.pos.y/pl.h*g.dh},obs=wpObstacles(p).concat(Array.isArray(extra)?extra:[]),xf=typeof extra==="function"?extra:null,band=worldBand(),ins=+o.inset||0,gap=parseFloat(themeVar("--ts-space-2"))||8,
    W=ph.offsetWidth,H=ph.offsetHeight,flat=camFlat(),step=6,best=null,d0=Math.max(gap,+o.gap||0);
  if(ins)band={x0:band.x0+ins,y0:band.y0+ins,x1:band.x1-ins,y1:band.y1-ins};
  var inBand=function(b){if(flat)return b.x>=band.x0&&b.x+b.w<=band.x1&&b.y>=band.y0&&b.y+b.h<=band.y1;
    return[[b.x,b.y],[b.x+b.w,b.y],[b.x,b.y+b.h],[b.x+b.w,b.y+b.h]].every(function(c){var s=camProject(c[0],c[1],0);return!s.behind&&s.x>=band.x0&&s.x<=band.x1&&s.y>=band.y0&&s.y<=band.y1})};
  var free=function(b){var f=Math.min(b.x-band.x0,band.x1-b.x-b.w,b.y-band.y0,band.y1-b.y-b.h,60);obs.forEach(function(r){var dx=Math.max(r.x-(b.x+b.w),b.x-(r.x+r.w),0),dy=Math.max(r.y-(b.y+b.h),b.y-(r.y+r.h),0);f=Math.min(f,Math.max(dx,dy))});return f};
  WP_SIDES.forEach(function(sd){var k=sd[0];if(o.place==="above"&&k.indexOf("t")<0||o.place==="below"&&k.indexOf("b")<0||o.only&&k!==o.only)return;
    var span=sd[2]===0?h/2-gap*2:sd[1]===0?w/2-gap*3:0,slides=[0];for(var z=12;z<=span;z+=12)slides.push(-z,z);var fit=null;
    /* near (a box): the free fit nearest to it on this side (the kept spot pushed by the pose: no jump), else the first */
    var nd=1e9,more=function(){return!fit||!!o.near};
    for(var d=d0;d<=maxPx+step&&more();d+=step)for(var j=0;j<slides.length&&more();j++){var sl=slides[j],b={w:w,h:h};
      if(sd[2]===0){b.x=sd[1]>0?A.x+d:A.x-d-w;b.y=A.y-h/2+sl}else if(sd[1]===0){b.y=sd[2]>0?A.y+d:A.y-d-h;b.x=A.x-w/2+sl}
      else{var q=d*Math.SQRT1_2;b.x=sd[1]>0?A.x+q:A.x-q-w;b.y=sd[2]>0?A.y+q:A.y-q-h}
      var E=wpNear(b,A.x,A.y),len=Math.hypot(E.x-A.x,E.y-A.y);if(len>maxPx)continue;
      if(obs.some(function(r){return lbHit(b,r,gap)}))continue;if(xf&&xf(b,k).some(function(r){return lbHit(b,r,gap)}))continue;if(!inBand(b))continue;
      if(o.near){var dn=Math.hypot(b.x-o.near.x,b.y-o.near.y);if(dn<nd){nd=dn;fit={b:b,E:E,len:len,side:k}}}else fit={b:b,E:E,len:len,side:k}}
    if(!fit)return;var sc=free(fit.b)-fit.len*0.25+(k===prev?40:0);if(!best||sc>best.sc)best=Object.assign(fit,{sc:sc})});
  return best?Object.assign(best,{A:A}):null}

/* ----- placing a panel: its box on the screen (px), solved, then the visitor's move and size on top ----- */
/* st: the panel's state {place, side, dx, dy, zoom} (a content's: ui.cw); w, h the box at the panel's scale. Returns {b (screen px), A (the
   anchor on the screen), E (the line's end on the box), side, turn, seen} or null (no room: the content docks or hides) */
function wpPlace(st,w,h){var p=placeById(st.place);if(!p)return null;var gap=parseFloat(themeVar("--ts-space-6"))||32,sp=wpSpotSolve(p,w,h,{gap:gap},wpReachPx("cardwall"),st.side)||wpSpotSolve(p,w,h,{gap:gap},1e4,st.side);
  var A=worldToScreen(p.pos.x,p.pos.y),bd=worldBand(),b;
  if(sp){var c=camProject(sp.b.x+sp.b.w/2,sp.b.y+sp.b.h/2,0);b={x:c.x-w/2,y:c.y-h/2,w:w,h:h};st.side=sp.side}
  else b={x:A.x<ph.offsetWidth/2?A.x+gap:A.x-gap-w,y:A.y-h/2,w:w,h:h};
  /* round V7h0: its place off the screen (the solver found no spot in reach): the panel keeps a touch target of its line in view on that side */
  var stub=parseFloat(themeVar("--ts-touch-target"))||44,x0=bd.x0+(A.x<bd.x0?stub:0),x1=bd.x1-(A.x>bd.x1?stub:0);
  b.x=Math.max(x0,Math.min(x1-w,b.x));b.y=Math.max(bd.y0,Math.min(Math.max(bd.y0,bd.y1-h),b.y));
  /* the visitor's own move and size (pinch about the box's middle) */
  var z=st.zoom||1;if(z!==1){var cx=b.x+w/2,cy=b.y+h/2;b={x:cx-w*z/2,y:cy-h*z/2,w:w*z,h:h*z}}b.x+=st.dx||0;b.y+=st.dy||0;
  var yaw=ui.camYaw||0,turn=worldTurn(yaw,"cardwall");
  return{b:b,A:A,E:wpNear(b,A.x,A.y),side:st.side,turn:turn,seen:yaw-turn}}
/* moved by the visitor (a drag or a pinch): only then does Back to its place show (in the Mini) */
function wpMoved(st){return!!st&&(Math.abs(st.dx||0)>0.5||Math.abs(st.dy||0)>0.5||Math.abs((st.zoom||1)-1)>0.005)}
/* back to its place: the solver's spot and size again */
function wpHome(st){if(!st)return;st.dx=0;st.dy=0;st.zoom=1;emit("wp.moved",st,false)}
/* the visitor's zoom, at most this much bigger or smaller than the panel's own size */
var WP_ZOOM={min:0.6,max:3};
/* the gestures on a panel's element (el): pinch = size, a two-finger or mouse drag = move, one finger scrolls its content (as the card on
   the phone), a double tap = back to its place; repaint after each change. A touch that starts on the panel is the panel's (Unity: the
   camera's pinch leaves it alone) */
function wpGestures(el,st,repaint){var pts={},g0=null,lastTap=0,T=parseFloat(themeVar("--ts-touch-target"))||44;
  var two=function(){var k=Object.keys(pts);return k.length>=2?[pts[k[0]],pts[k[1]]]:null};
  el.addEventListener("pointerdown",function(e){if(e.pointerType==="mouse"&&e.button!==0)return;e.stopPropagation();pts[e.pointerId]={x:e.clientX,y:e.clientY};
    var now=performance.now();if(now-lastTap<320&&Object.keys(pts).length===1){lastTap=0;wpHome(st);feedback("tap");repaint();return}lastTap=now;
    var t=two();if(t)g0={d:Math.hypot(t[0].x-t[1].x,t[0].y-t[1].y),x:(t[0].x+t[1].x)/2,y:(t[0].y+t[1].y)/2,z:st.zoom||1,dx:st.dx||0,dy:st.dy||0};
    else if(e.pointerType==="mouse")g0={d:0,x:e.clientX,y:e.clientY,z:st.zoom||1,dx:st.dx||0,dy:st.dy||0,mouse:true};
    if(g0)try{el.setPointerCapture(e.pointerId)}catch(_){}},true);
  el.addEventListener("pointermove",function(e){if(!pts[e.pointerId])return;e.stopPropagation();pts[e.pointerId]={x:e.clientX,y:e.clientY};if(!g0)return;
    var q=ph.getBoundingClientRect().width/ph.offsetWidth||1,t=two(),mx,my;
    if(t){mx=(t[0].x+t[1].x)/2;my=(t[0].y+t[1].y)/2;var d=Math.hypot(t[0].x-t[1].x,t[0].y-t[1].y);if(g0.d>0)st.zoom=Math.max(WP_ZOOM.min,Math.min(WP_ZOOM.max,g0.z*d/g0.d))}
    else if(g0.mouse){mx=e.clientX;my=e.clientY;if(Math.hypot(mx-g0.x,my-g0.y)<T/6)return}else return;
    st.dx=g0.dx+(mx-g0.x)/q;st.dy=g0.dy+(my-g0.y)/q;e.preventDefault();repaint();emit("wp.moved",st,true)},true);
  var up=function(e){delete pts[e.pointerId];if(!two()&&!(g0&&g0.mouse&&Object.keys(pts).length))g0=null};
  el.addEventListener("pointerup",up,true);el.addEventListener("pointercancel",up,true);
  /* a desktop's Ctrl + wheel is the pinch (the Lab's mouse) */
  el.addEventListener("wheel",function(e){e.stopPropagation();if(!e.ctrlKey)return;e.preventDefault();st.zoom=Math.max(WP_ZOOM.min,Math.min(WP_ZOOM.max,(st.zoom||1)*Math.exp(-e.deltaY*0.002)));repaint();emit("wp.moved",st,true)},{passive:false,capture:true})}

/* hidden under an open control: a control over the panel's middle (a sheet, the guide's panel opening over it); an edge tucked under the
   Mini by the visitor's move does not hide it */
function wpUnder(b){var cx=b.x+b.w/2,cy=b.y+b.h/2;return worldClassOf("cardwall").hide==="hide"&&worldControls().some(function(c){return cx>c.l&&cx<c.l+c.w&&cy>c.t&&cy<c.t+c.h})}
/* ----- the line to the anchor: the card on the wall's line (the Line class: cm on the real wall, at least its min px), the style's skin (world/wall-panel.css) ----- */
function wpLineWidth(){var z=worldClassOf("cardline").size,g=camGeom(),px=(+z.cm||0)*modelWallCm()*g.dw/D.wall.plane.w;return Math.max(+z.min||1,Math.min(6,px))}
/* the halo each side of the line's core (px) */
var WP_HALO_PX=1.5;

/* ----- the ladder: under the open panel the markers (its own anchor excepted) and the names give way ----- */
/* the open panel's box (phone px): the card on the wall's frame, else On tap's float */
function wpOpenBox(){var el=ph.querySelector(".cwall .wpanel:not(.wp--under)")||ph.querySelector(".tapc:not(.tapc--gone) .tap-float");return el&&el.getClientRects().length?phRect(el):null}
/* the place the open panel hangs from: its marker never hides */
function wpAnchorId(){return typeof cwOn==="function"&&cwOn()?ui.cw.place:ui.tap&&!ui.tap.docked?ui.tap.id:null}
on("world.anchorOf",function(id){if(id===wpAnchorId())return true});
on("world.placeMarker",function(p){if(!worldGivesWay("marker","panel")||p.id===wpAnchorId())return;var b=wpOpenBox();if(!b)return;
  var P=worldToScreen(p.pos.x,p.pos.y),r=Math.max(22,(parseFloat(themeVar("--ts-touch-target"))||44)/2);if(P.x+r>b.l&&P.x-r<b.l+b.w&&P.y+r>b.t&&P.y-r<b.t+b.h)return"hide"});
/* round V7d3: the open panel's line (its anchor A to its end E on the frame, phone px), or null: the pieces over the wall give way to it too */
function wpOpenLine(){var r=typeof cwOn==="function"&&cwOn()&&ui.cw&&ui.cw.at;return r&&r.A&&r.E&&ph.querySelector(".cwall .wpanel:not(.wp--under)")?{A:r.A,E:r.E}:null}
/* does a segment L {A, E} cross a box {l, t, w, h} grown by g px (the slab test: the segment clipped by the box's four sides) */
function wpSegHits(L,b,g){var x0=b.l-g,y0=b.t-g,x1=b.l+b.w+g,y1=b.t+b.h+g,dx=L.E.x-L.A.x,dy=L.E.y-L.A.y,t0=0,t1=1;
  return[[-dx,L.A.x-x0],[dx,x1-L.A.x],[-dy,L.A.y-y0],[dy,y1-L.A.y]].every(function(q){if(q[0]===0)return q[1]>=0;var t=q[1]/q[0];if(q[0]<0){if(t>t1)return false;if(t>t0)t0=t}else{if(t<t0)return false;if(t<t1)t1=t}return true})}
/* the names keep off it and off its line (hard boxes: labelsPlace moves a name to a free spot, or hides one with none); the line as small
   boxes every 16 px along it. Round V7h0: On tap's float too (wpOpenBox: the one open panel), never only the card on the wall */
on("world.labelChrome",function(v,e){if(!worldGivesWay("label","panel"))return v;var b=wpOpenBox();if(!b)return v;var g=6,L=wpOpenLine(),out=[{id:"panel",hard:true,box:{x:(b.l-g-e.g.ox)/e.sc,y:(b.t-g-e.g.oy)/e.sc,w:(b.w+2*g)/e.sc,h:(b.h+2*g)/e.sc}}];
  if(L){var n=Math.max(1,Math.ceil(Math.hypot(L.E.x-L.A.x,L.E.y-L.A.y)/16)),r=8;for(var i=1;i<n;i++){var x=L.A.x+(L.E.x-L.A.x)*i/n,y=L.A.y+(L.E.y-L.A.y)*i/n;out.push({id:"panel-line",hard:true,box:{x:(x-r-e.g.ox)/e.sc,y:(y-r-e.g.oy)/e.sc,w:2*r/e.sc,h:2*r/e.sc}})}}
  return v.concat(out)});
