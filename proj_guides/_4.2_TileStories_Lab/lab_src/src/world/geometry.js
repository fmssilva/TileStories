/* The wall's geometry (merge P4.1, from the frozen World Lab's 04_geometry.js and 05_render_regions.js): pure, no DOM but Path2D, so
   tests/test11w runs it in Node. A shape is {type: polygon | path | points, knots: [{x, y, corner, radius}], default_corner}, in wall
   units (D.wall.plane: the reference photo's px, pxcm of them a centimetre). Unity: each shape a SplineContainer child of its POI (sharp =
   tangent Linear, smooth = Auto, rounded = a radius per knot, SplineData<float>); the drawing a world mesh or line renderer. */

/* a knot's corner: a path's two ends are always sharp */
function wallCorner(sh,i){var n=sh.knots.length;if(sh.type==="path"&&(i===0||i===n-1))return"sharp";return sh.knots[i].corner||sh.default_corner}
/* a shape's outline as points: knots -> cubic segments (sharp, smooth: a tangent of a sixth of its neighbours' span, rounded: a quadratic
   arc of the knot's radius in cm); seg = each knot's index into pts; mids = each segment's middle (the Editor's + handles) */
function wallShape(sh,pxcm){var Kn=sh.knots,n=Kn.length;
  if(sh.type==="points"||n<2)return{pts:Kn.map(function(p){return[p.x,p.y]}),closed:false,seg:[],mids:[]};
  var closed=sh.type==="polygon"&&n>=3;
  var info=Kn.map(function(p,i){var c=wallCorner(sh,i),hasP=closed||i>0,hasN=closed||i<n-1,pr=hasP?Kn[(i-1+n)%n]:p,nx=hasN?Kn[(i+1)%n]:p;
    if(c==="smooth")return{inP:[p.x,p.y],outP:[p.x,p.y],t:[(nx.x-pr.x)/6,(nx.y-pr.y)/6]};
    if(c==="rounded"&&hasP&&hasN){var d1=Math.hypot(pr.x-p.x,pr.y-p.y)||1,d2=Math.hypot(nx.x-p.x,nx.y-p.y)||1,r=Math.min((p.radius||0)*pxcm,d1/2,d2/2);
      return{inP:[p.x+(pr.x-p.x)/d1*r,p.y+(pr.y-p.y)/d1*r],outP:[p.x+(nx.x-p.x)/d2*r,p.y+(nx.y-p.y)/d2*r],t:[0,0],ctrl:[p.x,p.y]}}
    return{inP:[p.x,p.y],outP:[p.x,p.y],t:[0,0]}});
  var pts=[info[0].outP],seg=[],mids=[],segs=closed?n:n-1;
  for(var i=0;i<segs;i++){seg.push(pts.length-1);var a=info[i],b=info[(i+1)%n],p0=a.outP,p1=[p0[0]+a.t[0],p0[1]+a.t[1]],p2=[b.inP[0]-b.t[0],b.inP[1]-b.t[1]],p3=b.inP;
    for(var j=1;j<=16;j++){var u=j/16,v=1-u,q=[v*v*v*p0[0]+3*v*v*u*p1[0]+3*v*u*u*p2[0]+u*u*u*p3[0],v*v*v*p0[1]+3*v*v*u*p1[1]+3*v*u*u*p2[1]+u*u*u*p3[1]];pts.push(q);if(j===8)mids.push({seg:i,p:q})}
    if(b.ctrl&&(closed||i+1<n-1))for(var k=1;k<=10;k++){var w=k/10,z=1-w;pts.push([z*z*b.inP[0]+2*z*w*b.ctrl[0]+w*w*b.outP[0],z*z*b.inP[1]+2*z*w*b.ctrl[1]+w*w*b.outP[1]])}}
  seg.push(pts.length-1);return{pts:pts,closed:closed,seg:seg,mids:mids}}
/* a polyline's length */
function wallLen(P){var L=0;for(var i=1;i<P.length;i++)L+=Math.hypot(P[i][0]-P[i-1][0],P[i][1]-P[i-1][1]);return L}
function wallArea(P){var a=0;for(var i=0;i<P.length;i++){var p=P[i],q=P[(i+1)%P.length];a+=p[0]*q[1]-q[0]*p[1]}return a/2}
/* the outline moved d outwards (a closed shape: outside whatever its winding; a path: to its left), mitred, the mitre capped */
function wallOffset(P,d,closed){var n=P.length;if(n<2||!d)return P;var s=closed?(wallArea(P)>0?-1:1):1,out=[];
  var far=function(i,step){for(var j=1;j<n;j++){var k=closed?(i+step*j+n*4)%n:i+step*j;if(k<0||k>=n)return null;if(Math.hypot(P[k][0]-P[i][0],P[k][1]-P[i][1])>1e-6)return P[k]}return null};
  var nr=function(u,v){var dx=v[0]-u[0],dy=v[1]-u[1],L=Math.hypot(dx,dy)||1;return[-dy/L,dx/L]};
  for(var i=0;i<n;i++){var a=far(i,-1),b=far(i,1),p=P[i],n1=a?nr(a,p):null,n2=b?nr(p,b):null,m=n1&&n2?[n1[0]+n2[0],n1[1]+n2[1]]:(n1||n2||[0,0]),L=Math.hypot(m[0],m[1])||1;
    m=[m[0]/L,m[1]/L];var k=n1&&n2?1/Math.max(0.35,m[0]*n1[0]+m[1]*n1[1]):1;out.push([p[0]+m[0]*d*s*k,p[1]+m[1]*d*s*k])}
  return out}
