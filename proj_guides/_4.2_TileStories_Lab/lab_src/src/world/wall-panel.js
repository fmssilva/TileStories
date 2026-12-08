/* The wall panel (round V7f2, the V9 study and the V1f4 mockup; Unity WallPanelView, a world-space UIDocument): the world container, one
   component for every panel put on the wall beside a place. Its contents are On tap's float (world/on-tap.js) and the card on the wall
   (world/card-wall.js); each content keeps its own layout at its design width (the card: the phone's 390 px) and is scaled as a whole.
   The panel owns, from its client's class (world/world.js worldClassOf: On tap's In the world in 2.7, the card on the wall's in 4.9, each
   empty field this wall's (Marker Config › 2.5), else the App tab's (1.2.11 In the world)):
   - the anchor (its place's marker, which never hides: world.anchorOf) and the line to it, at most the class's line (cm on the real wall);
   - the spot: one solver (wpSpotSolve: the side with the most free wall, kept while it fits) inside the one band (world/world.js worldBand);
   - its size: 60 cm on the real wall, between 20 and 60 % of the screen's width (worldSizePx), one scale for its content (wpScale);
   - its turn toward the camera: up to the class's cap (worldTurn, 30 deg by default; 0 lies on the wall, 90 always faces the phone);
   - the visitor's pinch (size), two-finger or mouse drag (move), double tap (back to its place); "wp.moved" tells its clients;
   - WP-100 / WP-104 (round L-DC4): once moved or sized, a soft ⤢ on its top-right corner (half outside): a tap puts it back (wpResetSync);
   - hiding under an open control (the class's hide), and the ladder: markers and names under it give way (WORLD_LADDER).
   Round WCL (WP-57): the fit ladder (wpSpotFit, WP-68: others give way, then the panel shrinks to its floor, never over its own place),
   the band's height cap (wpScale, WP-63), the one line layer over the wall's canvas (wpLineLayer: the line behind its marker, its regions, a
   model and the panel, WP-59). The content slot is generic (WP-69): the container gives a box, a scale and a turn; the client's adapter fills it (a
   UI document today: On tap's float, the card; a 3D object later).
   Unity: WallPanelView (UIDocument, PanelRenderMode.WorldSpace, worldSpaceSize 390 x h, the transform's scale from WallPanelSizeRule),
   WorldSpotRule, ScreenBandRule, WallPanelTurnRule, WorldLineView (a LineRenderer, TransformZ), EnhancedTouch for pinch and drag (Native). */

/* the design width every content is drawn at (the phone card's) */
var WP_DESIGN_W=390;
/* a client's panel width on the screen now (px): 60 cm at the visitor's distance, clamped to 20-60 % of the screen (c: "ontap" or "cardwall") */
function wpPanelPx(c){return worldSizePx(c||"cardwall",worldDistance(),ph.offsetWidth)}
/* the one scale of a client's content (design px -> screen px); dh: the content's design height, the panel then never taller than the
   band (WP-63: a phone held sideways, a sheet open: the whole panel shrinks, one scale) */
function wpScale(c,dh){var k=wpPanelPx(c)/WP_DESIGN_W;if(dh){var bd=worldBand();k=Math.min(k,(bd.y1-bd.y0)/dh)}return k}
/* a client's most on the screen (px): its class's largest size (60 % of the width for a panel) */
function wpMaxPx(c){return worldClamp(1e9,worldClassOf(c||"cardwall").size,ph.offsetWidth)}
/* a client's floor on the screen (px): its class's least size (20 % of the width for a panel) */
function wpFloorPx(c){var z=worldClassOf(c||"cardwall").size;return z.min==null||z.min===""?0:z.min_u==="%"?z.min/100*ph.offsetWidth:+z.min}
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
   places' markers and models (soft: the ladder hides them under the panel, so they give way when nothing else fits), the guide's button,
   the notices' dock, the zoom buttons (WP-64), the search, the bar and the bands over the wall's top (the route's strip, Today's city's
   bar and its direction) */
