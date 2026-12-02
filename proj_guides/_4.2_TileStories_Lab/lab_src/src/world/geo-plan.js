/* The wall in the world (round B2, calls 178, 184; study _4.10 §5.1, §5.3, §5.6, P10.M1): pure, Node-testable (tests/test14h runs this file
   as the page runs it; tools/effects_check.js runs geoProblems in the build). The one home of the wall's georeference and of the API
   every later reader uses (B3's beats carry a Where; the map's "you are here", the arrow and Today's city screen; the games' "where is it
   today?"):
   - the data, D.wall.geo (Places › 3.1 › Tracking › Georeference, one record with the Immersal map's id): the wall's site (its spot and
     facing: the museum), the river axis the painter's eye slid along (shore), the ground's height inland (terrain, a demo profile until
     the DGT LiDAR), the control points (a wall point marked twice: on the wall and on today's map, each Confirmed or Off), the strip camera's
     sections, the warp's stiffness, and the fit (passive, written by geoFit);
   - the fit (geoFit), in three stages: (1) along the river: each point's distance along the axis (s) to wall x, one straight line per
     section joined at the sections' ends (a continuous piecewise line: the 22 m panel's scale changes from stretch to stretch), weighted
     least squares, never running backwards (geoAlongFit); (2) across, the strip camera: at each s an eye on the river, offshore and high,
     looking inland: y = yh + f · (h − z) / (d + off) for a point d metres inland at height z; its four numbers fitted per section
     (variable projection: yh and f in closed form, h and off by a simplex), blended between sections so the eye glides; (3) what is left,
     a thin-plate spline on the wall (lambda keeps a doubtful point from folding it), and the fold check (the warp's Jacobian changing
     sign, named by the two points that disagree);
   - the two directions: geoToWall(lat, lon, z) (today's city on the wall: every layer, every spot) and wallToGeo(x, y) (a painted spot on
     today's map: the warp inverted, the eye's ray met with the ground);
   - the fit shown, never hidden (geoWords): "Median 38 m · 90 % under 95 m · worst: …", each point's error in metres and in tiles;
   - the bake (geoBake): today's streets and shore (the OSM fixture, world/geo-osm-lab.js) and each place's spot today projected once
     into the wall's units, into the media records geo_streets, geo_shore, geo_spots (core/media.js) with their sources and credit; a new
     fit bakes again (geoRebake); Google is never an input (geoBakeSource refuses it; the build checks every map record);
   - distances and bearings from the wall's site (geoDistance, geoBearing, geoWalkMin): a visitor never reads coordinates;
   - (80 → 100 % · The map, part 3) the Editor's half-automatic registration, pure: snapping a spot picked on the map to a building's
     corner or a street's line (geoSnap), Wikidata's proposals by a place's or a point's name (geoWdProposals), and the point proposer
     (geoPointProposals: the painting's two ends and its river line every quarter, each paired with today's shore). The Editor's tools that
     use them: world/geo-pick.js.
   The Lab's numbers are demo (call 178 c, Q8): the Lab photo's real section (the riverfront round the Igreja de São Paulo, Santos to the
   Corpo Santo, about 950 m of river on 1.68 m of tiles), 11 control points on real features of that section, marked demo.
   Unity PROPOSED: WallGeoreference (the data, a ScriptableObject beside WallConfigData), GeoWarp (plain C#: Fit, GeoToWall, WallToGeo,
   Problems; EditMode-tested from this file's cases), StripCameraProjection (the same y as a Shader Graph custom function), GeoBake (the
   Editor's bake into MapLayerAsset). */

/* ----- the fixed rules (code; Unity GeoRules) -----
   R: the Earth's radius (m); tile_cm: the panel's tile; min_points: a fit needs this many confirmed points; lambda_max: the warp's
   stiffest; grid: the fold check's samples across the wall; worst_m: a point this far off is a problem to check; y_scale_max: inland, a
   wall unit counts at most this many times the river's scale in an error; honest_step: the honesty
   line's rounding (m); walk: a visitor's pace (m/s) and the streets' detour; refuse: a bake never reads these sources (Google's terms,
   _4.10 §3.3); credit: what a layer from each source shows while it shows */
/* (80 → 100 % · The map, part 3) snap_px: a pick snaps to a corner or a street this many screen pixels away (Alt: none); wd_km: a
   Wikidata item of the same name counts as this place only this near it; dup_m: a proposal this near an existing point is that point;
   quarters: the river line's proposals along the wall; dup_wall: a proposed wall spot this near an existing mark is that mark */
var GEO_PROPOSE={snap_px:12,wd_km:1,dup_m:30,quarters:[0.25,0.5,0.75],dup_wall:25,weight_river:0.5};
var GEO_RULES={R:6371000,tile_cm:14.1,min_points:4,grid:[40,28],worst_m:250,y_scale_max:6,honest_step:5,walk:{ms:1.3,detour:1.3},refuse:["google"],
  credit:{osm:T("© OpenStreetMap contributors","© contribuidores do OpenStreetMap"),wikidata:T("Wikidata (CC0)","Wikidata (CC0)"),dgt:T("Heights: DGT, CC BY 4.0","Alturas: DGT, CC BY 4.0")}};
