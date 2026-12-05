/* ----- the drawn Balloons frames (App › 1.2 Styles › Materials › Balloon › Outline; Hand-drawn W keeps W's 17 pieces,
   components/frames.css). The same pieces and bundle names (--k-<piece>, --kb-<piece>: every component's rule unchanged), drawn here from
   the style's own tokens per mode, so a token change redraws them. The line has three kinds (V7d2):
   - Hand-drawn (the default): a wavy line, thin to thick along the edge, with a few short breaks, never on a corner's middle;
   - Brush: the same wave with much bigger thin-thick swings, no breaks;
   - Generated: V7d's even stroke over the wobbling edge.
   Its width is --ts-outline-width (x0.8 on the S pieces, x1.1 on the L: a small piece keeps a light line); the wave --ts-wobble.
   - the corners big and round (FRAME_GEN's r, sprite px: half of it on the screen); the fill: each piece's face token;
   - a lip straight under (--ts-lip-m; panels --ts-lip-l): the face's darker shade, a panel's the hard shadow; a press sinks the face into it;
   - the shine (the developer, 05 Dec: the glossy bubble that gives volume): a soft oval of --ts-shine inside the top-left corner, both modes.
   Sprites at 2x (1 css px = 2 sprite px); the corners hold the wave, the breaks and the shine, the edges stretch. Line sprites (--kg-pill,
   --kg-pill-up: the line, the lip's line and the shine, no fill) frame the lip-under buttons, the discs and the tags, whose faces are their
   role's colour (components/buttons.css, .ts-frames-gen).
   Unity: the same SVGs rasterised and imported as 9-slice sprites (Import; -unity-slice-* = the slices below), a set per mode and Accent;
   the line sprites over a Native face (background-color + border-radius). No shader. ----- */
var FRAME_GEN=[   /* piece, sprite w x h, corner radius r, face token, lip token (null: flat only), stitch, open at the foot (the sheet) */
  {k:"btn",w:200,h:112,r:56,face:"--ts-accent",lip:"--ts-lip-m",accent:true},{k:"btn2",w:200,h:112,r:56,face:"--ts-tonal",lip:"--ts-lip-m"},
  {k:"chip",w:136,h:72,r:36,face:"--ts-tonal",lip:"--ts-lip-m",lw:0.85},{k:"chip-on",w:136,h:72,r:36,face:"--ts-accent",lip:"--ts-lip-m",accent:true,lw:0.85},
  {k:"panel",w:192,h:160,r:60,face:"--ts-panel",lip:"--ts-lip-l",hard:true},{k:"panel-b",w:192,h:160,r:60,face:"--ts-tonal",lip:"--ts-lip-l",hard:true},
  {k:"stitch",w:192,h:160,r:60,face:"--ts-panel",lip:"--ts-lip-m",hard:true,stitch:true},{k:"input",w:192,h:96,r:32,face:"--ts-tonal",lip:"--ts-lip-m",hard:true},
  {k:"sheet",w:240,h:136,r:68,face:null,lip:null,open:true}];