function wpObstacles(p){var g=camGeom(),pl=D.wall.plane,r=(parseFloat(themeVar("--ts-touch-target"))||48)/2,out=[{x:0,y:0,w:0,h:0,own:true}];
  var ob=wtPlaceBox(p);out[0]=Object.assign(wpFlatBox(ob),{own:true});
  D.wall.pois.forEach(function(q){if(q===p||!scopeShown(q,scopeNow()))return;var x=g.ox+q.pos.x/pl.w*g.dw,y=g.oy+q.pos.y/pl.h*g.dh;out.push({x:x-r,y:y-r,w:2*r,h:2*r,soft:true})});
  modelWallBoxes().forEach(function(m){if(m.id!=="m3d:"+p.id)out.push(Object.assign(wpFlatBox({x0:m.box.x,y0:m.box.y,x1:m.box.x+m.box.w,y1:m.box.y+m.box.h}),{soft:true}))});
  [].forEach.call(ph.querySelectorAll(".gbtn-wrap,.ts-sysdock,.mainc .mn-top,.mainc .mn-bar,.mainc .mn-zoom,.wstrip,.ml-bar,.gw-dir"),function(e){var b=e.getBoundingClientRect();if(b.width&&b.height)out.push(wpFlatOfRect(b))});return out}
/* the nearest point of a box to a point */
function wpNear(b,x,y){return{x:Math.max(b.x,Math.min(b.x+b.w,x)),y:Math.max(b.y,Math.min(b.y+b.h,y))}}
/* the one solver (Unity WorldSpotRule, from OnTapSpotRule): w, h the panel's px; o its look (place: auto / above / below; gap); maxPx the line's reach;
   extra: boxes of its own parts it keeps clear of (the composer's arc round the marker), or a callback (box, side) giving one candidate's
   own obstacles (the tour balloon: Azu's feet, round V7d3); o.hard: only the hard obstacles (the soft ones give way).
   For each side (right, left, above, below and the four corners; a look's Tag place keeps it above or below) and each slide along it (12 px steps, the middle first), the
   nearest offset whose box is clear of every obstacle and inside the band (its corners on the screen as the phone holds it); among the
   sides' first fits, the one with the most free wall round it wins, a shorter line next, the side shown before kept while it fits (o.hold: a client taking over the place's container holds it hard, D8). None
   within maxPx: null (the docked card) */
var WP_SIDES=[["r",1,0],["l",-1,0],["t",0,-1],["b",0,1],["tr",1,-1],["tl",-1,-1],["br",1,1],["bl",-1,1]];
function wpSpotSolve(p,w,h,o,maxPx,prev,extra){var g=camGeom(),pl=D.wall.plane,A={x:g.ox+p.pos.x/pl.w*g.dw,y:g.oy+p.pos.y/pl.h*g.dh},obs=wpObstacles(p).filter(function(r){return!(o.hard&&r.soft)}).concat(Array.isArray(extra)?extra:[]),xf=typeof extra==="function"?extra:null,band=worldBand(),ins=+o.inset||0,gap=parseFloat(themeVar("--ts-space-2"))||8,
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
    if(!fit)return;var sc=free(fit.b)-fit.len*0.25+(k===prev?(o.hold?400:40):0);if(!best||sc>best.sc)best=Object.assign(fit,{sc:sc})});
  return best?Object.assign(best,{A:A}):null}
/* round WCL, the fit ladder over the one solver (WP-68; Unity WorldSpotRule): every obstacle; then the soft ones give way (the other
   places' markers and models, hidden under the panel by the ladder); then the panel shrinks, one scale in WP_FIT_STEP steps, down to its
   floor (floorW px), clear of the hard ones only (its own place, the screen's rows, the band). -> the solver's spot with k (the scale
   taken) and tier ("all", "hard", "shrink"), or null: never a spot over its own place */
var WP_FIT_STEP=0.04;
function wpSpotFit(p,w,h,o,maxPx,prev,extra,floorW){var sp=wpSpotSolve(p,w,h,o,maxPx,prev,extra);if(sp)return Object.assign(sp,{k:1,tier:"all"});
  var oh=Object.assign({},o,{hard:true});sp=wpSpotSolve(p,w,h,oh,maxPx,prev,extra);if(sp)return Object.assign(sp,{k:1,tier:"hard"});
  for(var i=1;w*(1-i*WP_FIT_STEP)>=(floorW||0)-0.5&&i*WP_FIT_STEP<0.95;i++){var k=1-i*WP_FIT_STEP;sp=wpSpotSolve(p,w*k,h*k,oh,maxPx,prev,extra);if(sp)return Object.assign(sp,{k:k,tier:"shrink"})}
  return null}