/* the wall's georeference (Places › 3.1 › Tracking › Georeference; Unity WallGeoreference). demo: the Lab's numbers are a demo */
D.wall.geo={demo:true,refused:[],
  /* the Immersal map this record belongs to (Unity; its pose is in the wall's frame) and whether that map is geo-aligned (then the site
     comes from it) */
  map_id:"",aligned:false,
  /* the wall's own spot and facing (the museum: the Museu Nacional do Azulejo at Madre de Deus); verified on site (until then no arrow) */
  site:{lat:38.7249,lon:-9.1135,facing_deg:205,verified:false,name:T("Museu Nacional do Azulejo, Madre de Deus","Museu Nacional do Azulejo, Madre de Deus")},
  /* the river axis the painter's eye slid along: today's shore, simplified to 90 m (the OSM coastline, world/geo-osm-lab.js), west to east */
  shore:[[38.70242,-9.16191],[38.70569,-9.14928],[38.70474,-9.14588],[38.70634,-9.13815]],
  /* the ground's height inland of the axis ([d m, z m]; demo: the slope from the river to the Bairro Alto, until the DGT LiDAR) */
  terrain:[[-400,0],[0,2],[150,4],[300,6],[450,22],[600,45],[750,66],[900,80],[1200,92],[2000,100]],
  /* the control points: a spot of the painting marked on the wall (x, y: the plane's units) and on today's map (lat, lon, its height z:
     its ground plus what the painter drew, a tower's top or a door), its source, Confirmed or Off, its weight */
  points:[
    {id:"cp_saopaulo",what:T("The door of São Paulo","A porta de São Paulo"),wall:{x:529.8,y:342.5},at:{lat:38.70796,lon:-9.14547,z_m:13},from:"osm:way/95417232",wikidata:"Q30939114",state:"confirmed",weight:1,demo:true},
    {id:"cp_chagas",what:T("The Chagas church","A igreja das Chagas"),wall:{x:557.2,y:285.8},at:{lat:38.70898,lon:-9.14508,z_m:35},from:"osm:way/96359443",wikidata:"",state:"confirmed",weight:1,demo:true},
    {id:"cp_catarina_view",what:T("The Santa Catarina lookout","O miradouro de Santa Catarina"),wall:{x:383.6,y:305.3},at:{lat:38.70945,lon:-9.14772,z_m:24},from:"osm:node/11265825736",wikidata:"",state:"confirmed",weight:1,demo:true},
    {id:"cp_catarina",what:T("The Santa Catarina church tower","A torre da igreja de Santa Catarina"),wall:{x:352.8,y:151.9},at:{lat:38.71144,lon:-9.14832,z_m:84},from:"osm:way/96359440",wikidata:"Q1657860",state:"confirmed",weight:1,demo:true},
    {id:"cp_fieis",what:T("The Fiéis de Deus chapel","A ermida dos Fiéis de Deus"),wall:{x:450.3,y:190.9},at:{lat:38.71177,lon:-9.14651,z_m:74},from:"osm:way/243209836",wikidata:"",state:"confirmed",weight:1,demo:true},
    {id:"cp_jesus",what:T("The Jesus convent","O convento de Jesus"),wall:{x:241.4,y:149.2},at:{lat:38.71279,lon:-9.15042,z_m:92},from:"osm:relation/3280489",wikidata:"Q61929567",state:"confirmed",weight:1,demo:true},
    {id:"cp_cardais",what:T("The Cardais convent","O convento dos Cardais"),wall:{x:363.4,y:142.2},at:{lat:38.71476,lon:-9.14803,z_m:98},from:"osm:relation/3274053",wikidata:"Q17117436",state:"confirmed",weight:1,demo:true},
    {id:"cp_alcantara",what:T("The São Pedro de Alcântara convent","O convento de São Pedro de Alcântara"),wall:{x:504.5,y:139.7},at:{lat:38.71501,lon:-9.14537,z_m:105},from:"osm:relation/19385651",wikidata:"Q62884696",state:"confirmed",weight:1,demo:true},
    {id:"cp_condebarao",what:T("The Conde Barão square","O largo do Conde Barão"),wall:{x:168.6,y:334.9},at:{lat:38.70869,lon:-9.15163,z_m:16},from:"osm:way/146283099",wikidata:"",state:"confirmed",weight:1,demo:true},
    {id:"cp_dluis",what:T("The Dom Luís I square","A praça Dom Luís I"),wall:{x:444.7,y:373},at:{lat:38.70754,lon:-9.1468,z_m:6},from:"osm:way/40444534",wikidata:"",state:"confirmed",weight:1,demo:true},
    {id:"cp_damasio",what:T("The Vitorino Damásio square, Santos","O largo Vitorino Damásio, Santos"),wall:{x:73.1,y:355},at:{lat:38.70767,lon:-9.15327,z_m:9},from:"osm:way/23637042",wikidata:"",state:"confirmed",weight:1,demo:true}],
  /* the strip camera's sections along the wall (x0-x1, the plane's units): the Lab's 1.68 m is one; the 22 m panel has one a stretch */
  camera:{sections:[{x0:0,x1:640}]},
  /* the warp: a thin-plate spline, its stiffness (0: through every point; more lets a doubtful point keep some error) */
  warp:{kind:"tps",lambda:0.002},
  /* the fit (passive: geoFit writes it; nothing edits it) */
  fit:null};

/* ----- the local frame: metres east (e) and north (n) of the axis's middle (an equirectangular frame: a section is a few km) ----- */
function geoOrigin(g){var SS=g.shore,la=0,lo=0;SS.forEach(function(p){la+=p[0];lo+=p[1]});return{lat:la/SS.length,lon:lo/SS.length}}
function geoLocal(g,lat,lon){var o=geoOrigin(g),k=GEO_RULES.R*Math.PI/180;return[(lon-o.lon)*Math.cos(o.lat*Math.PI/180)*k,(lat-o.lat)*k]}
function geoLatLon(g,e,n){var o=geoOrigin(g),k=GEO_RULES.R*Math.PI/180;return{lat:o.lat+n/k,lon:o.lon+e/(k*Math.cos(o.lat*Math.PI/180))}}
/* the river axis's segments, each with its normal (inland: left of west → east) and the normals blended at its ends */
function geoAxis(g){var P=g.shore.map(function(p){return geoLocal(g,p[0],p[1])}),out=[],acc=0;
  for(var i=0;i<P.length-1;i++){var A=P[i],B=P[i+1],dx=B[0]-A[0],dy=B[1]-A[1],L=Math.hypot(dx,dy);out.push({A:A,AB:[dx,dy],L:L,n:[-dy/L,dx/L],s0:acc});acc+=L}
  var vn=function(i){if(i<=0)return out[0].n;if(i>=out.length)return out[out.length-1].n;var a=out[i-1].n,b=out[i].n,x=a[0]+b[0],y=a[1]+b[1],m=Math.hypot(x,y);return[x/m,y/m]};
  out.forEach(function(sg,i){sg.NA=i===0?sg.n:vn(i);sg.NB=i===out.length-1?sg.n:vn(i+1)});return out}
/* a point's place along (s) and across (d, inland +) the axis: the curvilinear coordinates of the blended normals, so a point far
   inland never snaps to a corner. -> {s, d} */
function geoSD(g,lat,lon){var q=geoLocal(g,lat,lon),ax=geoAxis(g),best=null,cr=function(u,v){return u[0]*v[1]-u[1]*v[0]};
  ax.forEach(function(sg,i){var Q=[q[0]-sg.A[0],q[1]-sg.A[1]],dN=[sg.NB[0]-sg.NA[0],sg.NB[1]-sg.NA[1]],c0=cr(Q,sg.NA),c1=cr(Q,dN)-cr(sg.AB,sg.NA),c2=-cr(sg.AB,dN),ts=[];
    if(Math.abs(c2)<1e-12){if(Math.abs(c1)>1e-12)ts=[-c0/c1]}else{var D0=c1*c1-4*c2*c0;if(D0>=0)ts=[(-c1+Math.sqrt(D0))/(2*c2),(-c1-Math.sqrt(D0))/(2*c2)]}
    ts.forEach(function(t){var lo=i===0?-1e9:-1e-9,hi=i===ax.length-1?1e9:1+1e-9;if(t<lo||t>hi)return;var fx=sg.A[0]+t*sg.AB[0],fy=sg.A[1]+t*sg.AB[1],N=[sg.NA[0]+t*dN[0],sg.NA[1]+t*dN[1]],m=Math.hypot(N[0],N[1]),
      d=((q[0]-fx)*N[0]+(q[1]-fy)*N[1])/m;if(!best||Math.abs(d)<Math.abs(best.d))best={s:sg.s0+t*sg.L,d:d}})});return best||{s:0,d:0}}
