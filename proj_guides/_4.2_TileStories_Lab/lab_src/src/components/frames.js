/* ----- round V7d: the generated Balloons frames (App › 1.2 Styles › Materials › Balloon › Outline: Generated, the default; Hand-drawn W
   keeps W's 17 pieces, components/frames.css). The same pieces and the same bundle names (--k-<piece>, --kb-<piece>: every component's
   rule unchanged), drawn here from the style's own tokens, so a token change redraws them:
   - the line --ts-outline-width in --ts-outline, its edge wobbling by --ts-wobble (the drawn frame's amplitude, in sprite px);
   - the corners big and round (FRAME_GEN's r, sprite px: half of it on the screen);
   - the fill: each piece's face token (the main and the chosen chip on the accent: one set per Accent option);
   - a lip straight under (--ts-lip-m; panels --ts-lip-l): the face's darker shade (the face mixed toward --ts-shadow-hard), a panel's
     the hard shadow itself; a press sinks the face into it (--kb-press);
   - the inner highlight: a short stroke of --ts-shine (--ts-shine-width) inside the top-left corner.
   Sprites at 2x (W's scale: 1 css px = 2 sprite px); the corners hold the wobble and the shine, the edges stretch. Two line sprites
   (--kg-pill, --kg-pill-up: the line, the lip's line and the shine, no fill) frame the lip-under buttons and the discs, whose faces are
   their role's colour (components/buttons.css, .ts-frames-gen).
   Unity: the same SVGs rasterised and imported as 9-slice sprites (Import; -unity-slice-* = the slices below), a face set per Accent;
   the line sprites over a Native face (background-color + border-radius). No shader. ----- */
var FRAME_GEN=[   /* piece, sprite w x h, corner radius r, face token, lip token (null: flat only), stitch, open at the foot (the sheet) */
  {k:"btn",w:200,h:112,r:56,face:"--ts-accent",lip:"--ts-lip-m",accent:true},{k:"btn2",w:200,h:112,r:56,face:"--ts-tonal",lip:"--ts-lip-m"},
  {k:"chip",w:136,h:72,r:36,face:"--ts-tonal",lip:"--ts-lip-m"},{k:"chip-on",w:136,h:72,r:36,face:"--ts-accent",lip:"--ts-lip-m",accent:true},
  {k:"panel",w:192,h:160,r:60,face:"--ts-panel",lip:"--ts-lip-l",hard:true},{k:"panel-b",w:192,h:160,r:60,face:"--ts-tonal",lip:"--ts-lip-l",hard:true},
  {k:"stitch",w:192,h:160,r:60,face:"--ts-panel",lip:"--ts-lip-m",hard:true,stitch:true},{k:"input",w:192,h:96,r:32,face:"--ts-tonal",lip:"--ts-lip-m",hard:true},
  {k:"sheet",w:240,h:136,r:68,face:null,lip:null,open:true}];
// "#RRGGBB" mixed toward another by t (sRGB, a drawing's shade)
function frameMix(a,b,t){var x=themeRgba(a)||[0,0,0,1],y=themeRgba(b)||[0,0,0,1];return"#"+[0,1,2].map(function(i){return("0"+Math.round(x[i]+(y[i]-x[i])*t).toString(16)).slice(-2)}).join("")}
// A token's colour for an SVG attribute (its alpha apart)
function frameCol(v){var c=themeRgba(v)||[0,0,0,1];return{c:"#"+[0,1,2].map(function(i){return("0"+c[i].toString(16)).slice(-2)}).join(""),a:c[3]}}
// One sprite as a data URI: T the resolved tokens, g the piece, up (with its lip), line (the line only: no fill, an outset of o)
function frameSprite(T,g,up,line){var X2=2,lw=(parseFloat(T["--ts-outline-width"])||2)*X2,amp=+T["--ts-wobble"]||0,o=Math.ceil(amp+lw/2+1),
    L=up&&g.lip?Math.round((parseFloat(T[g.lip])||4)*X2):0,W=g.w,H=g.h+L,ink=frameCol(T["--ts-outline"]),seed=g.k.length%3,
    bx=o,by=o,bw=W-2*o,bh=g.h-2*o+(g.open?g.r:0),path=function(dy){return shapeRough(bx,by+dy,bw,bh,g.r-o,seed,amp)},
    face=g.face&&!line?frameCol(T[g.face]):null,lipC=face?(g.hard?frameCol(T["--ts-shadow-hard"]):frameCol(frameMix(face.c,T["--ts-shadow-hard"],0.35))):null,
    sh=frameCol(T["--ts-shine"]),sw=(parseFloat(T["--ts-shine-width"])||2)*X2,rr=g.r-o-lw-3,cx=bx+g.r-o,cy=by+g.r-o,
    arc=function(a){return(cx+rr*Math.cos(a)).toFixed(1)+" "+(cy+rr*Math.sin(a)).toFixed(1)},
    st='stroke="'+ink.c+'" stroke-width="'+lw+'" stroke-linejoin="round"',svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+W+'" height="'+H+'" viewBox="0 0 '+W+' '+H+'">';
  if(L)svg+='<path d="'+path(L)+'" fill="'+(lipC?lipC.c:"none")+'" '+st+'/>';
  svg+='<path d="'+path(0)+'" fill="'+(face?face.c:"none")+'" '+(face&&face.a<1?'fill-opacity="'+face.a+'" ':"")+st+'/>';
  if(g.stitch)svg+='<path d="'+shapeRough(bx+12,by+12,bw-24,bh-24,Math.max(0,g.r-o-12),seed+1,amp*0.6)+'" fill="none" stroke="'+ink.c+'" stroke-opacity=".22" stroke-width="2.2" stroke-dasharray="10 8"/>';
  if(!g.open&&rr>6)svg+='<path d="M'+arc(Math.PI*1.08)+" A"+rr+" "+rr+" 0 0 1 "+arc(Math.PI*1.38)+'" fill="none" stroke="'+sh.c+'" stroke-opacity="'+sh.a+'" stroke-width="'+sw+'" stroke-linecap="round"/>';
  svg+='</svg>';
  return{uri:'url("data:image/svg+xml,'+encodeURIComponent(svg)+'")',s:g.r+o,L:L,o:o}}   /* a corner slice holds the whole curve: its inset and its radius */