/* ----- placing a panel: its box on the screen (px), solved, then the visitor's move and size on top ----- */
/* st: the panel's state {place, side, dx, dy, zoom} (a content's: ui.cw); w, h the box at the panel's scale; c the client's key. Returns
   {b (screen px), A (the anchor on the screen), E (the line's end on the box), side, turn, seen, k (the fit's scale, WP-68)} or null */
function wpPlace(st,w,h,c){c=c||"cardwall";var p=placeById(st.place);if(!p)return null;var gap=parseFloat(themeVar("--ts-space-6"))||32,fl=wpFloorPx(c),
    sp=wpSpotFit(p,w,h,{gap:gap,hold:!!st.hold},wpReachPx(c),st.side,null,fl)||wpSpotFit(p,w,h,{gap:gap,hold:!!st.hold},1e4,st.side,null,fl),k=sp?sp.k:1;w*=k;h*=k;
  var A=worldToScreen(p.pos.x,p.pos.y),bd=worldBand(),b;
  if(sp){var q=camProject(sp.b.x+sp.b.w/2,sp.b.y+sp.b.h/2,0);b={x:q.x-w/2,y:q.y-h/2,w:w,h:h};st.side=sp.side}
  else b={x:A.x<ph.offsetWidth/2?A.x+gap:A.x-gap-w,y:A.y-h/2,w:w,h:h};
  /* round V7h0: its place off the screen (the solver found no spot in reach): the panel keeps a touch target of its line in view on that side */
  var stub=parseFloat(themeVar("--ts-touch-target"))||44,x0=bd.x0+(A.x<bd.x0?stub:0),x1=bd.x1-(A.x>bd.x1?stub:0);
  var mv=wpFit(b,{x0:x0,x1:x1,y0:bd.y0,y1:bd.y1});b.x+=mv.dx;b.y+=mv.dy;
  /* the visitor's own move and size (pinch about the box's middle) */
  var z=st.zoom||1;if(z!==1){var cx=b.x+w/2,cy=b.y+h/2;b={x:cx-w*z/2,y:cy-h*z/2,w:w*z,h:h*z}}b.x+=st.dx||0;b.y+=st.dy||0;
  var yaw=ui.camYaw||0,turn=worldTurn(yaw,c);
  return{b:b,A:A,E:wpNear(b,A.x,A.y),side:st.side,turn:turn,seen:yaw-turn,k:k,tier:sp?sp.tier:"none"}}
/* moved by the visitor (a drag or a pinch): only then does the panel's ⤢ show (WP-100) */
function wpMoved(st){return!!st&&(Math.abs(st.dx||0)>0.5||Math.abs(st.dy||0)>0.5||Math.abs((st.zoom||1)-1)>0.005)}
/* back to its place: the solver's spot and size again */
function wpHome(st){if(!st)return;st.dx=0;st.dy=0;st.zoom=1;emit("wp.moved",st,false)}
/* WP-100 / WP-104 (round L-DC4): the panel's ⤢, one for every client: a soft glass icon button on its top-right corner, half outside, shown
   only while the visitor has moved or sized it; a tap = back to its place and size (wpHome, as the double tap). Unity: WallPanelView's reset
   IconButtonView (Native) */
function wpResetSync(el,st){if(!el)return;var b=el.querySelector(":scope > .wp-reset");
  if(!b){var d=document.createElement("div");d.innerHTML=compHtml("iconButton",{icon:"expand",size:"s",aria:TXT("wp_reset"),attrs:' data-wpreset="1"'});b=d.firstChild;b.classList.add("wp-reset");el.appendChild(b)}
  b.hidden=!wpMoved(st)}
/* the visitor's zoom, at most this much bigger or smaller than the panel's own size */
var WP_ZOOM={min:0.6,max:3};
/* the gestures on a panel's element (el): pinch = size, a two-finger or mouse drag = move, one finger scrolls its content (as the card on
   the phone), a double tap = back to its place; repaint after each change. A touch that starts on the panel is the panel's (Unity: the
   camera's pinch leaves it alone) */