/* the inverse: the spot s along and d inland -> {lat, lon} */
function geoFromSD(g,s,d){var ax=geoAxis(g),i=0;while(i<ax.length-1&&s>ax[i].s0+ax[i].L)i++;var sg=ax[i],t=(s-sg.s0)/sg.L,N=[sg.NA[0]+t*(sg.NB[0]-sg.NA[0]),sg.NA[1]+t*(sg.NB[1]-sg.NA[1])],m=Math.hypot(N[0],N[1]);
  return geoLatLon(g,sg.A[0]+t*sg.AB[0]+d*N[0]/m,sg.A[1]+t*sg.AB[1]+d*N[1]/m)}
/* the ground's height d metres inland (the terrain profile, linear between its samples) */
function geoTerrain(g,d){var P=g.terrain;if(d<=P[0][0])return P[0][1];for(var i=0;i<P.length-1;i++)if(d<=P[i+1][0])return P[i][1]+(P[i+1][1]-P[i][1])*(d-P[i][0])/(P[i+1][0]-P[i][0]);return P[P.length-1][1]}

/* ----- small linear algebra (the fit's sizes: a dozen points) ----- */
function geoSolve(A,b){var n=b.length,M=A.map(function(r,i){return r.concat([b[i]])});for(var c=0;c<n;c++){var p=c;for(var r=c+1;r<n;r++)if(Math.abs(M[r][c])>Math.abs(M[p][c]))p=r;var t=M[c];M[c]=M[p];M[p]=t;
    if(Math.abs(M[c][c])<1e-14)return null;for(var r2=0;r2<n;r2++){if(r2===c)continue;var k=M[r2][c]/M[c][c];if(!k)continue;for(var x=c;x<=n;x++)M[r2][x]-=k*M[c][x]}}return M.map(function(r,i){return r[n]/r[i]})}
/* a simplex (Nelder-Mead) over a few numbers: f the cost, x0 the start, steps its first size; -> the best x */
function geoSimplex(f,x0,steps,iters){var n=x0.length,SS=[x0.slice()];for(var i=0;i<n;i++){var v=x0.slice();v[i]+=steps[i];SS.push(v)}var F=SS.map(f);
  for(var it=0;it<(iters||400);it++){var o=SS.map(function(_,i){return i}).sort(function(a,b){return F[a]-F[b]});SS=o.map(function(i){return SS[i]});F=o.map(function(i){return F[i]});
    if(Math.abs(F[n]-F[0])<1e-12*(1+Math.abs(F[0]))&&it>40)break;var c=new Array(n).fill(0);for(var j=0;j<n;j++)for(var k=0;k<n;k++)c[k]+=SS[j][k]/n;
    var at=function(t){return c.map(function(v,k){return v+t*(SS[n][k]-v)})},xr=at(-1),fr=f(xr);
    if(fr<F[0]){var xe=at(-2),fe=f(xe);if(fe<fr){SS[n]=xe;F[n]=fe}else{SS[n]=xr;F[n]=fr}}else if(fr<F[n-1]){SS[n]=xr;F[n]=fr}
    else{var xc=at(0.5),fc=f(xc);if(fc<F[n]){SS[n]=xc;F[n]=fc}else for(var j2=1;j2<=n;j2++){SS[j2]=SS[j2].map(function(v,k){return SS[0][k]+0.5*(v-SS[0][k])});F[j2]=f(SS[j2])}}}
  var b=0;F.forEach(function(v,i){if(v<F[b])b=i});return SS[b]}

/* ----- stage 2: the strip camera of one section, fitted to its points (variable projection) -----
   pts [{d, z, y, w}] -> {yh, f, h, off, rms} */
function geoCamFit(pts){var dmin=Math.min.apply(null,pts.map(function(p){return p.d}));
  var lin=function(h,off){var sw=0,sg=0,sy=0,sgg=0,sgy=0;pts.forEach(function(p){var g=(h-p.z)/(p.d+off),w=p.w;sw+=w;sg+=w*g;sy+=w*p.y;sgg+=w*g*g;sgy+=w*g*p.y});
      var det=sw*sgg-sg*sg;if(Math.abs(det)<1e-12)return null;var f=(sw*sgy-sg*sy)/det,yh=(sy-f*sg)/sw,e=0;pts.forEach(function(p){var r=yh+f*(h-p.z)/(p.d+off)-p.y;e+=p.w*r*r});return{yh:yh,f:f,e:e}},
    cost=function(v){var h=v[0],off=v[1];if(off+dmin<10||h<0||h>2000||off>20000)return 1e12;var L=lin(h,off);return L&&L.f>0?L.e:1e12},best=null;
  // a coarse grid first (the camera's height and its distance offshore), then the simplex from the best
  [10,40,80,160,320].forEach(function(h){[100,300,700,1500,3000].forEach(function(off){var c=cost([h,off]);if(!best||c<best.c)best={c:c,x:[h,off]}})});
  var x=geoSimplex(cost,best.x,[best.x[0]*0.3+5,best.x[1]*0.3+50],800);x=geoSimplex(cost,x,[x[0]*0.05+1,x[1]*0.05+5],800);var L=lin(x[0],x[1]),sw=0;pts.forEach(function(p){sw+=p.w});
  return{yh:L.yh,f:L.f,h:x[0],off:x[1],rms:Math.sqrt(L.e/Math.max(1e-9,sw))}}
/* a section's camera at wall x: the sections' own, blended linearly between two sections' middles (the eye glides) */
function geoCamAt(F,x){var C=F.cams;if(C.length===1)return C[0];if(x<=C[0].mid)return C[0];if(x>=C[C.length-1].mid)return C[C.length-1];
  for(var i=0;i<C.length-1;i++)if(x<=C[i+1].mid){var k=(x-C[i].mid)/(C[i+1].mid-C[i].mid),o={};["yh","f","h","off"].forEach(function(n){o[n]=C[i][n]+(C[i+1][n]-C[i][n])*k});return o}return C[C.length-1]}
/* stage 1 (along the river): wall x from s, and back. (80 → 100 % · The map, part 3) F.along.knots [{s, x}] is the piecewise line (one
   stretch a section, joined at the sections' ends; past the ends the first and last stretch go on); a and b stay its overall line */
function geoAlongX(F,s){var K=F.along.knots;if(!K||K.length<2)return F.along.a+F.along.b*s;var i=0;while(i<K.length-2&&s>K[i+1].s)i++;return K[i].x+(K[i+1].x-K[i].x)*(s-K[i].s)/(K[i+1].s-K[i].s)}
function geoAlongS(F,x){var K=F.along.knots;if(!K||K.length<2)return(x-F.along.a)/F.along.b;var i=0;while(i<K.length-2&&x>K[i+1].x)i++;return K[i].s+(K[i+1].s-K[i].s)*(x-K[i].x)/(K[i+1].x-K[i].x)}
/* the along-river scale at wall x: wall units a metre of river (its stretch's slope) */
function geoAlongB(F,x){var K=F.along.knots;if(!K||K.length<2)return F.along.b;var i=0;while(i<K.length-2&&x>K[i+1].x)i++;return(K[i+1].x-K[i].x)/(K[i+1].s-K[i].s)}
/* stage 1's fit: x = a + b s over all the points, then, with more than one section, a continuous piecewise line in s with a joint at each
   join between sections (its s read back through the line until it settles, at most ten times), least squares on the wall's x (hinge terms max(0, s - s_k)); a join
   with fewer than two points on a side is dropped (the stretch borrows its neighbour's slope). -> {a, b, knots [{s, x}], slopes [b per
   stretch], back (a stretch runs backwards)}. pts [{s, x, w}], joins [wall x] */
