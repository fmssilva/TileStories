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
  var mv=wpFit(b,{x0:x0,x1:x1,y0:bd.y0,y1:bd.y1});b.x+=mv.dx;b.y+=mv.dy;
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
/* ----- the one line (round V2c: On tap's and the tablet's, Unity WorldLineView): its path from the marker's ring to the joint, routed round the model (or straight through it, x-rayed) ----- */
// Does the segment a-b cross the box (sampled)
function tcpCrosses(a,b,m){for(var i=1;i<24;i++){var x=a.x+(b.x-a.x)*i/24,y=a.y+(b.y-a.y)*i/24;if(x>m.x&&x<m.x+m.w&&y>m.y&&y<m.y+m.h)return true}return false}
// The base points from A (the marker) to E (the joint): around the model on the free side, or direct
function tcpRoute(A,E,kind,route,m,s){var direct=route==="direct"||!m||!tcpCrosses(A,E,m);
  if(direct){if(kind==="string"||kind==="pencil")return tcpBez([A,{x:A.x+(E.x-A.x)*.2+22*s,y:A.y+(E.y-A.y)*.35},{x:E.x-18*s,y:E.y+(A.y-E.y)*.3},E],18);return[A,E]}
  var side=E.x>=m.x+m.w/2?1:-1,cx=side>0?m.x+m.w+20*s:m.x-20*s;
  if(kind==="string"||kind==="pencil"||kind==="spring")return tcpBez([A,{x:cx+side*60*s,y:A.y+6*s},{x:cx+side*24*s,y:E.y+80*s},E],24);
  var r=TAP_DECL.elbow_pt*s,dy=E.y<A.y?-1:1,out=[A,{x:cx-side*r,y:A.y}];for(var i=1;i<=4;i++){var t=i/4*Math.PI/2;out.push({x:cx-side*r*Math.cos(t),y:A.y+dy*r*Math.sin(t)})}
  out.push({x:cx,y:E.y-dy*r});for(i=1;i<=4;i++){t=i/4*Math.PI/2;out.push({x:cx+(E.x-cx>=0?1:-1)*r*(1-Math.cos(t)),y:E.y-dy*r*(1-Math.sin(t))})}if(Math.abs(E.x-cx)>r+1)out.push(E);return out}
function tcpBez(P,n){var o=[];for(var i=0;i<=n;i++){var t=i/n,u=1-t;o.push({x:u*u*u*P[0].x+3*u*u*t*P[1].x+3*u*t*t*P[2].x+t*t*t*P[3].x,y:u*u*u*P[0].y+3*u*u*t*P[1].y+3*u*t*t*P[2].y+t*t*t*P[3].y})}return o}
// The spring's coil along the base points
function tcpCoil(pts,s){var out=[],tot=0,L=[];for(var i=1;i<pts.length;i++){L.push(Math.hypot(pts[i].x-pts[i-1].x,pts[i].y-pts[i-1].y));tot+=L[i-1]}
  var per=11*s,amp=5*s,acc=0;for(i=0;i<pts.length-1;i++){var a=pts[i],b=pts[i+1],l=L[i]||0.001,n=Math.max(1,Math.round(l/(2*s))),tx=(b.x-a.x)/l,ty=(b.y-a.y)/l;
    for(var k=0;k<n;k++){var f=k/n,ss=acc+l*f,ph=ss/per*2*Math.PI,env=Math.min(1,ss/(14*s),(tot-ss)/(14*s));out.push({x:a.x+(b.x-a.x)*f-ty*amp*Math.sin(ph)*env,y:a.y+(b.y-a.y)*f+tx*amp*Math.sin(ph)*env})}acc+=l}
  out.push(pts[pts.length-1]);return out}
function tcpPathD(pts){return"M"+pts.map(function(q){return q.x.toFixed(1)+" "+q.y.toFixed(1)}).join(" L")}
// The line as an SVG in its layer's px: halo, core (drawn from the marker as it enters), the x-ray dashes where it passes behind the
// model, the anchor ring (24 pt; 54 round a shown marker; a 6 pt dot inside when the marker is small or hidden) and the joint's dot
// proj (the Lift part): each point and its share along the line (0 at the marker, 1 at the panel) to the screen: the line rises off the
// wall to the lifted panel (camProject with its z), drawn on the screen's layer
function wpLineSvg(A,E,plan,m,s,proj,lw){var kind=plan.line;if(kind==="none"||!E)return"";var R=(plan.marker==="show"?TAP_DECL.ring_show_pt:TAP_DECL.ring_pt)/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;
  var A0={x:A.x+dx/len*R,y:A.y+dy/len*R},base=tcpRoute(A0,E,kind,plan.route,m,s),ptsF=kind==="spring"?tcpCoil(base,s):base,pts=proj?ptsF.map(function(q,i){return proj(q,i/Math.max(1,ptsF.length-1))}):ptsF,d=tcpPathD(pts),w=lw||(TAP_DECL.line_pt[kind]||3)*s,hw=w+2*TAP_DECL.halo_pt*s,xr="";
  if(m&&plan.route==="direct"){var segs=[],cur=null;ptsF.forEach(function(q,i){var inn=q.x>m.x&&q.x<m.x+m.w&&q.y>m.y&&q.y<m.y+m.h,o=pts[i];if(inn){if(!cur){cur=[o];segs.push(cur)}else cur.push(o)}else cur=null});
    segs.forEach(function(sg){if(sg.length>1)xr+='<path class="tcp-line__xray" d="'+tcpPathD(sg)+'" stroke-width="'+Math.max(1.5,w-0.5).toFixed(1)+'" stroke-dasharray="'+(TAP_DECL.xray_dash_pt*s).toFixed(1)+'"/>'})}
  if(proj){A=proj(A,0);E=proj(E,1)}
  /* not an icon: the line's own drawing (Unity: OnTapLine's LineRenderer, its three bands and the x-ray pass) */
  return'<svg class="tap-line tcp-line tcp-line--'+kind+(m&&plan.route==="direct"?" tcp-line--xray":"")+'" aria-hidden="true">'+
    '<path class="tap-line__halo tcp-line__halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tap-line__ink tcp-line__core" d="'+d+'" pathLength="1" style="stroke-width:'+w.toFixed(1)+'px"/>'+
    (kind==="post"||kind==="rod"?'<path class="tcp-line__shine" d="'+d+'" stroke-width="'+(w*0.35).toFixed(1)+'"/>':"")+xr+
    '<circle class="tcp-ring__halo" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+((2.5+2*TAP_DECL.halo_pt)*s).toFixed(1)+'px"/><circle class="tcp-ring" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+R.toFixed(1)+'" style="stroke-width:'+(2.5*s).toFixed(1)+'px"/>'+(plan.marker==="show"?"":'<circle class="tcp-ring__dot" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="'+(TAP_DECL.ring_dot_pt/2*s).toFixed(1)+'"/>')+
    '<circle class="tcp-joint" cx="'+E.x.toFixed(1)+'" cy="'+E.y.toFixed(1)+'" r="'+(TAP_DECL.joint_pt/2*s).toFixed(1)+'"/></svg>'}
// A box made of the line's points (the x-ray test, the route check of test15n)
function tcpLinePts(A,E,plan,m,s){var R=(plan.marker==="show"?TAP_DECL.ring_show_pt:TAP_DECL.ring_pt)/2*s,dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy)||1;return tcpRoute({x:A.x+dx/len*R,y:A.y+dy/len*R},E,plan.line,plan.route,m,s)}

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