// The line kinds (Materials › Balloon › Outline): their thin-thick range (x the line's width) and whether the line breaks
var FRAME_KINDS={hand:{lo:0.62,hi:1.32,gaps:true},brush:{lo:0.42,hi:1.6,gaps:false}};
// "#RRGGBB" mixed toward another by t (sRGB, a drawing's shade)
function frameMix(a,b,t){var x=themeRgba(a)||[0,0,0,1],y=themeRgba(b)||[0,0,0,1];return"#"+[0,1,2].map(function(i){return("0"+Math.round(x[i]+(y[i]-x[i])*t).toString(16)).slice(-2)}).join("")}
// A token's colour for an SVG attribute (its alpha apart)
function frameCol(v){var c=themeRgba(v)||[0,0,0,1];return{c:"#"+[0,1,2].map(function(i){return("0"+c[i].toString(16)).slice(-2)}).join(""),a:c[3]}}
// A seeded random: the same piece draws the same line every time
function frameRnd(seed){var s=(seed+1)*9301+49297;return function(){s=(s*9301+49297)%233280;return s/233280}}
function frameF(v){return v.toFixed(1)}
// The drawn line round a rounded box (kind hand | brush): its wavy centre line as a closed path (the face) and the line as filled ribbons
// of varying width, broken at a few short gaps (hand). Points every 2.5 sprite px with their outward normals (shapeRing, components/shapes.js)
function frameHand(bx,by,bw,bh,r,seed,amp,lw,kind){var K=FRAME_KINDS[kind],R=frameRnd(seed),P=shapeRing(bx,by,bw,bh,r,2.5),N=P.length,
    ph=[R()*6.28,R()*6.28,R()*6.28,R()*6.28],per=2*(bw+bh),k1=Math.max(2,Math.round(per/170)),k2=Math.max(3,Math.round(per/60)),k3=Math.max(2,Math.round(per/120));
  var C=P.map(function(q,i){var a=P[(i+N-1)%N],b=P[(i+1)%N],dx=b[0]-a[0],dy=b[1]-a[1],d=Math.hypot(dx,dy)||1,nx=dy/d,ny=-dx/d,u=i/N,
    w=amp*(0.65*Math.sin(6.283*k1*u+ph[0])+0.35*Math.sin(6.283*k2*u+ph[1]));return[q[0]+nx*w,q[1]+ny*w,nx,ny,u]});
  var W=C.map(function(c){var s=0.5+0.5*Math.sin(6.283*k3*c[4]+ph[2]),t=0.5+0.5*Math.sin(6.283*(k3*2+1)*c[4]+ph[3]);return lw*(K.lo+(K.hi-K.lo)*(0.7*s+0.3*t))});
  /* the breaks: one to three short gaps (a sliver of line between two), each inside a corner's slice, a third of the way round its curve
     (a 9-slice stretches the edges: a break there would stretch into a missing side) */
  var gaps=[];if(K.gaps){var ng=per>500?3:per>220?2:1,zone=function(c){return(c[0]<bx+r*0.8||c[0]>bx+bw-r*0.8)&&(c[1]<by+r*0.8||c[1]>by+bh-r*0.8)},runs=[],cur=null;
    C.forEach(function(c,i){if(zone(c)){if(!cur){cur=[i,i];runs.push(cur)}else cur[1]=i}else cur=null});
    for(var g=0;g<ng&&runs.length;g++){var q=runs[Math.floor((g*runs.length)/ng+R()*0.5)%runs.length],gc=C[Math.round(q[0]+(q[1]-q[0])*(0.28+R()*0.1))][4],gl=Math.min(0.05,12/per+R()*4/per);gaps.push([gc-gl/2,gc-gl/6],[gc+gl/6,gc+gl/2])}}
  var inGap=function(u){return gaps.some(function(q){return u>q[0]&&u<q[1]})},line="",run=[];
  var flush=function(){if(run.length<2){run=[];return}var Lft=run.map(function(i){var c=C[i],h=W[i]/2;return[c[0]+c[2]*h,c[1]+c[3]*h]}),Rgt=run.map(function(i){var c=C[i],h=W[i]/2;return[c[0]-c[2]*h,c[1]-c[3]*h]}).reverse(),
      e=W[run[run.length-1]]/2,s0=W[run[0]]/2,pt=function(p){return frameF(p[0])+","+frameF(p[1])};
    line+="M"+Lft.map(pt).join("L")+"A"+frameF(e)+","+frameF(e)+" 0 0 1 "+pt(Rgt[0])+"L"+Rgt.map(pt).join("L")+"A"+frameF(s0)+","+frameF(s0)+" 0 0 1 "+pt(Lft[0])+"Z";run=[]};
  for(var i=0;i<=N;i++){var j=i%N;if(i<N&&!inGap(C[j][4]))run.push(j);else{if(i===N&&!inGap(C[0][4]))run.push(0);flush()}}
  return{face:"M"+C.map(function(c){return frameF(c[0])+","+frameF(c[1])}).join("L")+"Z",line:line}}