function geoAlongFit(pts,joins){var sw=0,ss=0,sx=0,sss=0,ssx=0;pts.forEach(function(q){sw+=q.w;ss+=q.w*q.s;sx+=q.w*q.x;sss+=q.w*q.s*q.s;ssx+=q.w*q.s*q.x});var det=sw*sss-ss*ss,b=det?(sw*ssx-ss*sx)/det:0,a=(sx-b*ss)/sw;
  var Sv=pts.map(function(q){return q.s}),s0=Math.min.apply(null,Sv),s1=Math.max.apply(null,Sv),out={a:a,b:b,knots:null,slopes:[b],back:!(b>0)};if(!(b>0)||!joins||!joins.length)return out;
  var sk=joins.map(function(x){return(x-a)/b});
  for(var it=0;it<10;it++){
    // a join keeps its place only with two points on each side of it, between it and its neighbours
    var keep=sk.filter(function(k,i){var lo=i?sk[i-1]:-Infinity,hi=i<sk.length-1?sk[i+1]:Infinity;return pts.filter(function(q){return q.s>lo&&q.s<=k}).length>=2&&pts.filter(function(q){return q.s>k&&q.s<hi}).length>=2});
    if(!keep.length)return out;var n=2+keep.length,A=[],r=[];for(var i=0;i<n;i++){A.push(new Array(n).fill(0));r.push(0)}
    pts.forEach(function(q){var row=[1,q.s].concat(keep.map(function(k){return Math.max(0,q.s-k)}));for(var i2=0;i2<n;i2++){r[i2]+=q.w*row[i2]*q.x;for(var j=0;j<n;j++)A[i2][j]+=q.w*row[i2]*row[j]}});
    var c=geoSolve(A,r);if(!c)return out;var xs=function(s){var v=c[0]+c[1]*s;keep.forEach(function(k,i3){v+=c[2+i3]*Math.max(0,s-k)});return v};
    var slopes=[c[1]];keep.forEach(function(k,i4){slopes.push(slopes[slopes.length-1]+c[2+i4])});
    var bs=[Math.min(s0,keep[0])-1].concat(keep,[Math.max(s1,keep[keep.length-1])+1]);out.knots=bs.map(function(s){return{s:s,x:xs(s)}});out.slopes=slopes;out.back=slopes.some(function(v){return!(v>0)});
    // the joins' s read back through the new line (a join is a wall x)
    var sk2=joins.map(function(x){return geoAlongS({along:out},x)}),moved=sk2.reduce(function(m,v,i5){return Math.max(m,Math.abs(v-sk[i5]))},0);sk=sk2;if(moved<1e-6)break}
  return out}
/* stages 1 and 2: the smooth model's wall spot of a point s along, d inland, z high */
function geoModel(F,s,d,z){var x=geoAlongX(F,s),C=geoCamAt(F,x);return{x:x,y:C.yh+C.f*(C.h-z)/(d+C.off)}}

/* ----- stage 3: the thin-plate spline on the wall (in the plane's widths, for its conditioning) ----- */
function geoTpsK(r){return r<1e-9?0:r*r*Math.log(r)}
function geoTpsFit(src,dst,lambda,w){var n=src.length,N=n+3,A=[],bx=[],by=[];
  for(var i=0;i<N;i++){A.push(new Array(N).fill(0))}
  for(var i2=0;i2<n;i2++){for(var j=0;j<n;j++)A[i2][j]=geoTpsK(Math.hypot(src[i2][0]-src[j][0],src[i2][1]-src[j][1]));A[i2][i2]+=lambda/Math.max(0.05,w[i2]);
    A[i2][n]=1;A[i2][n+1]=src[i2][0];A[i2][n+2]=src[i2][1];A[n][i2]=1;A[n+1][i2]=src[i2][0];A[n+2][i2]=src[i2][1];bx.push(dst[i2][0]);by.push(dst[i2][1])}
  bx.push(0,0,0);by.push(0,0,0);var cx=geoSolve(A,bx),cy=geoSolve(A,by);return cx&&cy?{src:src,cx:cx,cy:cy}:null}
function geoTpsAt(T,x,y){if(!T)return[0,0];var n=T.src.length,u=T.cx[n]+T.cx[n+1]*x+T.cx[n+2]*y,v=T.cy[n]+T.cy[n+1]*x+T.cy[n+2]*y;
  for(var i=0;i<n;i++){var k=geoTpsK(Math.hypot(x-T.src[i][0],y-T.src[i][1]));u+=T.cx[i]*k;v+=T.cy[i]*k}return[u,v]}

/* ----- the fit (GeoWarp.Fit): the three stages over the confirmed points; -> F {along, cams, tps, points {id: {m, tiles, rx, ry, model}},
   median_m, p90_m, worst {id, m}, folds [[idA, idB]], n, problems} (D.wall.geo.fit is its passive summary) ----- */
