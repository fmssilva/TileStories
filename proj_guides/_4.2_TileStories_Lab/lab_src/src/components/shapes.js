/* The shape primitives (round L1b; App › 1.2.3 Elements › Playful frames and Shapes; R1 §2.1, R2 §4): two drawings every content part
   of the wall and the entry pages asks for by class, measured on its own size (compFit: they redraw when the part's size or the look
   changes, never per frame).
   - .ts-shape: the content motif (1.2.1 Tokens › Shape motif: Arch · Scallop · Cartouche · Soft), the part clipped to it. Unity: the URP UI
     Shader Graph material TsMaskedImage (an analytic SDF: _Motif, _ArchRise, the radius), the Lab's clip a path on the element.
   - .ts-drawn: Playful's hand-drawn frame (1.2.1 Tokens › Line style: Clean · Sketchy · Doodle), drawn in code along the whole edge from a seed, so a
     long panel wobbles as much as a short one (a 9-slice flattens its edges): a hard shadow in the same wobble, the face with its ink
     line, a dashed inner stitch (the part's ts-drawn--stitch). Three seeds cycle (data-seed, else its place among its siblings), so
     neighbours differ. A bubble's tail (data-tail "side:pos", round L1c, R2 check 6) is part of the same outline: the body inset by
     --ts-bubble-tail on that side, the tail's tip on the box's edge at pos (px along that edge), so its tip is where the line meets. Unity: RoughFrame (Painter2D in generateVisualContent: seed, amplitude, the four radii), rebuilt on resize.
   Premium draws no frame (its wobble is 0): the part keeps its own ground. */
var SHAPE_SEEDS=[[0.7,2.1,1.3],[2.9,0.4,4.2],[5.1,3.3,0.9]];
// A smooth noise along an edge's length, in -1..1 (two sines with the seed's phases)
function shapeNoise(t,seed){var s=SHAPE_SEEDS[seed%3];return 0.62*Math.sin(t*0.9+s[0])+0.38*Math.sin(t*2.3+s[1]+s[2]*0.5)}
// The points round a rounded rectangle (x, y, w, h, radius r), one every step px, in order; tail {side, pos, depth, half}: a spike on that
// edge at pos (its absolute x on t/b, y on l/r), its tip depth px out (the tip marked .tip, never moved by the wobble)
function shapeRing(x,y,w,h,r,step,tail){r=Math.max(0,Math.min(r,w/2,h/2));var out=[],edge=function(x0,y0,x1,y1,side){var len=Math.hypot(x1-x0,y1-y0),n=Math.max(1,Math.round(len/step)),
      tl=tail&&tail.side===side&&len>4*tail.half?tail:null,tp=0,th=0,done=false,at=function(t){return[x0+(x1-x0)*t,y0+(y1-y0)*t]};
    if(tl){var c0=side==="t"||side==="b"?x0:y0,c1=side==="t"||side==="b"?x1:y1;th=tl.half/len;tp=Math.max(th+0.02,Math.min(1-th-0.02,(tl.pos-c0)/(c1-c0)))}
    for(var i=0;i<n;i++){var t=i/n;if(tl&&Math.abs(t-tp)<th){if(!done){done=true;var m=at(tp),d=tl.depth,tip=side==="t"?[m[0],m[1]-d]:side==="b"?[m[0],m[1]+d]:side==="l"?[m[0]-d,m[1]]:[m[0]+d,m[1]];tip.tip=true;
        out.push(at(tp-th),tip,at(tp+th))}continue}out.push(at(t))}},
    arc=function(cx,cy,a0){var n=Math.max(2,Math.round(r*Math.PI/2/step));for(var i=0;i<n;i++){var a=a0+Math.PI/2*i/n;out.push([cx+r*Math.cos(a),cy+r*Math.sin(a)])}};
  edge(x+r,y,x+w-r,y,"t");arc(x+w-r,y+r,-Math.PI/2);edge(x+w,y+r,x+w,y+h-r,"r");arc(x+w-r,y+h-r,0);edge(x+w-r,y+h,x+r,y+h,"b");arc(x+r,y+h-r,Math.PI/2);edge(x,y+h-r,x,y+r,"l");arc(x+r,y+r,Math.PI);return out}
