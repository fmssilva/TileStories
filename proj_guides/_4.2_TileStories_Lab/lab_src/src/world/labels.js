/* The wall's labels make room for each other (merge P4.3, call 55 b; Marker Config › 2.5 Displacement, Unity's DisplacementSettings in
   WallConfigData, the resolver MarkerOverlapResolver): each frame the world layer (world/world.js) asks for every label it would draw,
   then labelsPlace moves the ones that would cover another label or another place's marker, and every label stays inside the screen
   (a fixed rule: a name cut at the screen's edge reads as broken; the screen's safe band is the part between the main screen's search and
   its action bar). Pure (no page, no canvas): tests/test11y.js runs it in Node too.
   - Enable Displacement: off, each label sits where its look puts it (it is still kept inside the screen).
   - Algorithm: Candidate Position (the default here: the look's place first, then right, left, above, below and the four corners, the
     first that is free), Fixed Axis (up and down only), Force Directed (labels push each other apart, a few passes).
   - Who Gives Way: Lower priority only (the higher level keeps its place; the default) or Symmetric (in reading order).
   - Overlap distance: the gap kept between two labels (px); Max Move: beyond it a label that still overlaps is hidden.
   - Leader lines: a thin line from the place to its moved label (Straight / Dashed / Elbow), once it moved further than Min Length.
   Unity: MarkerOverlapResolver (the same fields, screen space). */
/* the names' own values in the world container (round V9L2): Marker Config › 2.3 Labels and tags › In the world; empty = the container's */
D.wall.labels={world:worldCell("label")};
D.wall.displacement={enabled:true,overlap_threshold_px:6,displacement_algorithm:"candidate_position",displacement_tiebreak:"lower_priority_only",max_displacement_px:120,
  leader_lines_enabled:true,leader_line_style:"straight",leader_line_min_distance_px:15,leader_line_opacity:0.7};
/* two boxes {x,y,w,h} overlap, with a gap g kept between them */
function lbHit(a,b,g){return a.x<b.x+b.w+g&&b.x<a.x+a.w+g&&a.y<b.y+b.h+g&&b.y<a.y+a.h+g}
function lbClamp(b,B){var x=Math.max(B.x0,Math.min(B.x1-b.w,b.x)),y=Math.max(B.y0,Math.min(B.y1-b.h,b.y));return{x:x,y:y,w:b.w,h:b.h}}
function lbArea(a,b){var w=Math.min(a.x+a.w,b.x+b.w)-Math.max(a.x,b.x),h=Math.min(a.y+a.h,b.y+b.h)-Math.max(a.y,b.y);return w>0&&h>0?w*h:0}
/* items: [{id, w, h, x, y (the look's place: the box's top left), ax, ay, r (its marker: centre and radius), pri (lower = more important)}],
   obstacles: [{x, y, r, id}] (the markers) or [{box: {x, y, w, h}, id}] (a model standing on the wall: its box, which every label keeps
   clear of, its own place's too; 2.5, call 62 d; hard: true, the phone's chrome over the wall: a label it would cover is hidden instead), B: {x0, y0, x1, y1} (the screen's safe band), o: D.wall.displacement, u: wall units per px,
   scr: the whole screen (a place on it but under the search or the action bar hides its label; none: the band).
   Returns per item {x, y, hidden, moved (px)} in the items' order. */