/* the first f (0..1) of the part between indices a and b: a line drawing itself on */
function wallSlice(P,a,b,f){var sub=P.slice(a,b+1);if(f>=1)return sub;if(f<=0||sub.length<2)return[];var goal=wallLen(sub)*f,out=[sub[0]],acc=0;
  for(var i=1;i<sub.length;i++){var L=Math.hypot(sub[i][0]-sub[i-1][0],sub[i][1]-sub[i-1][1]);
    if(acc+L>=goal){var u=(goal-acc)/(L||1);out.push([sub[i-1][0]+(sub[i][0]-sub[i-1][0])*u,sub[i-1][1]+(sub[i][1]-sub[i-1][1])*u]);return out}acc+=L;out.push(sub[i])}
  return out}
/* the part of a polyline between two lengths (a comet's tail) */
function wallWindow(P,from,to){var out=[],acc=0,cl=function(v){return Math.max(0,Math.min(1,v))};
  for(var i=1;i<P.length;i++){var a=P[i-1],b=P[i],L=Math.hypot(b[0]-a[0],b[1]-a[1]),s=acc,e=acc+L;acc=e;if(e<from||s>to||L===0)continue;
    var u0=cl((from-s)/L),u1=cl((to-s)/L);if(!out.length)out.push([a[0]+(b[0]-a[0])*u0,a[1]+(b[1]-a[1])*u0]);out.push([a[0]+(b[0]-a[0])*u1,a[1]+(b[1]-a[1])*u1])}
  return out}
/* the point and the tangent at length s along a polyline */
function wallPointAt(P,s){var acc=0;for(var i=1;i<P.length;i++){var a=P[i-1],b=P[i],L=Math.hypot(b[0]-a[0],b[1]-a[1]);
    if(acc+L>=s&&L>0){var u=(s-acc)/L;return{x:a[0]+(b[0]-a[0])*u,y:a[1]+(b[1]-a[1])*u,tx:(b[0]-a[0])/L,ty:(b[1]-a[1])/L}}acc+=L}
  var a2=P[P.length-2]||P[0],b2=P[P.length-1],L2=Math.hypot(b2[0]-a2[0],b2[1]-a2[1])||1;return{x:b2[0],y:b2[1],tx:(b2[0]-a2[0])/L2,ty:(b2[1]-a2[1])/L2}}
function wallPath(P,close){var p=new Path2D();if(!P.length)return p;p.moveTo(P[0][0],P[0][1]);for(var i=1;i<P.length;i++)p.lineTo(P[i][0],P[i][1]);if(close)p.closePath();return p}
function wallBox(P){var xs=P.map(function(p){return p[0]}),ys=P.map(function(p){return p[1]});return{x0:Math.min.apply(null,xs),x1:Math.max.apply(null,xs),y0:Math.min.apply(null,ys),y1:Math.max.apply(null,ys)}}
/* corner smoothing that shows: the collinear samples dropped, then each real corner rounded with an arc of s x 6 cm, never more than
   45 % of the shorter neighbouring edge (an imprecise hand-drawn outline reads as a clean, rounded one) */
function wallSimplify(P,closed,tol){tol=tol||0.35;if(P.length<3)return P;var out=[],n=P.length;
  for(var i=0;i<n;i++){if(!closed&&(i===0||i===n-1)){out.push(P[i]);continue}var a=P[(i-1+n)%n],b=P[i],c=P[(i+1)%n],cr=Math.abs((b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0]))/(Math.hypot(c[0]-a[0],c[1]-a[1])||1);if(cr>tol)out.push(b)}
  return out.length>=(closed?3:2)?out:P}
function wallRound(P,closed,s,pxcm){if(!s||P.length<3)return P;var Q=wallSimplify(P,closed),n=Q.length,Rmax=s*6*pxcm,out=[];
  for(var i=0;i<n;i++){if(!closed&&(i===0||i===n-1)){out.push(Q[i]);continue}var a=Q[(i-1+n)%n],b=Q[i],c=Q[(i+1)%n],la=Math.hypot(a[0]-b[0],a[1]-b[1]),lc=Math.hypot(c[0]-b[0],c[1]-b[1]),d=Math.min(Rmax,0.45*Math.min(la,lc));
    if(d<0.2){out.push(b);continue}var p0=[b[0]+(a[0]-b[0])/la*d,b[1]+(a[1]-b[1])/la*d],p2=[b[0]+(c[0]-b[0])/lc*d,b[1]+(c[1]-b[1])/lc*d];
    for(var k=0;k<=8;k++){var t=k/8,u=1-t;out.push([u*u*p0[0]+2*u*t*b[0]+t*t*p2[0],u*u*p0[1]+2*u*t*b[1]+t*t*p2[1]])}}
  return out}
/* is a point inside a closed polyline (even-odd): a tap on a region */
function wallInside(P,x,y){var c=false;for(var i=0,j=P.length-1;i<P.length;j=i++){var a=P[i],b=P[j];if((a[1]>y)!==(b[1]>y)&&x<(b[0]-a[0])*(y-a[1])/(b[1]-a[1]||1e-9)+a[0])c=!c}return c}