function wpGestures(el,st,repaint){var pts={},g0=null,lastTap=0,T=parseFloat(themeVar("--ts-touch-target"))||44,rp=repaint;repaint=function(){rp();wpResetSync(el,st)};wpResetSync(el,st);
  el.addEventListener("click",function(e){if(!e.target.closest(".wp-reset"))return;e.stopPropagation();wpHome(st);feedback("tap");repaint()},true);
  var two=function(){var k=Object.keys(pts);return k.length>=2?[pts[k[0]],pts[k[1]]]:null};
  el.addEventListener("pointerdown",function(e){if(e.pointerType==="mouse"&&e.button!==0)return;e.stopPropagation();if(e.target.closest(".wp-reset"))return;pts[e.pointerId]={x:e.clientX,y:e.clientY};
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
function wpUnder(b,c){var cx=b.x+b.w/2,cy=b.y+b.h/2;return worldClassOf(c||"cardwall").hide==="hide"&&worldControls().some(function(c){return cx>c.l&&cx<c.l+c.w&&cy>c.t&&cy<c.t+c.h})}
/* ----- the one line (round V2c; round WCL, WP-59 / OT-59; Unity WorldLineView): from the marker's centre to the panel's (or the body's)
   centre, drawn in the one line layer over the wall's canvas (wpLineLayer): its own marker and regions cut out of it, a standing model
   and the panel over it: it is seen only between them. No ring, no route round a model, no x-ray. Its shape is its kind's: straight (rod and
   post too), a soft S (string, pencil: a wave up to 8 % of its length), a coil (spring) ----- */
function tcpPath(A,E,kind,s){if(kind!=="string"&&kind!=="pencil")return[A,E];var dx=E.x-A.x,dy=E.y-A.y,L=Math.hypot(dx,dy)||1,nx=-dy/L,ny=dx/L,a=Math.min(18*s,L*0.08);
  return tcpBez([A,{x:A.x+dx/3+nx*a,y:A.y+dy/3+ny*a},{x:A.x+dx*2/3-nx*a,y:A.y+dy*2/3-ny*a},E],24)}
function tcpBez(P,n){var o=[];for(var i=0;i<=n;i++){var t=i/n,u=1-t;o.push({x:u*u*u*P[0].x+3*u*u*t*P[1].x+3*u*t*t*P[2].x+t*t*t*P[3].x,y:u*u*u*P[0].y+3*u*u*t*P[1].y+3*u*t*t*P[2].y+t*t*t*P[3].y})}return o}
// The spring's coil along the base points
function tcpCoil(pts,s){var out=[],tot=0,L=[];for(var i=1;i<pts.length;i++){L.push(Math.hypot(pts[i].x-pts[i-1].x,pts[i].y-pts[i-1].y));tot+=L[i-1]}
  var per=11*s,amp=5*s,acc=0;for(i=0;i<pts.length-1;i++){var a=pts[i],b=pts[i+1],l=L[i]||0.001,n=Math.max(1,Math.round(l/(2*s))),tx=(b.x-a.x)/l,ty=(b.y-a.y)/l;
    for(var k=0;k<n;k++){var f=k/n,ss=acc+l*f,ph=ss/per*2*Math.PI,env=Math.min(1,ss/(14*s),(tot-ss)/(14*s));out.push({x:a.x+(b.x-a.x)*f-ty*amp*Math.sin(ph)*env,y:a.y+(b.y-a.y)*f+tx*amp*Math.sin(ph)*env})}acc+=l}
  out.push(pts[pts.length-1]);return out}
function tcpPathD(pts){return"M"+pts.map(function(q){return q.x.toFixed(1)+" "+q.y.toFixed(1)}).join(" L")}
// The line as an SVG in its layer's px: halo and core (drawn from the marker as it enters); rod and post their shine
// proj (the Lift part): each point and its share along the line (0 at the marker, 1 at the panel) to the screen: the line rises off the
// wall to the lifted panel (camProject with its z)
/* holes: its own place's shapes the line passes behind (wpLineHoles), cut out of it (a clip path, even-odd: the screen less the holes) */
var WP_MASK_N=0;
function wpLineSvg(A,E,plan,s,proj,lw,holes){var kind=plan.line;if(kind==="none"||!E)return"";var base=tcpPath(A,E,kind,s),ptsF=kind==="spring"?tcpCoil(base,s):base,
    pts=proj?ptsF.map(function(q,i){return proj(q,i/Math.max(1,ptsF.length-1))}):ptsF,d=tcpPathD(pts),w=lw||(TAP_DECL.line_pt[kind]||3)*s,hw=w+2*TAP_DECL.halo_pt*s;
  /* not an icon: the line's own drawing (Unity: WorldLineView's LineRenderer, its two bands) */
  var mk="",g0="",g1="";if(holes&&holes.length){var id="wpm"+(++WP_MASK_N),f=function(v){return v.toFixed(1)};
    mk='<defs><clipPath id="'+id+'"><path clip-rule="evenodd" d="M-4000 -4000H4000V4000H-4000Z'+holes.map(function(o){return o.r?"M"+f(o.c[0]-o.r)+" "+f(o.c[1])+"a"+f(o.r)+" "+f(o.r)+" 0 1 0 "+f(2*o.r)+" 0a"+f(o.r)+" "+f(o.r)+" 0 1 0 "+f(-2*o.r)+" 0Z":
      "M"+o.pts.map(function(q){return f(q[0])+" "+f(q[1])}).join("L")+"Z"}).join("")+'"/></clipPath></defs>';g0='<g clip-path="url(#'+id+')">';g1="</g>"}
  return'<svg class="tap-line tcp-line tcp-line--'+kind+'" aria-hidden="true">'+mk+g0+
    '<path class="tap-line__halo tcp-line__halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tap-line__ink tcp-line__core" d="'+d+'" pathLength="1" style="stroke-width:'+w.toFixed(1)+'px"/>'+
    (kind==="post"||kind==="rod"?'<path class="tcp-line__shine" d="'+d+'" stroke-width="'+(w*0.35).toFixed(1)+'"/>':"")+g1+'</svg>'}
/* round WC-L1 (WP-59): the line passes behind its own place: the regions it shows (the marker stands inside them), else its marker (a disc
   of the touch target's size), as holes in the line's layer coordinates (map: a wall point -> the layer's px; default the screen's) */
function wpLineHoles(p,map){if(!p)return[];map=map||function(x,y){return worldToScreen(x,y)};var out=[];
  if(placePresence(p)!=="point")p.world.shapes.forEach(function(sh){var g=wallShape(sh,D.wall.plane.pxcm);if(g.pts.length>2)out.push({pts:g.pts.map(function(q){var v=map(q[0],q[1]);return[v.x,v.y]})})});
  if(!out.length){var a=map(p.pos.x,p.pos.y);out.push({c:[a.x,a.y],r:(parseFloat(themeVar("--ts-touch-target"))||44)/2})}return out}
// The line's points (On tap's ties meet it)
function tcpLinePts(A,E,plan,s){return tcpPath(A,E,plan.line,s)}
/* the one line layer, one per client (id: "cw" the tablet, "tap" On tap), just over the wall's canvas (#world: the painted wall and its
   Wall Life stay under it), under a standing model's canvas and the panel; its own marker and regions are cut out of it (wpLineHoles), so
   the line is seen only between them (Unity: WorldLineView sorted behind the marker, the model and the panel) */
/* fx: the layer's motion classes (" wp-lines--enter": the line draws from its marker; " fx-calm", " fx-reduced", " fx-still") */
function wpLineLayer(id,fx){var el=ph.querySelector('.wp-lines[data-wl="'+id+'"]');if(el&&fx!=null)el.className="wp-lines"+fx;if(!el){el=document.createElement("div");el.className="wp-lines"+(fx||"");el.dataset.wl=id;var w=document.getElementById("world");ph.insertBefore(el,w&&w.parentNode===ph?w.nextSibling:ph.firstChild)}return el}
/* ms: it fades out in that time (the client's exit), out of the way of a new line under the same id */
function wpLineClear(id,ms){var el=ph.querySelector('.wp-lines[data-wl="'+id+'"]');if(!el)return;if(!ms){el.remove();return}
  el.dataset.wl=id+"-gone";el.classList.remove("wp-lines--enter");el.classList.add("wp-lines--gone");setTimeout(function(){el.remove()},ms+30)}

/* round V2c: the one band clamp (On tap and the tablet): wpFit, a box's move into a band (centred when bigger); */
/* a flat-frame box kept inside the screen's band as the phone holds it: from the front the band itself; turned, its seen box (its corners
   through the pose) is moved into the band and the move taken back onto the wall's plane, a few times (the seen size changes with the
   place). wall false: the pose leaves no room on the wall's plane (a corner behind the phone), the float then faces the phone */
function wpFit(sb,bd){var dx=0,dy=0;if(sb.w>bd.x1-bd.x0)dx=(bd.x0+bd.x1)/2-(sb.x+sb.w/2);else if(sb.x<bd.x0)dx=bd.x0-sb.x;else if(sb.x+sb.w>bd.x1)dx=bd.x1-sb.x-sb.w;
    if(sb.h>bd.y1-bd.y0)dy=(bd.y0+bd.y1)/2-(sb.y+sb.h/2);else if(sb.y<bd.y0)dy=bd.y0-sb.y;else if(sb.y+sb.h>bd.y1)dy=bd.y1-sb.y-sb.h;return{dx:dx,dy:dy}}
function wpClampBand(b){var bd=worldBand(),fit=function(sb){return wpFit(sb,bd)};
  if(camFlat()){var c0=lbClamp(b,bd);return{b:{x:c0.x,y:c0.y,w:b.w,h:b.h},wall:true,moved:Math.abs(c0.x-b.x)+Math.abs(c0.y-b.y)>0.5}}
  var cur={x:b.x,y:b.y,w:b.w,h:b.h},moved=false;
  for(var it=0;it<6;it++){var sb=wpSeenBox(cur);if(!sb)return{b:cur,wall:false,moved:true};var mv=fit(sb);if(Math.abs(mv.dx)<0.5&&Math.abs(mv.dy)<0.5)return{b:cur,wall:true,moved:moved};
    var c=camProject(cur.x+cur.w/2,cur.y+cur.h/2,0),u=camUnproject(c.x+mv.dx,c.y+mv.dy);moved=true;cur={x:u.x-cur.w/2,y:u.y-cur.h/2,w:cur.w,h:cur.h}}
  var last=wpSeenBox(cur);return{b:cur,wall:!!last&&Math.abs(fit(last).dx)<2&&Math.abs(fit(last).dy)<2,moved:true}}
/* a flat-frame box seen on the screen, null when a corner is behind the phone */
function wpSeenBox(b,keep){var c=[[b.x,b.y],[b.x+b.w,b.y],[b.x,b.y+b.h],[b.x+b.w,b.y+b.h]].map(function(v){return camProject(v[0],v[1],0)});if(!keep&&c.some(function(v){return v.behind}))return null;
  var xs=c.map(function(v){return v.x}),ys=c.map(function(v){return v.y});return{x:Math.min.apply(null,xs),y:Math.min.apply(null,ys),w:Math.max.apply(null,xs)-Math.min.apply(null,xs),h:Math.max.apply(null,ys)-Math.min.apply(null,ys)}}
/* ----- the line to the anchor: the card on the wall's line (the Line class: cm on the real wall, at least its min px), the style's skin (world/wall-panel.css) ----- */
function wpLineWidth(){var z=worldClassOf("cardline").size,g=camGeom(),px=(+z.cm||0)*modelWallCm()*g.dw/D.wall.plane.w;return Math.max(+z.min||1,Math.min(6,px))}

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
/* D8 (round WC-L2): one panel per place. On tap opening where the tablet stands swaps the content in the same container (its side kept);
   the tablet opening where On tap stands does the same; a panel opening on another place closes the open one (the ladder holds one open
   panel, WP-48). Unity: WallPanelHost, one container per place */
on("tap.opened",function(id){if(!ui.cw)return;var sd=ui.cw.place===id?ui.cw.side:null;cwOff();if(sd&&ui.tap){ui.tap.side=sd;ui.tap.hold=true;ui.tap.keep=null;tapPaint()}});
on("cw.shown",function(id){if(!ui.tap)return;var sd=ui.tap.id===id?ui.tap.side:null;tapClose(true);if(sd&&ui.cw){ui.cw.side=sd;ui.cw.hold=true;renderPhone(false)}});