function geoFit(g,pl){g=g||D.wall.geo;pl=pl||D.wall.plane;var P=(g.points||[]).filter(function(p){return p.state==="confirmed"}),F={n:P.length,points:{},folds:[],problems:[]};
  if(P.length<GEO_RULES.min_points){F.problems.push("needs at least "+GEO_RULES.min_points+" confirmed points ("+P.length+")");return F}
  var pts=P.map(function(p){var sd=geoSD(g,p.at.lat,p.at.lon);return{p:p,s:sd.s,d:sd.d,z:p.at.z_m!=null?+p.at.z_m:geoTerrain(g,sd.d),x:+p.wall.x,y:+p.wall.y,w:+p.weight||1}});
  // stage 1: x from s, weighted least squares, one stretch a section joined at the sections' ends (geoAlongFit); it never runs backwards
  var secs=(g.camera.sections||[]).slice().sort(function(p,q){return p.x0-q.x0}),joins=secs.slice(1).map(function(sc){return sc.x0});
  F.along=geoAlongFit(pts.map(function(q){return{s:q.s,x:q.x,w:q.w}}),joins);var b=F.along.b;if(F.along.back)F.problems.push("the order along the river runs backwards: the points' wall spots and their places along the river disagree");
  // stage 2: a camera a section, on the points inside it (a section with too few borrows its neighbours')
  F.cams=(g.camera.sections||[{x0:0,x1:pl.w}]).map(function(sc){var own=pts.filter(function(q){return q.x>=sc.x0&&q.x<=sc.x1});if(own.length<4)own=pts;var c=geoCamFit(own.map(function(q){return{d:q.d,z:q.z,y:q.y,w:q.w}}));c.mid=(sc.x0+sc.x1)/2;return c});
  // stage 3: the warp takes each point's remaining error (on the wall, in the plane's widths)
  var W=pl.w,src=[],dst=[],wt=[];pts.forEach(function(q){var m=geoModel(F,q.s,q.d,q.z);q.m=m;src.push([m.x/W,m.y/W]);dst.push([(q.x-m.x)/W,(q.y-m.y)/W]);wt.push(q.w)});
  F.tps=geoTpsFit(src,dst,+((g.warp||{}).lambda)||0,wt);F.W=W;
  // each point's error: how far its wall spot is from where the smooth eye puts it, on the wall (in tiles) and on the ground (m): along the
  // river by the section's scale, inland by the eye's local scale (capped: near the eye's level a wall unit covers too much ground to
  // read as an error of the drawing)
  var tile=GEO_RULES.tile_cm*pl.pxcm,ms=[];pts.forEach(function(q){var mx=1/Math.max(1e-6,geoAlongB(F,q.x)),C=geoCamAt(F,q.x),y1=C.yh+C.f*(C.h-q.z)/(q.d+1+C.off),my=Math.min(GEO_RULES.y_scale_max*mx,1/Math.max(1e-6,Math.abs(q.m.y-y1))),
      rx=q.x-q.m.x,ry=q.y-q.m.y,m=Math.hypot(rx*mx,ry*my);F.points[q.p.id]={m:Math.round(m),tiles:Math.round(Math.hypot(rx,ry)/tile*100)/100,rx:Math.round(rx*10)/10,ry:Math.round(ry*10)/10,model:{x:Math.round(q.m.x*10)/10,y:Math.round(q.m.y*10)/10}};ms.push({id:q.p.id,m:m})});
  ms.sort(function(a,b){return a.m-b.m});var at=function(k){return ms[Math.min(ms.length-1,Math.floor(k*(ms.length-1)+0.5))].m};F.median_m=Math.round(at(0.5));F.p90_m=Math.round(at(0.9));F.worst={id:ms[ms.length-1].id,m:Math.round(ms[ms.length-1].m)};
  F.folds=geoFolds(F,pts,pl);if(F.folds.length)F.problems.push("a fold between "+F.folds.map(function(f){return f.join(" and ")}).join("; ")+": these points disagree (one is marked in the wrong place)");
  if(F.worst.m>GEO_RULES.worst_m)F.problems.push(F.worst.id+" is "+F.worst.m+" m off: check its two marks");
  return F}
/* the fold check: the warped wall (model spot + warp) is sampled across the plane and between every two near points; where its Jacobian
   changes sign the map folds over itself. The two points named: of the pairs whose order on the wall and in the model disagree most */
function geoFolds(F,pts,pl){if(!F.tps)return[];var W=F.W,G0=GEO_RULES.grid,h=pl.w/G0[0]/4,fold=false,
    map=function(x,y){var t=geoTpsAt(F.tps,x/W,y/W);return[x+t[0]*W,y+t[1]*W]},jac=function(x,y){var a=map(x-h,y),b=map(x+h,y),c=map(x,y-h),d=map(x,y+h);return(b[0]-a[0])*(d[1]-c[1])-(b[1]-a[1])*(d[0]-c[0])},
    xs=pts.map(function(q){return q.m.x}),ys=pts.map(function(q){return q.m.y}),x0=Math.min.apply(null,xs),x1=Math.max.apply(null,xs),y0=Math.min.apply(null,ys),y1=Math.max.apply(null,ys);
  for(var i=0;i<=G0[0]&&!fold;i++)for(var j=0;j<=G0[1]&&!fold;j++)if(jac(x0+(x1-x0)*i/G0[0],y0+(y1-y0)*j/G0[1])<=0)fold=true;
  pts.forEach(function(a,i){pts.forEach(function(b,j){if(j<=i||fold)return;if(jac((a.m.x+b.m.x)/2,(a.m.y+b.m.y)/2)<=0)fold=true})});if(!fold)return[];
  var worst=null;pts.forEach(function(a,i){pts.forEach(function(b,j){if(j<=i)return;var mx=b.m.x-a.m.x,my=b.m.y-a.m.y,wx=b.x-a.x,wy=b.y-a.y,L=Math.hypot(mx,my)*Math.hypot(wx,wy);if(!L||Math.hypot(mx,my)>pl.w*0.35)return;
    var c=(mx*wx+my*wy)/L;if(!worst||c<worst.c)worst={c:c,ids:[a.p.id,b.p.id]}})});return worst&&worst.c<0.5?[worst.ids]:[["(the warp)","(a point)"]]}

/* ----- the API every reader uses: the fit of the wall now (made once a change of the record), today's city on the wall, the wall on
   today's map ----- */
var GEO={sig:"",F:null};
function geoNow(){var g=D.wall.geo,sig=JSON.stringify([g.points,g.shore,g.terrain,g.camera,g.warp,D.wall.plane]);if(GEO.sig!==sig){GEO.F=geoFit(g,D.wall.plane);GEO.sig=sig;
    g.fit=GEO.F.n>=GEO_RULES.min_points?{median_m:GEO.F.median_m,p90_m:GEO.F.p90_m,worst:GEO.F.worst,folds:GEO.F.folds,n:GEO.F.n}:{n:GEO.F.n,problems:GEO.F.problems}}return GEO.F}
/* today's city -> the wall (GeoWarp.GeoToWall): {x, y, inside} in the plane's units; z (m) defaults to the ground there; null without a fit */
function geoToWall(lat,lon,z,F,g){g=g||D.wall.geo;F=F||geoNow();if(!F||!F.cams)return null;var sd=geoSD(g,lat,lon),zz=z==null?geoTerrain(g,sd.d):z,m=geoModel(F,sd.s,sd.d,zz),t=geoTpsAt(F.tps,m.x/F.W,m.y/F.W),pl=D.wall.plane;
  var x=m.x+t[0]*F.W,y=m.y+t[1]*F.W;return{x:x,y:y,inside:x>=0&&x<=pl.w&&y>=0&&y<=pl.h,s:sd.s,d:sd.d}}