function labelsPlace(items,obstacles,B,o,u,scr){var SB=scr||B;u=u||1;var g=(o.overlap_threshold_px||0)*u,max=(o.max_displacement_px||0)*u,out=items.map(function(){return null});
  var order=items.map(function(it,i){return i}).sort(function(a,b){var A=items[a],Bb=items[b];return o.displacement_tiebreak==="symmetric"?(A.y-Bb.y)||(A.x-Bb.x):(A.pri-Bb.pri)||(A.y-Bb.y)||(A.x-Bb.x)});
  // a hard obstacle (hard: the phone's chrome over the wall, world/map-layers.js) counts as a placed label: a label never sits under it
  var marks=function(it){return obstacles.filter(function(m){return m.box||m.id!==it.id}).map(function(m){var b=m.box||{x:m.x-m.r,y:m.y-m.r,w:2*m.r,h:2*m.r};return m.hard?{x:b.x,y:b.y,w:b.w,h:b.h,hard:1}:m.box?{x:b.x,y:b.y,w:b.w,h:b.h,keep:1}:b})},placed=[];
  /* round V4: a box (a model standing on the wall, an edge pointer) is never covered, as a label is not: a label that can only sit on one
     hides (it once sat under the arch of a model in a crowded spot); a marker is a soft obstacle */
  var cost=function(b,it){var c=0;placed.forEach(function(p){if(lbHit(b,p,g))c+=1e6+lbArea(b,p)});marks(it).forEach(function(m){if(lbHit(b,m,0))c+=(m.hard||m.keep?1e6:1e3)+lbArea(b,m)});return c};
  var moved=function(b,it){return Math.hypot(b.x-it.x,b.y-it.y)};
  /* a place off the screen has no label on it (round V4: a name beside a place just off the edge peeked in, cut: "llop convent"); a place
     under the chrome (the search, the action bar) hides its label; only the places in the band make room */
  var inB=function(it,R){return it.ax>=R.x0&&it.ax<=R.x1&&it.ay>=R.y0&&it.ay<=R.y1};
  order=order.filter(function(i){var it=items[i];if(inB(it,B))return true;out[i]={x:it.x,y:it.y,hidden:true,moved:0,off:!inB(it,SB)};return false});
  obstacles=obstacles.filter(function(m){return m.box?m.box.x<B.x1&&m.box.x+m.box.w>B.x0&&m.box.y<B.y1&&m.box.y+m.box.h>B.y0:m.x>=B.x0-m.r&&m.x<=B.x1+m.r&&m.y>=B.y0-m.r&&m.y<=B.y1+m.r});
  if(!o.enabled){order.forEach(function(i){var it=items[i],b=lbClamp(it,B);out[i]={x:b.x,y:b.y,hidden:false,moved:moved(b,it)/u}});return out}
  if(o.displacement_algorithm==="force_directed"){var bs=items.map(function(it){return lbClamp(it,B)}),rank={},live=order.slice();order.forEach(function(i,k){rank[i]=k});
    for(var pass=0;pass<40;pass++){var any=false;for(var ia=0;ia<live.length;ia++)for(var ib=ia+1;ib<live.length;ib++){var a=live[ia],b=live[ib],A=bs[a],Bx=bs[b];if(!lbHit(A,Bx,g))continue;any=true;
      var dx=Math.min(A.x+A.w+g-Bx.x,Bx.x+Bx.w+g-A.x),dy=Math.min(A.y+A.h+g-Bx.y,Bx.y+Bx.h+g-A.y),sx=A.x<Bx.x?-1:1,sy=A.y<Bx.y?-1:1,lo=rank[a]>rank[b]?a:b,sym=o.displacement_tiebreak==="symmetric";
      var push=function(k,f){var q=bs[k];if(dy<=dx)q.y+=(k===a?sy:-sy)*dy*f;else q.x+=(k===a?sx:-sx)*dx*f;bs[k]=lbClamp(q,B)};
      if(sym){push(a,0.5);push(b,0.5)}else push(lo,1)}if(!any)break}
    live.forEach(function(i){var b=bs[i],hit=live.some(function(j){return j!==i&&rank[j]<rank[i]&&lbHit(b,bs[j],g)});out[i]={x:b.x,y:b.y,hidden:hit,moved:moved(b,items[i])/u}});return out}
  order.forEach(function(i){var it=items[i],d=it.r+g+2*u,c=[{x:it.x,y:it.y}];
    if(o.displacement_algorithm==="fixed_axis"){for(var s=1;s<=8;s++){c.push({x:it.x,y:it.y-s*(it.h+g)});c.push({x:it.x,y:it.y+s*(it.h+g)})}}
    else c.push({x:it.ax+d,y:it.ay-it.h/2},{x:it.ax-d-it.w,y:it.ay-it.h/2},{x:it.ax-it.w/2,y:it.ay-d-it.h},{x:it.ax-it.w/2,y:it.ay+d},
      {x:it.ax+d*0.7,y:it.ay-d*0.7-it.h},{x:it.ax+d*0.7,y:it.ay+d*0.7},{x:it.ax-d*0.7-it.w,y:it.ay-d*0.7-it.h},{x:it.ax-d*0.7-it.w,y:it.ay+d*0.7});
    /* beside each model box the label meets: right of it, left of it, over it, under its base (a standing model is never covered: these
       may move it past the largest move, its leader line drawn) */
    obstacles.forEach(function(m){var b=m.box;if(!b||m.hard||!lbHit({x:it.x,y:it.y,w:it.w,h:it.h},b,g))return;c.push({x:b.x+b.w+g,y:it.y,box:1},{x:b.x-it.w-g,y:it.y,box:1},{x:it.x,y:b.y-it.h-g,box:1},{x:it.x,y:b.y+b.h+g,box:1})});
    var best=null,bc=Infinity;c.forEach(function(p){var b=lbClamp({x:p.x,y:p.y,w:it.w,h:it.h},B);if(moved(b,it)>max&&p!==c[0]&&!p.box)return;var k=cost(b,it);if(k<bc){bc=k;best=b}});
    var hidden=bc>=1e6;if(!hidden)placed.push(best);out[i]={x:best.x,y:best.y,hidden:hidden,moved:moved(best,it)/u}});
  return out}
/* the self-test's signature: Displacement's rows place a crowded sample (three labels on one spot, the top one the least important, one
   at the edge); the leader lines are drawn on the canvas only (behaviour) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.wall\.displacement/))return;var it=function(id,x,y,pri){return{id:id,x:x,y:y,w:80,h:24,ax:x-8,ay:y+12,r:8,pri:pri}};
  cx.labels=JSON.stringify(labelsPlace([it("a",40,40,2),it("b",44,46,0),it("c",46,50,1),it("d",290,120,1)],[{id:"m",x:60,y:60,r:10}],{x0:0,y0:0,x1:320,y1:200},D.wall.displacement,1))});
on("modelSig.sig",function(s,cx){return s+(cx.labels||"")});
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\.wall\.displacement\.leader_|"));
