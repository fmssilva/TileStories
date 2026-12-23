/* U-WC2-STUDY4 (page only, never src): the pieces §20d reopened, over the scene host of U-WC2-STUDY (../wc2/inject.js), STUDY2
   (../wc2b/inject2.js) and STUDY3 (../wc2c/inject3.js). Every colour is a var(--ts-*): the axes take the kit's status roles
   (x --ts-danger, y --ts-positive, z --ts-accent), the visitor's figure --ts-positive. New on the page («novo»): the piece in 3D (pose:
   tilt, turn, depth, scale), the Adjust gizmo, the soft corner ✕ and «Fit to place», the ghost behind the wall, the visitor's 3D figure on
   its floor arrow, the wall plan on TsMiniPlan, the free camera area. Annotations (.wc4-note) are mockup captions, not app UI. */
(function(){var X=window.WC2;if(!X||X.v4)return;X.v4=1;
X.PIC.azu="assets/wc2_azu.png";
/* the Lab's App tip («Ask me about anything you see») is not part of these screens: hide the screen child that holds it */
var rh=X.rehide;X.rehide=function(){rh();if(ph.dataset.wc2lab){delete ph.dataset.wc2on;[].forEach.call(ph.children,function(c){if(c.id!=="wc2"&&/Fewer tips/.test(c.textContent||""))c.style.display="none"})}else ph.dataset.wc2on="1"};
var hs=document.createElement("style");hs.textContent='[data-wc2on] > :not(.camera):not(.world):not(.wall):not(#wc2):not(#camera){visibility:hidden!important}';document.head.appendChild(hs);
/* kit novo · icon «axes» (Adjust: move, turn and size in 3D) — added to TsIcon with the round */
Object.assign(UI_ICONS,{axes:'<path d="M12 12.5V4M9.6 6.4 12 4l2.4 2.4M12 12.5l7.2 4.2M16.3 18.1l2.9-1.4-.3-3.1M12 12.5l-7.2 4.2M7.7 18.1l-2.9-1.4.3-3.1"/>'});
var css=document.createElement("style");css.textContent=[
'.wc4-pose{position:absolute;border-radius:var(--ts-radius-s);background-size:cover;background-position:center;transform-origin:50% 50%}',
'.wc4-lift{box-shadow:var(--ts-elevation-3)}',
'.wc4-shadow{position:absolute;border-radius:var(--ts-radius-s);background:color-mix(in srgb,var(--ts-ink) 55%,transparent)}',
'.wc4-ghost{opacity:.5;filter:saturate(.35) brightness(1.15);outline:2.5px dashed var(--ts-on-scrim);outline-offset:-1px;box-shadow:0 0 0 1px var(--ts-ink-3)}',
'.wc4-back{filter:saturate(.25) brightness(1.08);opacity:.62}',
'.wc4-x{position:absolute;translate:-50% -50%;opacity:.9;z-index:4}',
'.wc4-fit{position:absolute;translate:-100% -50%;z-index:4}.wc4-fit .ts-btn{box-shadow:var(--ts-elevation-2)}',
'.wc4-note{position:absolute;z-index:6;font:600 11px/1.25 var(--ts-font-body);color:var(--ts-ink);background:var(--ts-glass-panel);padding:2px 7px;border-radius:8px;white-space:nowrap;box-shadow:0 0 0 1px var(--ts-line)}',
'.wc4-svg{position:absolute;inset:0;width:100%;height:100%;overflow:visible;z-index:5}',
'.wc4-svg .ax-x{fill:var(--ts-danger)}.wc4-svg .ax-y{fill:var(--ts-positive)}.wc4-svg .ax-z{fill:var(--ts-accent)}',
'.wc4-svg .ax{fill-opacity:.62;stroke:var(--ts-text-halo);stroke-opacity:.7;stroke-width:1.1;stroke-linejoin:round}',
'.wc4-svg .ax--on{fill-opacity:.95}.wc4-svg .ax-dark{fill:var(--ts-ink);fill-opacity:.18}',
'.wc4-svg .ridge{fill:none;stroke:var(--ts-on-scrim);stroke-opacity:.6;stroke-width:1.6;stroke-linecap:round}',
'.wc4-svg .axis{fill:none;stroke:var(--ts-on-scrim);stroke-width:2;stroke-dasharray:5 5;filter:drop-shadow(0 0 2px var(--ts-ink))}',
'.wc4-svg .move{fill:none;stroke:var(--ts-on-scrim);stroke-width:2.6;stroke-linecap:round;filter:drop-shadow(0 0 2px var(--ts-ink))}',
'.wc4-svg .ring{fill:none;stroke-width:5;stroke-opacity:.6}',
'.wc4-svg .r-x{stroke:var(--ts-danger)}.wc4-svg .r-y{stroke:var(--ts-positive)}.wc4-svg .r-z{stroke:var(--ts-accent)}',
'.wc4-svg .wall{fill:none;stroke:var(--ts-on-scrim);stroke-width:2;stroke-dasharray:2 4}',
'.wc4-handle{position:absolute;translate:-50% -50%;z-index:6}',
/* the visitor's figure: a translucent green figure on a floor disc, a 3D arrow on the floor; glow + pulse */
'.wc4-walk{position:absolute;inset:0;width:100%;height:100%;overflow:visible;z-index:5;pointer-events:none}',
'.wc4-walk .disc{fill:color-mix(in srgb,var(--ts-positive) 22%,transparent);stroke:var(--ts-positive);stroke-width:2;stroke-opacity:.85}',
'.wc4-walk .pulse{fill:none;stroke:var(--ts-positive);stroke-width:2}',
'.wc4-walk .side{fill:color-mix(in srgb,var(--ts-positive) 70%,var(--ts-ink));fill-opacity:.75}',
'.wc4-walk .top{fill-opacity:.82;stroke:var(--ts-on-scrim);stroke-opacity:.75;stroke-width:1.2;stroke-linejoin:round}',
'.wc4-walk .body{stroke:var(--ts-on-scrim);stroke-opacity:.8;stroke-width:1.3}',
'.wc4-walk .glow{filter:drop-shadow(0 0 6px var(--ts-positive)) drop-shadow(0 0 2px var(--ts-positive))}',
'.wc4-walk .step{fill:var(--ts-positive);fill-opacity:.6;stroke:var(--ts-on-scrim);stroke-opacity:.6;stroke-width:1}',
'.wc4-walk .ok{fill:var(--ts-positive);fill-opacity:.9}',
/* the wall plan (TsMiniPlan › Wall): the wall to scale, its places, the visitor's dot and real view cone */
'.wc4-plan{position:absolute;right:10px;width:124px;z-index:5}.wc4-plan .ts-panel{border-radius:var(--ts-radius-l)}',
'.wc4-plan svg{display:block;width:100%;height:auto}',
'.wc4-plan .w{stroke:var(--ts-accent);stroke-width:4.5;stroke-linecap:round}',
'.wc4-plan .pd{fill:var(--ts-ink-3)}.wc4-plan .pd--on{fill:var(--ts-wall-mark);stroke:var(--ts-text-halo);stroke-width:1}',
'.wc4-plan .cone{fill:color-mix(in srgb,var(--ts-ink) 16%,transparent);stroke:var(--ts-ink-2);stroke-width:.8}',
'.wc4-plan .me{fill:var(--ts-accent);stroke:var(--ts-text-halo);stroke-width:1.6}',
'.wc4-plan .sc{stroke:var(--ts-ink-2);stroke-width:1.2}.wc4-plan text{font:600 8px var(--ts-font-body);fill:var(--ts-ink-2)}',
'.wc4-plan .ring{fill:none;stroke:var(--ts-line);stroke-width:1}',
'.wc4-plan small{display:block;text-align:center;font:600 11px/1.2 var(--ts-font-body);color:var(--ts-ink-2);padding:0 0 6px}',
/* the free camera area (the edge rule): its outline as a caption */
'.wc4-area{position:absolute;border:2px dashed var(--ts-wall-mark);border-radius:10px;z-index:4;box-shadow:0 0 0 1px var(--ts-text-halo)}',
'.wc4-area b{position:absolute;left:8px;top:6px;font:600 11px/1.2 var(--ts-font-body);color:var(--ts-ink);background:var(--ts-glass-panel);padding:1px 6px;border-radius:7px}',
'.wc4-red{position:absolute;border:2px solid var(--ts-danger);border-radius:12px;z-index:6}',
/* the AR panels: the question and «wall found» (ArStatusPanelView on TsNotice) */
'#wc2 .wc4-q .ts-message__text{font-weight:700;font-size:16px;line-height:1.3}#wc2 .wc4-q .ts-message__sub{font-weight:600;font-size:11px;letter-spacing:.06em;text-transform:uppercase;color:var(--ts-ink-2);display:block;order:-1}',
'#wc2 .wc4-q .ts-message__text{display:flex;flex-direction:column;gap:2px}',

'.wc4-panelOk{position:absolute;right:10px;left:10px;z-index:7}'
].join("\n");document.head.appendChild(css);

var f1=function(v){return(+v).toFixed(1)};
/* a piece in 3D: r = its rect at the wall, o.rx/ry/rz tilt/turn (deg), o.s scale, o.depth px of shadow offset (in front of the wall) */
X.pose=function(r,pic,o){o=o||{};var s=o.s||1,w=r[2]*s,h=r[3]*s,x=r[0]+r[2]/2-w/2,y=r[1]+r[3]/2-h/2,sh="";
  if(o.depth){var d=o.depth;sh=X.abs([x+d*.55,y+d*.8,w*.96,h*.96],"wc4-shadow","",'filter:blur('+f1(3+d*.15)+'px);opacity:'+f1(Math.max(.35,.75-d*.004))+';transform:perspective(460px) rotateX('+(o.rx||0)+'deg) rotateY('+(o.ry||0)+'deg) rotateZ('+(o.rz||0)+'deg)')}
  var t='perspective(460px) rotateX('+(o.rx||0)+'deg) rotateY('+(o.ry||0)+'deg) rotateZ('+(o.rz||0)+'deg)'+(o.flip?' scaleX(-1)':'');
  return sh+X.abs([x,y,w,h],"wc4-pose"+(o.lift?" wc4-lift":"")+(o.ghost?" wc4-ghost":"")+(o.back?" wc4-back":"")+(o.cls?" "+o.cls:""),(o.corners?'<i class="wc2-corner wc2-corner--tl"></i><i class="wc2-corner wc2-corner--tr"></i><i class="wc2-corner wc2-corner--bl"></i><i class="wc2-corner wc2-corner--br"></i>':""),'background-image:url('+pic+');transform:'+t+';'+(o.st||"")).replace('<div ','<div data-nolabel="1" ')};
X.rs=function(r,s){var w=r[2]*s,h=r[3]*s;return[r[0]+r[2]/2-w/2,r[1]+r[3]/2-h/2,w,h]};
X.xbtn=function(r){return'<span class="wc4-x" style="left:'+(r[0]+4)+'px;top:'+(r[1]+4)+'px">'+X.ib("close",{size:"s"})+'</span>'};
X.fit=function(r){return'<span class="wc4-fit" style="left:'+(r[0]+r[2]+6)+'px;top:'+(r[1]+4)+'px">'+X.C("button",{kind:"tonal",context:"chrome",size:"s",icon:"frame",label:"Fit to place"})+'</span>'};
X.note=function(x,y,t,o){o=o||{};return'<span class="wc4-note" style="left:'+x+'px;top:'+y+'px;'+(o.st||"")+'">'+X.esc(t)+'</span>'};
var svg=function(inner,cls){return'<svg class="'+(cls||"wc4-svg")+'" viewBox="0 0 390 844">'+inner+'</svg>'};
X.svg=svg;
/* a straight 3D arrow a -> b: a slab (dark underside + lit top), tapering shaft, wide head; col x|y|z */
X.ax=function(a,b,col,o){o=o||{};var dx=b[0]-a[0],dy=b[1]-a[1],L=Math.hypot(dx,dy)||1,ux=dx/L,uy=dy/L,nx=-uy,ny=ux,w0=o.w0||4,w1=o.w1||6.5,hw=o.hw||13,hl=o.hl||16;
  var P=function(t,w){return[a[0]+ux*t+nx*w,a[1]+uy*t+ny*w]},q=L-hl;
  var pts=[P(0,w0),P(q,w1),P(q,hw),P(L,0),P(q,-hw),P(q,-w1),P(0,-w0)];var ps=function(z,dd){return z.map(function(p){return f1(p[0]+(dd||0))+","+f1(p[1]+(dd||0)*1.4)}).join(" ")};
  return'<polygon class="ax-dark" points="'+ps(pts,2.2)+'"/><polygon class="ax ax-'+col+(o.on?" ax--on":"")+'" points="'+ps(pts)+'"/><polyline class="ridge" points="'+ps([P(3,w0*.3),P(q-2,w1*.3)])+'"/>'};
/* the Adjust gizmo over a piece r: pairs of axis arrows from its middle (x red, y green, z blue toward the visitor / into the wall) */
X.gizmo=function(r,o){o=o||{};var cx=r[0]+r[2]/2,cy=r[1]+r[3]/2,hx=r[2]/2,hy=r[3]/2,g=14,ext=o.ext||46,on=o.on||"";
  var h=X.ax([cx+hx-30,cy],[cx+hx+ext,cy],"x",{on:on==="x"})+X.ax([cx-hx+30,cy],[cx-hx-ext,cy],"x",{on:on==="x"})+
    X.ax([cx,cy-hy+24],[cx,cy-hy-ext+6],"y",{on:on==="y"})+X.ax([cx,cy+hy-24],[cx,cy+hy+ext-6],"y",{on:on==="y"})+
    X.ax([cx-8,cy+10],[cx-58,cy+62],"z",{on:on==="z",w0:5,w1:8,hw:16,hl:19})+X.ax([cx+8,cy-10],[cx+34,cy-36],"z",{on:on==="z",w0:3,w1:4,hw:9,hl:11});
  return svg(h)+'<span class="wc4-handle" style="left:'+(r[0]+r[2])+'px;top:'+(r[1]+r[3])+'px">'+X.ib("expand",{size:"s",kind:"solid"})+'</span>'+
    '<span class="wc4-handle" style="left:'+(r[0]+r[2])+'px;top:'+r[1]+'px">'+X.ib("turn",{size:"s",kind:"solid"})+'</span>'};
/* the rings option (B): three rotation rings round the piece */
X.rings=function(r){var cx=r[0]+r[2]/2,cy=r[1]+r[3]/2,R=Math.max(r[2],r[3])/2+26;
  return svg('<ellipse class="ring r-z" cx="'+cx+'" cy="'+cy+'" rx="'+R+'" ry="'+R+'"/><ellipse class="ring r-x" cx="'+cx+'" cy="'+cy+'" rx="'+(R*.32)+'" ry="'+R+'"/><ellipse class="ring r-y" cx="'+cx+'" cy="'+cy+'" rx="'+R+'" ry="'+(R*.32)+'"/>')};
/* two fingers dragging the same way (the trackball turn) + the axis they turn about (perpendicular to the drag, through the middle) */
X.drag2=function(p1,p2,d,axis){var mk=function(p){return'<path class="move" d="M'+p[0]+','+p[1]+' l'+d[0]+','+d[1]+'"/><path class="move" d="M'+(p[0]+d[0])+','+(p[1]+d[1])+' l'+f1(-d[0]*.25-d[1]*.18)+','+f1(-d[1]*.25+d[0]*.18)+' M'+(p[0]+d[0])+','+(p[1]+d[1])+' l'+f1(-d[0]*.25+d[1]*.18)+','+f1(-d[1]*.25-d[0]*.18)+'"/>'};
  return svg((axis?'<path class="axis" d="M'+axis[0]+' L'+axis[1]+'"/>':"")+mk(p1)+mk(p2))+X.touch(p1[0],p1[1])+X.touch(p2[0],p2[1])};
/* the wall seen edge on (the side view, B): a dashed line where the wall is */
X.wallLine=function(a,b){return svg('<path class="wall" d="M'+a+' L'+b+'"/>')};

/* the visitor's figure on the floor at (cx, by): dir = the floor bearing (deg: 0 right, 90 back to the visitor, -90 forward to the wall,
   180 left); o.a its pulse frame, o.ok the reached state, o.steps the footsteps option */
var uid=0;
X.walker=function(cx,by,dir,o){o=o||{};var id="wk"+(++uid),RX=46,RY=21,a=(dir||0)*Math.PI/180,fx=Math.cos(a),fz=Math.sin(a);
  var F=function(u,v){var x=fx*u-fz*v,z=fz*u+fx*v;return[cx+x*RX,by+z*RY]},pp=function(z,dy){return z.map(function(p){return f1(p[0])+","+f1(p[1]+(dy||0))}).join(" ")};
  var lite="color-mix(in srgb,var(--ts-positive) 55%,var(--ts-on-scrim))";
  var defs='<defs><linearGradient id="'+id+'g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="'+lite+'" stop-opacity=".92"/><stop offset="1" stop-color="var(--ts-positive)" stop-opacity=".5"/></linearGradient>'+
    '<radialGradient id="'+id+'h" cx=".38" cy=".35" r=".7"><stop offset="0" stop-color="var(--ts-on-scrim)" stop-opacity=".95"/><stop offset=".5" stop-color="'+lite+'" stop-opacity=".9"/><stop offset="1" stop-color="var(--ts-positive)" stop-opacity=".6"/></radialGradient></defs>';
  var h=defs+'<ellipse class="pulse" cx="'+cx+'" cy="'+by+'" rx="'+(RX*1.4)+'" ry="'+(RY*1.4)+'" style="stroke-opacity:'+(o.pa!=null?o.pa:.35)+'"/><ellipse class="disc glow'+(o.ok?" ok":"")+'" cx="'+cx+'" cy="'+by+'" rx="'+RX+'" ry="'+RY+'"/>';
  var fig="";if(!o.noFig){var top=by-50,bt=by-3;fig='<g class="glow" style="opacity:'+(o.ok?.5:.85)+'"><path class="body" fill="url(#'+id+'g)" d="M'+(cx-11)+','+bt+' L'+(cx-11)+','+(top+21)+' Q'+(cx-11)+','+(top+13)+' '+(cx-3)+','+(top+13)+' L'+(cx+3)+','+(top+13)+' Q'+(cx+11)+','+(top+13)+' '+(cx+11)+','+(top+21)+' L'+(cx+11)+','+bt+' Q'+cx+','+(bt+4)+' '+(cx-11)+','+bt+' Z"/><circle class="body" fill="url(#'+id+'h)" cx="'+cx+'" cy="'+(top+4)+'" r="8.5"/></g>'}
  var arr="";if(o.steps){for(var i=0;i<3;i++){var c=F(1.1+i*.85,(i%2?.25:-.25)),sc=1-.08*i;arr+='<ellipse class="step glow" cx="'+f1(c[0])+'" cy="'+f1(c[1])+'" rx="'+f1(9*sc)+'" ry="'+f1(5.5*sc)+'" transform="rotate('+f1(Math.atan2(fz*RY,fx*RX)*180/Math.PI)+' '+f1(c[0])+' '+f1(c[1])+')" style="fill-opacity:'+(.8-.2*i)+'"/>'}}
  else if(!o.ok&&dir!=null){var u0=fz<-.5?.85:.55,ar=[F(u0,.2),F(1.5,.22),F(1.5,.52),F(2.3,0),F(1.5,-.52),F(1.5,-.22),F(u0,-.2)];
    arr='<polygon class="side" points="'+pp(ar,5)+'"/><polygon class="top glow" fill="url(#'+id+'g)" points="'+pp(ar)+'"/>'}
  /* a HUD, not a scene: the arrow always reads over the figure; the figure fades a little when the arrow runs behind it (to the wall) */
  h+=(fz<-.3?fig.replace('opacity:.85','opacity:.6'):fig)+arr;
  if(o.ok)h+='<path d="M'+(cx-9)+','+(by-1)+' l6,5 l12,-10" fill="none" stroke="var(--ts-on-scrim)" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>';
  return'<svg class="wc4-walk" viewBox="0 0 390 844" style="'+(o.a!=null?'opacity:'+o.a:'')+'">'+h+'</svg>'};
/* the floor target (option C): a ring on the real floor ahead where to stand, a ghost of the figure on it */
X.floorSpot=function(cx,by,s){return'<svg class="wc4-walk" viewBox="0 0 390 844"><ellipse class="pulse" cx="'+cx+'" cy="'+by+'" rx="'+(80*s)+'" ry="'+(22*s)+'" style="stroke-opacity:.4"/><ellipse class="disc glow" cx="'+cx+'" cy="'+by+'" rx="'+(58*s)+'" ry="'+(16*s)+'"/></svg>'};

/* the wall plan (TsMiniPlan › Wall), top-right under the head: wall-up (B: heading-up). me = [x,y] in 0..100, h = heading deg (0 up),
   fov the camera's real horizontal field of view; scale bar 1 m = 14 units */
X.plan=function(top,me,h,o){o=o||{};var fov=o.fov||62,L=34,rot=o.rot||0,a0=(h-fov/2-90)*Math.PI/180,a1=(h+fov/2-90)*Math.PI/180;
  var cone='<path class="cone" d="M'+me[0]+','+me[1]+' L'+f1(me[0]+L*Math.cos(a0))+','+f1(me[1]+L*Math.sin(a0))+' A'+L+','+L+' 0 0 1 '+f1(me[0]+L*Math.cos(a1))+','+f1(me[1]+L*Math.sin(a1))+' Z"/>';
  var wall='<g transform="rotate('+rot+' '+me[0]+' '+me[1]+')"><line class="w" x1="16" y1="16" x2="84" y2="16"/>'+[24,38,52,66,78].map(function(x,i){return'<circle class="pd'+(i===1?" pd--on":"")+'" cx="'+x+'" cy="'+(i===1?22.5:22)+'" r="'+(i===1?3.6:2.2)+'"/>'}).join("")+'</g>';
  var s='<svg viewBox="0 0 100 100">'+(o.ringed?'<circle class="ring" cx="50" cy="50" r="46"/>':"")+wall+cone+'<circle class="me" cx="'+me[0]+'" cy="'+me[1]+'" r="4.6"/><line class="sc" x1="10" y1="92" x2="24" y2="92"/><text x="27" y="94.5">1 m</text></svg>';
  return'<div class="wc4-plan" style="top:'+top+'px">'+X.C("panel",{kind:"glass",bare:true,html:s+(o.words?'<small>'+X.esc(o.words)+'</small>':"")})+'</div>'};
/* the bearing arc (option C of the plan): an arc on a ring round the figure's disc, toward the wall */
X.arc=function(cx,by,deg,o){var R=70,ry=24,a0=(deg-28)*Math.PI/180,a1=(deg+28)*Math.PI/180;
  return'<svg class="wc4-walk" viewBox="0 0 390 844"><ellipse cx="'+cx+'" cy="'+by+'" rx="'+R+'" ry="'+ry+'" fill="none" stroke="var(--ts-on-scrim)" stroke-opacity=".55" stroke-width="2"/><path d="M'+f1(cx+R*Math.cos(a0))+','+f1(by+ry*Math.sin(a0))+' A'+R+','+ry+' 0 0 1 '+f1(cx+R*Math.cos(a1))+','+f1(by+ry*Math.sin(a1))+'" fill="none" stroke="var(--ts-accent)" stroke-width="7" stroke-linecap="round" style="filter:drop-shadow(0 0 4px var(--ts-accent))"/></svg>'};
X.area=function(r,label){return X.abs(r,"wc4-area",label?'<b>'+X.esc(label)+'</b>':"")};
X.red=function(r){return X.abs(r,"wc4-red","")};

/* the lost wall's question (ArStatusPanelView on TsNotice Stack): the ideal action is the message; two soft answers with icons */
X.ask=function(top,o){o=o||{};return'<div class="wc2-abs wc4-q'+(o.tiles?" wc2b-tiles":"")+'" style="left:10px;right:10px;top:'+top+'px">'+X.C("message",{form:"banner",icon:"scan",stack:true,text:o.text||"Point your phone at the wall to see everything again.",sub:o.sub==null?"Wall lost":o.sub,actions:[{label:"Continue as you are",kind:"tonal",icon:"check"},{label:"Continue on screen",kind:"tonal",icon:"onScreen"}]})+'</div>'};
/* «wall found»: the AR panel, status ok, OK to close; it goes by itself after ~4 s */
X.found=function(top){return'<div class="wc4-panelOk" style="top:'+top+'px">'+X.C("message",{form:"system",tone:"ok",icon:"check",text:"Wall found. AR is working again.",actions:["OK"]})+'</div>'};
X.CMD4=[{icon:"eye"},"sparkles","|",{icon:"axes"},"expand"];
X.CMD4on=[{icon:"eye"},"sparkles","|",{icon:"axes",kind:"main"},"expand"];
X.CMD8=[{icon:"eye"},"sparkles","|",{icon:"navArrow"},{icon:"turn"},{icon:"expand"},{icon:"frame"},{icon:"close"}];
})();