// The shine: a soft oval inside the top-left corner (the glossy bubble of the developer's reference), its size the corner's
function frameShine(cx,cy,r,col){var rx=Math.max(6,r*0.44),ry=Math.max(3,r*0.21),x=cx-r*0.3,y=cy-r*0.5,rot=' transform="rotate(-18 '+frameF(x)+" "+frameF(y)+')"';
  return'<ellipse cx="'+frameF(x)+'" cy="'+frameF(y)+'" rx="'+frameF(rx)+'" ry="'+frameF(ry)+'"'+rot+' fill="'+col.c+'" fill-opacity="'+col.a+'"/>'}
// One sprite as a data URI: T the resolved tokens, g the piece, up (with its lip), line (the line only: no fill), kind (hand | brush | gen),
// k the line's width factor (a size's)
function frameSprite(T,g,up,line,kind,k){var X2=2,lw=(parseFloat(T["--ts-outline-width"])||2)*X2*(k||1)*(g.lw||1),amp=+T["--ts-wobble"]||0,o=Math.ceil(amp+lw*0.8+1),
    L=up&&g.lip?Math.round((parseFloat(T[g.lip])||4)*X2):0,W=g.w,H=g.h+L,ink=frameCol(T["--ts-outline"]),seed=g.k.length%3,
    bx=o,by=o,bw=W-2*o,bh=g.h-2*o+(g.open?g.r:0),drawn=kind&&kind!=="gen",
    shape=function(dy){if(drawn){var h=frameHand(bx,by+dy,bw,bh,g.r-o,seed+g.w,amp,lw,kind);return h}return{face:shapeRough(bx,by+dy,bw,bh,g.r-o,seed,amp),line:null}},
    face=g.face&&!line?frameCol(T[g.face]):null,lipC=face?(g.hard?frameCol(T["--ts-shadow-hard"]):frameCol(frameMix(face.c,T["--ts-shadow-hard"],0.35))):null,
    sh=frameCol(T["--ts-shine"]),rr=g.r-o-lw,
    st='stroke="'+ink.c+'" stroke-width="'+frameF(lw)+'" stroke-linejoin="round"',svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+W+'" height="'+H+'" viewBox="0 0 '+W+' '+H+'">',
    draw=function(sp,fill){return drawn?(fill?'<path d="'+sp.face+'" fill="'+fill.c+'"'+(fill.a<1?' fill-opacity="'+fill.a+'"':"")+'/>':"")+'<path d="'+sp.line+'" fill="'+ink.c+'"/>':
      '<path d="'+sp.face+'" fill="'+(fill?fill.c:"none")+'" '+(fill&&fill.a<1?'fill-opacity="'+fill.a+'" ':"")+st+'/>'};
  /* a line sprite has no face to hide the lip's top line: the lip's line is clipped outside the face's shape (only its foot and sides show) */
  var top=shape(0);
  if(L){if(face)svg+=draw(shape(L),lipC);else svg+='<clipPath id="f"><path clip-rule="evenodd" d="M0,0H'+W+'V'+H+'H0Z'+top.face+'"/></clipPath><g clip-path="url(#f)">'+draw(shape(L),null)+'</g>'}
  svg+=draw(top,face);
  if(g.stitch)svg+='<path d="'+shapeRough(bx+12,by+12,bw-24,bh-24,Math.max(0,g.r-o-12),seed+1,amp*0.6)+'" fill="none" stroke="'+ink.c+'" stroke-opacity=".22" stroke-width="2.2" stroke-dasharray="10 8"/>';
  if(!g.open&&rr>6)svg+=frameShine(bx+g.r-o,by+g.r-o,rr,sh);
  svg+='</svg>';
  return{uri:'url("data:image/svg+xml,'+encodeURIComponent(svg)+'")',s:g.r+o,L:L,o:o}}   /* a corner slice holds the whole curve: its inset and its radius */