/* the wall -> today's city (GeoWarp.WallToGeo): the warp undone (a fixed point), the eye's ray met with the ground; -> {lat, lon, s, d, z} */
function wallToGeo(x,y,F,g){g=g||D.wall.geo;F=F||geoNow();if(!F||!F.cams)return null;var mx=x,my=y;for(var i=0;i<12;i++){var t=geoTpsAt(F.tps,mx/F.W,my/F.W);mx=x-t[0]*F.W;my=y-t[1]*F.W}
  var C=geoCamAt(F,mx),s=geoAlongS(F,mx),yat=function(d){return C.yh+C.f*(C.h-geoTerrain(g,d))/(d+C.off)},lo=-C.off+5,hi=6000;
  // the ray from the eye meets the ground where the model's y equals the wall's: y falls as d grows (farther is higher on the wall) up to
  // the ground's own horizon (the hills' top seen from the eye); past it the ground hides behind itself, so the search stops there
  var best=hi,ym=Infinity;for(var dd=lo;dd<=hi;dd+=25){var yy=yat(dd);if(yy<ym){ym=yy;best=dd}}hi=best;for(var k=0;k<60;k++){var mid=(lo+hi)/2;if(yat(mid)>my)lo=mid;else hi=mid}var d=(lo+hi)/2,ll=geoFromSD(g,s,d);return{lat:ll.lat,lon:ll.lon,s:s,d:d,z:geoTerrain(g,d)}}

/* ----- the fit in words (the passive line on 3.1; Expert's honesty line) ----- */
function geoWords(F,name){F=F||geoNow();if(!F||!F.cams)return"Not fitted: "+(F&&F.problems[0]||"no points");var w=F.worst,nm=name?name(w.id):w.id;
  return"Median "+F.median_m+" m · 90 % under "+F.p90_m+" m · worst: "+nm+", "+w.m+" m"+(F.folds.length?" · a fold: "+F.folds.map(function(f){return f.map(function(id){return name?name(id):id}).join(" and ")}).join("; "):"")}
/* (80 → 100 % · The map, part 3) the strip camera's sections in words: each its span, its scale along the river (metres a tile) and its eye */
function geoSectionsWords(F){F=F||geoNow();if(!F||!F.cams)return"not fitted";var pl=D.wall.plane,tile=GEO_RULES.tile_cm*pl.pxcm,SC=(D.wall.geo.camera.sections||[{x0:0,x1:pl.w}]);
  return SC.length+(SC.length===1?" section":" sections")+": "+SC.map(function(sc,i){var c=F.cams[i]||F.cams[0],mid=(sc.x0+sc.x1)/2;return Math.round(sc.x0)+"-"+Math.round(sc.x1)+", a tile ≈ "+(Math.round(tile/geoAlongB(F,mid)*10)/10)+" m along the river, the eye "+Math.round(c.h)+" m up and "+(Math.round(c.off/100)/10)+" km offshore"}).join("; ")}
/* a point's error in words: "12 m · a quarter tile" */
function geoTiles(t){return t<0.2?"a fraction of a tile":t<0.375?"a quarter tile":t<0.75?"half a tile":t<1.5?"about a tile":Math.round(t)+" tiles"}
/* the honesty line's number: the median, rounded to the step (never under it) */
function geoHonestM(F){F=F||geoNow();var st=GEO_RULES.honest_step;return F&&F.cams?Math.max(st,Math.round(F.median_m/st)*st):null}

/* ----- distances from the wall's site (a visitor never reads coordinates) ----- */
function geoDistance(a,b){var r=Math.PI/180,dl=(b.lat-a.lat)*r,dn=(b.lon-a.lon)*r,h=Math.sin(dl/2)*Math.sin(dl/2)+Math.cos(a.lat*r)*Math.cos(b.lat*r)*Math.sin(dn/2)*Math.sin(dn/2);return 2*GEO_RULES.R*Math.asin(Math.sqrt(h))}
function geoBearing(a,b){var r=Math.PI/180,y=Math.sin((b.lon-a.lon)*r)*Math.cos(b.lat*r),x=Math.cos(a.lat*r)*Math.sin(b.lat*r)-Math.sin(a.lat*r)*Math.cos(b.lat*r)*Math.cos((b.lon-a.lon)*r);return(Math.atan2(y,x)/r+360)%360}
/* minutes on foot from the site (the streets' detour, the pace): rounded to 5 */
function geoWalkMin(m){var W=GEO_RULES.walk;return Math.max(5,Math.round(m*W.detour/W.ms/60/5)*5)}

/* ----- the bake (GeoBake): the layers made once into the wall's units, into their media records (core/media.js geo_*), with their
   sources and credit; a new fit bakes them again ----- */
/* a source a bake may read: never Google's (its terms: nothing of Google's is traced, stored or drawn on the painting); throws */
function geoBakeSource(src){var from=[].concat(src&&src.from||[]).join(" ").toLowerCase();GEO_RULES.refuse.forEach(function(r){if(from.indexOf(r)>=0)throw new Error("geoBake: "+r+" is never a bake's source (its terms, _4.10 §3.3)")});return true}
/* streets: each named way's points on the wall (only the stretches inside the plane, split where they leave it), its class and name */
function geoBakeStreets(src,F){geoBakeSource(src);var out=[];(src.streets||[]).forEach(function(w){var run=[];w.p.forEach(function(q){var v=geoToWall(q[0],q[1],null,F);if(v&&v.inside)run.push([Math.round(v.x*10)/10,Math.round(v.y*10)/10]);else{if(run.length>1)out.push({id:w.id,n:w.n,c:w.c,pts:run});run=[]}});
  if(run.length>1)out.push({id:w.id,n:w.n,c:w.c,pts:run})});return out}
/* the shore: today's coastline on the wall (the fixture's, west to east), clipped to the plane */
function geoBakeShore(src,F){geoBakeSource(src);var run=[],out=[];(src.shore||[]).forEach(function(q){var v=geoToWall(q[0],q[1],2,F);if(v&&v.x>=-20&&v.x<=D.wall.plane.w+20)run.push([Math.round(v.x*10)/10,Math.round(v.y*10)/10]);else{if(run.length>1)out.push({pts:run});run=[]}});
  if(run.length>1)out.push({pts:run});return out}
/* each place's spot today on the wall, with its distance and walk from the site and its bearing (the arrow comes with the map round);
   (80 → 100 % · The map, part 2, call 220) a spot past the painting is never drawn at a false spot: its edge is the plane's edge it lies
   past (the spot's own height kept inside), with the distance and the compass way from that edge's own spot in today's city */
function geoBakeEdge(v,at,F){var pl=D.wall.plane,ex=Math.max(0,Math.min(pl.w,v.x)),ey=Math.max(0,Math.min(pl.h,v.y)),eg=wallToGeo(ex,ey,F);if(!eg)return null;var m=geoDistance(eg,at);
  return{x:Math.round(ex*10)/10,y:Math.round(ey*10)/10,side:v.x>pl.w?"right":v.x<0?"left":v.y<0?"top":"bottom",km:Math.round(m/100)/10,dir:geoCompass(geoBearing(eg,at))}}
function geoBakeSpots(places,F){var site=D.wall.geo.site;return(places||[]).map(function(p){var at=placeTodaySpot(p);if(!at)return null;geoBakeSource(p.today);var v=geoToWall(at.lat,at.lon,null,F),m=geoDistance(site,at);if(!v)return null;
    return{id:p.id,x:Math.round(v.x*10)/10,y:Math.round(v.y*10)/10,inside:v.inside,edge:v.inside?null:geoBakeEdge(v,at,F),state:placeToday(p),km:Math.round(m/100)/10,walk:geoWalkMin(m),bearing:Math.round(geoBearing(site,at)),from:p.today.from||"author",demo:!!p.today.demo}}).filter(Boolean)}