// The wobbly outline: each point moved along its outward normal by the noise (amp px); a closed path
function shapeRough(x,y,w,h,r,seed,amp,tail){var p=shapeRing(x,y,w,h,r,6,tail),n=p.length,len=0;
  return p.map(function(q,i){var a=p[(i+n-1)%n],b=p[(i+1)%n],dx=b[0]-a[0],dy=b[1]-a[1],d=Math.hypot(dx,dy)||1;if(i)len+=Math.hypot(q[0]-p[i-1][0],q[1]-p[i-1][1]);
    var k=q.tip?0:amp*shapeNoise(len/28,seed);return(i?"L":"M")+(q[0]+dy/d*k).toFixed(1)+" "+(q[1]-dx/d*k).toFixed(1)}).join("")+"Z"}
// The motif's outline for a w x h part: arch (rise: a share of the width), scallop (the arch in lobes), cartouche (corners cut in), soft
function shapePath(w,h,motif,rise,r){var R=Math.max(0,Math.min(r,w/2,h/2)),f=function(v){return v.toFixed(1)},bottom="L"+f(w)+" "+f(h-R)+"Q"+f(w)+" "+f(h)+" "+f(w-R)+" "+f(h)+"L"+f(R)+" "+f(h)+"Q0 "+f(h)+" 0 "+f(h-R);
  var rh=Math.min(h*0.6,w*rise);
  if(motif==="arch"&&rh>1)return"M0 "+f(rh)+"A"+f(w/2)+" "+f(rh)+" 0 0 1 "+f(w)+" "+f(rh)+bottom+"Z";
  if(motif==="scallop"&&rh>1){var n=7,pts=[];for(var i=0;i<=n;i++){var a=Math.PI-Math.PI*i/n;pts.push([w/2+w/2*Math.cos(a),rh-rh*Math.sin(a)])}
    return"M0 "+f(rh)+pts.slice(1).map(function(q,i){var c=Math.hypot(q[0]-pts[i][0],q[1]-pts[i][1])*0.62;return"A"+f(c)+" "+f(c)+" 0 0 1 "+f(q[0])+" "+f(q[1])}).join("")+bottom+"Z"}
  if(motif==="cartouche"){var c=Math.min(w,h)*0.12;return"M"+f(c)+" 0L"+f(w-c)+" 0A"+f(c)+" "+f(c)+" 0 0 0 "+f(w)+" "+f(c)+"L"+f(w)+" "+f(h-c)+"A"+f(c)+" "+f(c)+" 0 0 0 "+f(w-c)+" "+f(h)+
    "L"+f(c)+" "+f(h)+"A"+f(c)+" "+f(c)+" 0 0 0 0 "+f(h-c)+"L0 "+f(c)+"A"+f(c)+" "+f(c)+" 0 0 0 "+f(c)+" 0Z"}
  return"M"+f(R)+" 0L"+f(w-R)+" 0Q"+f(w)+" 0 "+f(w)+" "+f(R)+bottom+"L0 "+f(R)+"Q0 0 "+f(R)+" 0Z"}