// The brush highlight (Type › Highlight Brush, V7d2): a painterly stroke with rough top and foot edges in the Guide colour, a faint lighter
// streak (the brush_shapes reference); stretched behind the label (Unity: a 9-slice sprite, Import)
function frameBrush(T){var R=frameRnd(5),w=240,h=56,n=48,top=[],bot=[],col=frameCol(T["--ts-role-guide"]||T["--ts-accent"]),sh=frameCol(T["--ts-shine"]);
  for(var i=0;i<=n;i++){var x=i*w/n;top.push(frameF(x)+","+frameF(4+R()*6));bot.unshift(frameF(x)+","+frameF(h-4-R()*6))}
  var svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w+'" height="'+h+'" viewBox="0 0 '+w+' '+h+'" preserveAspectRatio="none"><path d="M2,'+frameF(h*0.3)+'L'+top.join("L")+'L'+frameF(w-2)+','+frameF(h*0.62)+'L'+bot.join("L")+'Z" fill="'+col.c+'"/>'+
    '<path d="M'+frameF(w*0.06)+','+frameF(h*0.42)+'L'+frameF(w*0.42)+','+frameF(h*0.36)+'" stroke="'+sh.c+'" stroke-opacity="'+(sh.a*0.4).toFixed(2)+'" stroke-width="4" stroke-linecap="round"/></svg>';
  return'url("data:image/svg+xml,'+encodeURIComponent(svg)+'")'}
// A piece's bundle: its source, the slices (sprite px), the widths (css px), the outset (the lip below; a line sprite's o all round)
function frameBundle(v,f,line){var s=f.s,L=f.L,h=function(n){return(n/2)+"px"},oo=line?f.o:0;
  return v+" "+s+" "+s+" "+(s+L)+" "+s+(line?"":" fill")+" / "+h(s)+" "+h(s)+" "+h(s+L)+" "+h(s)+" / "+h(oo)+" "+h(oo)+" "+h(oo+L)+" "+h(oo)+" stretch"}
// The drawn frames' variables of one style in one mode (and one Accent option for the accent pieces), the line of kind
function frameVars(T,which,kind){var out=[],line={k:"pill",w:200,h:112,r:56,lip:"--ts-lip-m"};
  FRAME_GEN.filter(function(g){return which==="accent"?g.accent:!g.accent}).forEach(function(g){var f=frameSprite(T,g,false,false,kind),n="--k-"+g.k;out.push(n+":"+f.uri,"--kb-"+g.k+":"+frameBundle("var("+n+")",f));
    if(g.lip){var u=frameSprite(T,g,true,false,kind);out.push(n+"-up:"+u.uri,"--kb-"+g.k+"-up:"+frameBundle("var("+n+"-up)",u))}});
  if(which!=="accent"){var a=frameSprite(T,line,false,true,kind);out.push("--kg-pill:"+frameBundle(a.uri,a,true),"--kb-press:0 var(--ts-lip-m)");
    /* the line sprite with its lip's line at each size's lip (S, M, L: --ts-lip-s / -m / -l), the line x0.8 on S, x1.1 on L */
    ["s","m","l"].forEach(function(z){var b=frameSprite(T,Object.assign({},line,{lip:"--ts-lip-"+z}),true,true,kind,z==="s"?0.8:z==="l"?1.1:1);out.push("--kg-pill-up"+(z==="m"?"":"-"+z)+":"+frameBundle(b.uri,b,true))})}
  return out.join(";")}
/* written with the theme's rules for every style that wears Balloon with a drawn Outline (not Hand-drawn W), per mode and Accent option:
   W's variables (frames.css) stay under them for Hand-drawn W */
on("theme.rules",function(css,root){themeStyles().forEach(function(s){if(themeStyleMaterial(s.key)!=="balloon")return;var o=materialOpts("balloon");if(!o||o.outline==="w")return;
    D.theme.modes.forEach(function(md){var sel=root+".ts-style-"+s.key+".ts-mode-"+md.key,T=themeResolve(md.key,{style:s.key});
      css+=sel+"{"+frameVars(T,"",o.outline)+";--k-brush:"+frameBrush(T)+"}\n";
      themeOptions("accent").forEach(function(a){css+=sel+".ts-accent-"+a.option+"{"+frameVars(themeResolve(md.key,{style:s.key,accent:a.option}),"accent",o.outline)+"}\n"})})});
  return css});