/* the bake now (a new fit, a moved spot): the three records' baked data, made again when what they read changed; -> {streets, shore, spots, sig} */
var GEO_BAKE={sig:""};
function geoRebake(){var F=geoNow(),src=typeof GEO_OSM_LAB!=="undefined"?GEO_OSM_LAB:null,sig=GEO.sig+"|"+JSON.stringify(D.wall.pois.map(function(p){return[p.id,p.today]}))+"|"+(src?src.osm_base:"");
  if(GEO_BAKE.sig===sig&&GEO_BAKE.out)return GEO_BAKE.out;var out={sig:sig,streets:[],shore:[],spots:[]};
  if(F&&F.cams){if(src){out.streets=geoBakeStreets(src,F);out.shore=geoBakeShore(src,F)}out.spots=geoBakeSpots(D.wall.pois,F)}
  // the records keep what was baked (their sources and credit are theirs: core/media.js)
  [["geo_streets","streets"],["geo_shore","shore"],["geo_spots","spots"]].forEach(function(k){var r=(D.media||[]).filter(function(x){return x.id===k[0]})[0];if(r)r.baked={n:out[k[1]].length,fit:F&&F.cams?F.median_m:null}});
  GEO_BAKE.sig=sig;GEO_BAKE.out=out;return out}

/* ----- the build's check (GeoWarp.Problems): the fit's own (too few points, a fold, a point far off, the order backwards), the site, a
   control point with no source, and every map record's sources (never Google's), its credit and its When (the layers' When is Today:
   they belong to the time control's Today) ----- */
function geoProblems(g,media,looks){g=g||D.wall.geo;var out=[],F=geoFit(g,D.wall.plane);F.problems.forEach(function(p){out.push("Georeference: "+p)});
  if(!g.site||!isFinite(+g.site.lat)||!isFinite(+g.site.lon))out.push("Georeference: the wall's site has no spot");
  (g.points||[]).forEach(function(p){if(!p.from)out.push("Georeference › "+p.id+": no source (osm, wikidata or author)");try{geoBakeSource(p)}catch(e){out.push("Georeference › "+p.id+": "+e.message)}});
  (media||[]).filter(function(r){return r.kind==="map"}).forEach(function(r){try{geoBakeSource(r.make)}catch(e){out.push("Map layer "+r.id+": "+e.message)}
    if(!r.credit||!r.credit.en||!r.credit.pt)out.push("Map layer "+r.id+": no credit in every language");if(!r.licence)out.push("Map layer "+r.id+": no licence")});
  (looks||[]).filter(function(l){return l.kind==="map layer"}).forEach(function(l){var w=l.when||{};if(w.axis!=="years"||(w.stops||[]).join()!=="today")out.push("Map layer look "+l.id+": its When is not Today")});
  return out}

/* ----- a place on today's map (3.3.1 › Today, 3.3.2's painted spot) ----- */
/* its painted spot: where its building meets the ground on the wall (its outline's foot, else its point), through wallToGeo */
function placePaintedSpot(p,F){var y=p.pos.y,sh=((p.world&&p.world.shapes)||[]).filter(function(s){return s.type==="polygon"&&s.knots.length>2})[0];if(sh)y=Math.max.apply(null,sh.knots.map(function(k){return k.y}));
  var g=wallToGeo(p.pos.x,y,F);return g?{lat:Math.round(g.lat*1e5)/1e5,lon:Math.round(g.lon*1e5)/1e5}:null}
/* the proposal for its spot today (half-automatic, _4.10 §5.3): the nearest named feature of the open map data (a church, a lookout) to
   its painted spot, within 400 m; -> {id, name, at, wikidata, m} or null */
function geoProposal(p,src,F){var at=placePaintedSpot(p,F),best=null;if(!at||!src)return null;(src.places||[]).forEach(function(q){if(!q.n)return;var m=geoDistance(at,{lat:q.at[0],lon:q.at[1]});if(m<=400&&(!best||m<best.m))best={id:"osm:"+q.id,name:q.n,at:{lat:q.at[0],lon:q.at[1]},wikidata:q.wd||"",m:Math.round(m)}});return best}
/* ----- (80 → 100 % · The map, part 3, _4.10 M8) an old plan's own georeference, pure: its control points (the record's geo.points: a
   feature drawn on the plan, in the scan's pixels, and its spot today) fit an affine map from today's city (the wall's local metres) to the
   scan's pixels, weighted least squares, and a thin-plate spline takes the rest (the record's lambda). -> {A [a0, a1, a2, b0, b1, b2], T,
   err {id: m} (each point's affine error on the ground), median_m, n, mpp (metres a scan pixel)}; null under three points ----- */
function geoOldFit(G0){var g=D.wall.geo,P=(G0&&G0.points||[]).filter(function(p){return p.at&&p.px});if(P.length<3)return null;
  var Q=P.map(function(p){var v=geoLocal(g,p.at.lat,p.at.lon);return{p:p,e:v[0],n:v[1],w:+p.weight||1}}),solve=function(k){var A=[[0,0,0],[0,0,0],[0,0,0]],r=[0,0,0];
    Q.forEach(function(q){var row=[1,q.e,q.n];for(var i=0;i<3;i++){r[i]+=q.w*row[i]*q.p.px[k];for(var j=0;j<3;j++)A[i][j]+=q.w*row[i]*row[j]}});return geoSolve(A,r)};
  var a=solve(0),b=solve(1);if(!a||!b)return null;var A=a.concat(b),mpp=1/Math.sqrt(Math.abs(a[1]*b[2]-a[2]*b[1])),src=[],dst=[],wt=[],err={},ms=[];
  Q.forEach(function(q){var x=A[0]+A[1]*q.e+A[2]*q.n,y=A[3]+A[4]*q.e+A[5]*q.n,rx=q.p.px[0]-x,ry=q.p.px[1]-y,m=Math.round(Math.hypot(rx,ry)*mpp);err[q.p.id]=m;ms.push(m);src.push([q.e/1000,q.n/1000]);dst.push([rx/1000,ry/1000]);wt.push(q.w)});
  ms.sort(function(u,v){return u-v});return{A:A,T:geoTpsFit(src,dst,+G0.lambda||0,wt),err:err,median_m:ms[Math.floor(ms.length/2)],n:Q.length,mpp:Math.round(mpp*100)/100}}
/* a spot of today's city on the old plan's scan, in its pixels -> [x, y] */
function geoOldPx(OF,lat,lon){var v=geoLocal(D.wall.geo,lat,lon),A=OF.A,t=geoTpsAt(OF.T,v[0]/1000,v[1]/1000);return[A[0]+A[1]*v[0]+A[2]*v[1]+t[0]*1000,A[3]+A[4]*v[0]+A[5]*v[1]+t[1]*1000]}