// A piece's bundle: its source, the slices (sprite px), the widths (css px), the outset (the lip below; a line sprite's o all round)
function frameBundle(v,f,line){var s=f.s,L=f.L,h=function(n){return(n/2)+"px"},oo=line?f.o:0;
  return v+" "+s+" "+s+" "+(s+L)+" "+s+(line?"":" fill")+" / "+h(s)+" "+h(s)+" "+h(s+L)+" "+h(s)+" / "+h(oo)+" "+h(oo)+" "+h(oo+L)+" "+h(oo)+" stretch"}
// The generated frames' variables of one style in one mode (and one Accent option for the accent pieces)
function frameVars(T,which){var out=[],line={k:"pill",w:200,h:112,r:56,lip:"--ts-lip-m"};
  FRAME_GEN.filter(function(g){return which==="accent"?g.accent:!g.accent}).forEach(function(g){var f=frameSprite(T,g,false),n="--k-"+g.k;out.push(n+":"+f.uri,"--kb-"+g.k+":"+frameBundle("var("+n+")",f));
    if(g.lip){var u=frameSprite(T,g,true);out.push(n+"-up:"+u.uri,"--kb-"+g.k+"-up:"+frameBundle("var("+n+"-up)",u))}});
  if(which!=="accent"){var a=frameSprite(T,line,false,true);out.push("--kg-pill:"+frameBundle(a.uri,a,true),"--kb-press:0 var(--ts-lip-m)");
    /* the line sprite with its lip's line at each size's lip (S, M, L: --ts-lip-s / -m / -l) */
    ["s","m","l"].forEach(function(z){var b=frameSprite(T,Object.assign({},line,{lip:"--ts-lip-"+z}),true,true);out.push("--kg-pill-up"+(z==="m"?"":"-"+z)+":"+frameBundle(b.uri,b,true))})}
  return out.join(";")}
/* written with the theme's rules for every style that wears Balloon with Outline Generated, per mode (and Accent option): W's variables
   (frames.css) stay under them for Hand-drawn W */
on("theme.rules",function(css,root){themeStyles().forEach(function(s){if(themeStyleMaterial(s.key)!=="balloon")return;var o=materialOpts("balloon");if(!o||o.outline!=="gen")return;
    D.theme.modes.forEach(function(md){if(md.key!=="light")return;   /* Stage 1: light; the dark set waits for Stage 2 (its --ts-outline is the hard shadow's near-black, 1.2:1 on the dark ground: W's dark pieces stay) */
      var sel=root+".ts-style-"+s.key+".ts-mode-"+md.key,T=themeResolve(md.key,{style:s.key});
      css+=sel+"{"+frameVars(T,"")+"}\n";
      themeOptions("accent").forEach(function(a){css+=sel+".ts-accent-"+a.option+"{"+frameVars(themeResolve(md.key,{style:s.key,accent:a.option}),"accent")+"}\n"})})});
  return css});