// The look's motif where a part is drawn (its app root's class)
function shapeMotifAt(el){var a=el.closest&&el.closest(".ts-app");var m=a&&/(?:^|\s)ts-motif-(\w+)/.exec(a.className);return m?m[1]:"soft"}
// A token's value on a part (its own computed style: its look's root)
function shapeTok(cs,name){return cs.getPropertyValue(name).trim()}
// Clip every motif part and draw every hand-drawn frame under root (skipped when the size and the look are unchanged)
function shapesFit(root){if(!root||!root.querySelectorAll)return;
  root.querySelectorAll(".ts-shape").forEach(function(el){var w=el.offsetWidth,h=el.offsetHeight;if(!w||!h)return;var cs=getComputedStyle(el),m=shapeMotifAt(el),rise=parseFloat(shapeTok(cs,"--ts-arch-rise"))||0,
      r=parseFloat(shapeTok(cs,"--ts-radius-l"))||0,k=w+"|"+h+"|"+m+"|"+rise+"|"+r;if(el.dataset.shapek===k)return;el.dataset.shapek=k;el.dataset.motif=m;
    /* Lab: the clip on the element (Unity: TsMaskedImage's SDF on the picture) */
    el.style.clipPath='path("'+shapePath(w,h,m,rise,r)+'")'});
  root.querySelectorAll(".ts-drawn").forEach(function(el,i){var w=el.offsetWidth,h=el.offsetHeight;if(!w||!h)return;var cs=getComputedStyle(el),amp=parseFloat(shapeTok(cs,"--ts-wobble"))||0,
      play=!!(el.closest&&el.closest(".ts-style-balloons"));
    if(!play||amp<=0){if(el.dataset.drawnk){el.dataset.drawnk="";el.style.backgroundImage="";el.classList.remove("ts-drawn--on")}return}
    var seed=el.dataset.seed!=null?+el.dataset.seed:Array.prototype.indexOf.call(el.parentNode?el.parentNode.children:[],el),
      face=shapeTok(cs,"--ts-drawn-face")||shapeTok(cs,"--ts-app-glass"),ink=shapeTok(cs,"--ts-outline"),sh=shapeTok(cs,"--ts-shadow-hard"),lw=parseFloat(shapeTok(cs,"--ts-outline-width"))||2,
      r=parseFloat(shapeTok(cs,"--ts-radius-xl"))||24,st=el.classList.contains("ts-drawn--stitch"),tl=el.dataset.tail||"",k=[w,h,amp,seed,face,ink,sh,st,tl].join("|");
    if(el.dataset.drawnk===k)return;el.dataset.drawnk=k;el.dataset.seedUsed=seed%3;
    /* the tail: the body inset by its length on its side, its tip on the box's edge (minus half the ink line) at pos */
    var tq=tl?tl.split(":"):[],side=tq[0],T=tl?parseFloat(shapeTok(cs,"--ts-bubble-tail"))||12:0,o=amp+lw,sx=3,sy=4,ox=o+(side==="l"?T:0),oy=o+(side==="t"?T:0),
      iw=w-2*o-sx-(side==="l"||side==="r"?T:0),ih=h-2*o-sy-(side==="t"||side==="b"?T:0),tail=null;
    if(tl){var pos=+tq[1],dep=o+T-lw/2+(side==="r"?sx:side==="b"?sy:0);tail={side:side,pos:pos,depth:dep,half:T*0.8};
      el.dataset.tailTip=side==="t"?pos+" "+(lw/2):side==="b"?pos+" "+(h-lw/2):side==="l"?(lw/2)+" "+pos:(w-lw/2)+" "+pos}
    else delete el.dataset.tailTip;
    var shTail=tail&&{side:tail.side,pos:tail.pos+(tail.side==="t"||tail.side==="b"?sx:sy),depth:tail.depth,half:tail.half},
      svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" viewBox="0 0 '+w+' '+h+'">'+
        '<path d="'+shapeRough(ox+sx,oy+sy,iw,ih,r,seed,amp,shTail)+'" fill="'+sh+'"/>'+
        '<path d="'+shapeRough(ox,oy,iw,ih,r,seed,amp,tail)+'" fill="'+face+'" stroke="'+ink+'" stroke-width="'+lw+'" stroke-linejoin="round"/>'+
        (st?'<path d="'+shapeRough(ox+7,oy+7,iw-14,ih-14,Math.max(0,r-7),seed+1,amp*0.6)+'" fill="none" stroke="'+ink+'" stroke-opacity=".22" stroke-width="1.1" stroke-dasharray="5 4"/>':"")+'</svg>';
    el.classList.add("ts-drawn--on");
    /* Lab: the frame as the part's own background picture (Unity: RoughFrame draws it in generateVisualContent) */
    el.style.backgroundImage='url("data:image/svg+xml,'+encodeURIComponent(svg)+'")'})}
compFit(shapesFit);
on("profileChanged",function(){requestAnimationFrame(function(){shapesFit(ph)})});
on("configChanged",function(){requestAnimationFrame(function(){shapesFit(ph)})});