/* ----- (80 → 100 % · The map, part 3) the Editor's half-automatic registration, pure (Unity GeoSnap, WikidataProposer, PointProposer) ----- */
/* the corners of the open map data's buildings, decoded once (world/geo-corners-lab.js: "dlat,dlon;..." in 1e-5 degrees) -> [[lat, lon]] */
var GEO_CORNERS=null;
function geoCorners(src){if(!src)return[];if(GEO_CORNERS&&GEO_CORNERS.src===src)return GEO_CORNERS.c;var o=src.origin,c=src.c?src.c.split(";").map(function(t){var v=t.split(",");return[o[0]+(+v[0])*src.step,o[1]+(+v[1])*src.step]}):[];GEO_CORNERS={src:src,c:c};return c}
/* a spot picked on today's map, snapped: to the nearest building's corner within tol metres, else the nearest point of a named street's
   line within tol; -> {at {lat, lon}, kind "corner" | "street" | "", name (the street's), m (how far it moved)} */
function geoSnap(at,tol,osm,corners){var g=D.wall.geo,q=geoLocal(g,at.lat,at.lon),best=null;
  (corners||[]).forEach(function(c){var v=geoLocal(g,c[0],c[1]),m=Math.hypot(v[0]-q[0],v[1]-q[1]);if(m<=tol&&(!best||m<best.m))best={v:v,m:m,kind:"corner",name:""}});
  if(!best)((osm&&osm.streets)||[]).forEach(function(w){for(var i=0;i<w.p.length-1;i++){var A=geoLocal(g,w.p[i][0],w.p[i][1]),B=geoLocal(g,w.p[i+1][0],w.p[i+1][1]),dx=B[0]-A[0],dy=B[1]-A[1],L2=dx*dx+dy*dy||1e-9,
      t=Math.max(0,Math.min(1,((q[0]-A[0])*dx+(q[1]-A[1])*dy)/L2)),v=[A[0]+t*dx,A[1]+t*dy],m=Math.hypot(v[0]-q[0],v[1]-q[1]);if(m<=tol&&(!best||m<best.m))best={v:v,m:m,kind:"street",name:w.n||""}}});
  if(!best)return{at:{lat:at.lat,lon:at.lon},kind:"",name:"",m:0};var ll=geoLatLon(g,best.v[0],best.v[1]);return{at:{lat:Math.round(ll.lat*1e5)/1e5,lon:Math.round(ll.lon*1e5)/1e5},kind:best.kind,name:best.name,m:Math.round(best.m*10)/10}}
/* a name as Wikidata's search keys it: its article off, before any comma, lower case ("O largo Vitorino Damásio, Santos" -> "largo vitorino damásio") */
function geoNameKey(n){return String(n||"").split(",")[0].trim().replace(/^(o|a|os|as|the)\s+/i,"").toLowerCase()}
/* Wikidata's proposals by name (_4.10 §5.5 step 2): each place with no control point gets its item as a new point (its coordinates, its
   label, its marker's spot on the wall, kind "new"); each control point with no Wikidata id gets its item to link (kind "link"); an item
   counts only within wd_km of the place's painted spot or the point's map spot (a name returns churches anywhere); one refused or already
   used is never proposed again; a new point only where the painting shows it (its spot inside the plane through the fit F). wd:
   GEO_WIKIDATA_LAB; paint(p): a place's painted spot -> [{id, kind, q, label, at, place | point, m, wall}] */
function geoWdProposals(g,places,wd,paint,F){if(!wd||!wd.names)return[];var keys={},out=[],ref=g.refused||[],used=function(q){return(g.points||[]).some(function(c){return c.wikidata===q})};
  Object.keys(wd.names).forEach(function(n){keys[geoNameKey(n)]=wd.names[n]});
  var near=function(name,ref0){var L0=keys[geoNameKey(name)];if(!L0||!ref0)return null;var best=null;L0.forEach(function(it){if(!it.at)return;var m=geoDistance(ref0,{lat:it.at[0],lon:it.at[1]});if(m<=GEO_PROPOSE.wd_km*1000&&(!best||m<best.m))best={it:it,m:m}});return best};
  (places||[]).forEach(function(p){var T0=p.today||{},nm=(T0.name&&(T0.name.pt||T0.name.en))||"",ps=paint(p);if(!nm||!ps)return;var b=near(nm,ps);if(!b)return;var at={lat:b.it.at[0],lon:b.it.at[1]},id="wd:"+b.it.q+"|"+p.id;
    var v=F&&F.cams?geoToWall(at.lat,at.lon,null,F,g):null;if(!v||!v.inside||used(b.it.q)||ref.indexOf(id)>=0||(g.points||[]).some(function(c){return geoDistance(c.at,at)<=GEO_PROPOSE.dup_m}))return;
    out.push({id:id,kind:"new",q:b.it.q,label:b.it.label,at:at,place:p.id,m:Math.round(b.m),wall:{x:p.pos.x,y:p.pos.y}})});
  (g.points||[]).forEach(function(c){if(c.wikidata)return;var nm=c.what&&(c.what.pt||c.what.en),b=near(nm,c.at);if(!b)return;var id="wd:"+b.it.q+"|"+c.id;if(used(b.it.q)||ref.indexOf(id)>=0)return;
    out.push({id:id,kind:"link",q:b.it.q,label:b.it.label,at:{lat:b.it.at[0],lon:b.it.at[1]},point:c.id,m:Math.round(b.m)})});
  return out}
/* the point proposer (_4.10 §5.5 step 2): the painting's two ends on its river line and the river line every quarter of the wall, each
   paired with today's shore at the same place along the river (through the fit: the shore's spot at s, its wall spot from the eye);
   proposed, never confirmed by itself: the author drags the wall mark onto the painted water's edge and confirms (where the shore moved,
   landfill, it is refused). A proposal on an existing mark is left out. -> [{id, kind "end" | "river", f (share of the width), wall, at}] */
function geoPointProposals(g,F,pl){if(!F||!F.cams)return[];var ref=g.refused||[],out=[];[0].concat(GEO_PROPOSE.quarters,[1]).forEach(function(f){var x=f*pl.w,s=geoAlongS(F,x),ll=geoFromSD(g,s,0),v=geoToWall(ll.lat,ll.lon,2,F,g),id="pp:"+f;
    if(!v||ref.indexOf(id)>=0)return;var w={x:Math.round(x*10)/10,y:Math.round(Math.max(0,Math.min(pl.h,v.y))*10)/10};
    if((g.points||[]).some(function(c){return Math.hypot(c.wall.x-w.x,c.wall.y-w.y)<=GEO_PROPOSE.dup_wall}))return;
    out.push({id:id,kind:f===0||f===1?"end":"river",f:f,wall:w,at:{lat:Math.round(ll.lat*1e5)/1e5,lon:Math.round(ll.lon*1e5)/1e5}})});return out}
/* a bearing's compass word (eight points) */
function geoCompass(b){return["north","north-east","east","south-east","south","south-west","west","north-west"][Math.round(((b%360)+360)%360/45)%8]}
