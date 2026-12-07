/* OT4 part B (page only): AT-34 the 2→4 m deformation interpolated with distance + the 4 m burst into the small panel, AT-35/36/38
   the small off-direction panel (gold ring, screen-edge glow, arrow at the bottom-left, two arrow styles), AT-37 option D (tilt +
   deformation), AT-39 the Playful edge glow blinking with the arrow. On top of inject6.js (OT4). */
(function(){if(!window.OT4||OT4.b)return;var O=OT4,O3=OT3,Q=OT2;O.b=1;
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};
var hf=function(root){if(typeof handFit==="function")handFit(root)};
var lerp=function(a,b,t){return a+(b-a)*t};
var SL=O3.slotsR.slice(),PK=[{x:86,y:-70},{x:104,y:-22},{x:100,y:26},{x:80,y:70}],PIC0=O3.picR,PICK={x:-58,y:-80};
var R6=O.reset;O.reset=function(){R6();O.fr=2;O.arrow="b";O.freeTurn=0;O.t=0};O.fr=2;O.arrow="b";
var FR=["o0","o1","o2"];
/* the balloon under water always turns so its base sits on the line (the main balloon's turn is not capped while it is pulled) */
var QT=Q.turn;Q.turn=function(C,P,lim){return QT(C,P,O.freeTurn&&lim<40?95:lim)};

/* the screen-edge cue: a gold glow along the edge on the marker's side + the soft arrow chip. Premium steady; Playful blinks, the
   glow and the arrow on the same frame (AT-39) */
O.edge=function(y,pf,fr){var L=Q.layers(),c=pf?FR[fr]:"o2";
  L.hi.insertAdjacentHTML("beforeend",'<span class="ot4-x ot4-glow '+c+'" style="top:'+F(y-170)+'px"></span><span class="ot4-x ot3-ea '+c+'" style="top:'+F(y-17)+'px"><span class="ot3-chv"><svg viewBox="0 0 24 24"><path d="M7 14.5l5-5 5 5" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"/></svg></span></span>')};

/* AT-34 the pull, interpolated with the distance on the wall from the anchor: t = 0 at ~2 m → 1 at ~4 m. Premium: the panel
   flattens against the edge (x scale 1 → 0.74) with shock waves growing with t; Playful: the bunch packs (slots → packed), the line
   goes taut, the main balloon turns its base onto the line. v "d" (AT-37): the same plus the base tilting toward the marker */
O.def=function(t,v){var f=ph.querySelector(".tap-float");if(!f)return"no float";var pf=playful(),A0=Q.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y},off=700+90*t;O.t=t;
  Q.Aov={x:A0.x-off,y:A0.y};O3.on=1;ph.classList.add("ot3-on","ot3-aw-squeeze");
  var b=RB(f.querySelector(".tcp-bunch__core")||f.querySelector(".tcp-body")||f);Q.shift={x:(pf?50:30)-b.x,y:0};Q.cm=lerp(4.2,2.4,t);
  if(pf){O3.slotsR=SL.map(function(s,i){return{x:lerp(s.x,PK[i].x,t),y:lerp(s.y,PK[i].y,t)}});O3.picR={x:lerp(PIC0.x,PICK.x,t),y:lerp(PIC0.y,PICK.y,t)};O.freeTurn=1;
    f.style.transformOrigin="0% 50%";f.style.scale=F(1-.3*t)+" "+F(1-.14*t)}
  else{f.style.transformOrigin="0% 50%";f.style.scale=F(1-.36*t)+" "+F(1-.05*t)}
  if(v==="d"){f.style.transformOrigin="50% 0%";f.style.rotate=F(4+9*t)+"deg";f.style.skew=F(-3*t)+"deg 0deg"}
  var r=O.open(),L=Q.layers(),fb=RB(f.querySelector(".tcp-body")||f.querySelector(".tcp-bunch__core")||f),cy=fb.y+fb.h/2;
  O.edge(Math.max(170,Math.min(650,cy+40)),pf,O.fr);
  var h="",gm=css("--ts-wall-mark"),ink=css("--ts-ink");
  if(!pf){for(var i=0;i<1+Math.round(2*t+0.4);i++){var R=14+i*15+10*t,X0=fb.x-2;h+='<path d="M'+F(X0)+" "+F(cy-R*1.9)+" Q"+F(X0+R)+" "+F(cy)+" "+F(X0)+" "+F(cy+R*1.9)+'" fill="none" stroke="'+gm+'" stroke-width="'+F(3.2-i*.7)+'" opacity="'+F((.5+.4*t)-i*.2)+'" stroke-linecap="round"/>'}}
  else{var n=Math.round(1+3*t);for(var j=0;j<n;j++){var bx=fb.x+20+((j*37)%60),by=fb.y+fb.h*0.9-j*26,rr=3+(j%3)*2;h+='<circle cx="'+F(bx)+'" cy="'+F(by)+'" r="'+rr+'" fill="none" stroke="'+ink+'" stroke-width="1.6" opacity=".7"/>'}}
  L.hi.insertAdjacentHTML("beforeend",'<svg class="ot4-x ot3-rip" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'">'+h+"</svg>");
  return r};

/* the arrows of the small panel: a, the previous flat gold arrow; b, the cartoon 3D arrow (thick extrusion, white rim, gloss) */
var ARW=function(k){var gm=css("--ts-wall-mark");if(k==="a")return'<svg viewBox="0 0 64 44"><path d="M4 22 L28 4 L28 14 L60 14 L60 30 L28 30 L28 40 Z" fill="'+gm+'" stroke="#5a3d05" stroke-width="2.2" stroke-linejoin="round"/><path d="M9 21 L26 8 L26 16 L57 16 L57 19 L26 19" fill="none" stroke="rgba(255,255,255,.7)" stroke-width="2" stroke-linejoin="round"/></svg>';
  return'<svg viewBox="0 0 76 58"><defs><linearGradient id="o4ag" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#FFF0B8"/><stop offset=".45" stop-color="'+gm+'"/><stop offset="1" stop-color="#C98A10"/></linearGradient></defs>'+
    '<path d="M6 30 L34 7 L34 18 L70 18 L70 40 L34 40 L34 51 Z" transform="translate(3 6)" fill="#7a4d06" stroke="#3d2602" stroke-width="2.4" stroke-linejoin="round"/>'+
    '<path d="M6 30 L34 7 L34 18 L70 18 L70 40 L34 40 L34 51 Z" fill="url(#o4ag)" stroke="#fff" stroke-width="5" stroke-linejoin="round" paint-order="stroke"/>'+
    '<path d="M6 30 L34 7 L34 18 L70 18 L70 40 L34 40 L34 51 Z" fill="none" stroke="#3d2602" stroke-width="2.2" stroke-linejoin="round"/>'+
    '<path d="M13 28 L31 13.5 L31 21 L66 21 L66 25 L30 25" fill="none" stroke="rgba(255,255,255,.85)" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg>'};
var photo=function(f){var bg="";[].some.call(f.querySelectorAll("*"),function(e){var s=getComputedStyle(e).backgroundImage;if(s&&s.indexOf("url(")===0){bg=s;return true}});return bg.replace(/"/g,"'")};
/* AT-35/36/38: the small panel at ~4 m. Premium: hugs the screen edge (flat left side), gold ring + glow, the arrow overlaps its
   lower-left end; steady edge glow. Playful: the hand pill, the arrow lower, over the bottom face, blinking (fade) with the glow */
O.small=function(arw,fr){var f=ph.querySelector(".tap-float");if(!f)return"no float";var pf=playful(),A0=Q.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y};
  Q.Aov={x:A0.x-790,y:A0.y};O3.on=1;ph.classList.add("ot3-on");var bg=photo(f);f.style.visibility="hidden";var L=Q.layers();[].forEach.call(L.lo.querySelectorAll("g"),function(g){g.innerHTML=""});[].forEach.call(ph.querySelectorAll(".tcp-line,.tap-tail,.wp-line,.ts-leash"),function(e){e.style.visibility="hidden"});L.hi.innerHTML="";
  var y=Math.max(190,Math.min(600,A0.y-140)),k=arw||O.arrow,c=pf?FR[fr==null?O.fr:fr]:"o2";
  L.hi.insertAdjacentHTML("beforeend",'<span class="ot4-x ot4-glow '+c+'" style="top:'+F(y-130)+'px"></span>'+
    '<div class="ot4-x ot4-sm ts-tile'+(pf?" ot4-sm--pf":"")+'" style="top:'+F(y)+'px"><span class="ot2-cta__pic" style="background-image:'+bg+'"></span><span class="ot2-cta__t"><b>The Ribeira Palace</b><i>4 m · turn left</i></span></div>'+
    '<span class="ot4-x ot4-arw ot4-arw--'+k+(pf?" ot4-arw--pf "+c:"")+'" style="top:'+F(y+(pf?30:22))+'px">'+ARW(k)+"</span>");
  hf(L.hi);O.navCta();return"small"};

/* AT-34 the burst at 4 m. Premium a (rec.): a burst of light at the panel, then a quick S flight of the shrunk card into the small
   panel; b: Shrink away straight to the edge. Playful a (rec.): the balloon pops (Pop), a small balloon flies an S like a loose
   balloon and lands in the small panel; b: a splash of bubbles. frame 0 burst · 1 flight · 2 landed (= O.small) */
O.burst=function(fr,v){var pf=playful();if(fr===2)return O.small();
  if(fr===0){var r=O.def(1);var f=ph.querySelector(".tap-float"),L=Q.layers(),fb=RB(f.querySelector(".tcp-bunch__core")||f.querySelector(".tcp-body")||f),C={x:fb.x+fb.w/2,y:fb.y+fb.h/2},gm=css("--ts-wall-mark"),h="";
    if(v==="b"){f.style.transformOrigin="0% 50%";f.style.scale=pf?".35":".3 .5";f.style.opacity=".75";return"shrink"}
    if(!pf){for(var i=0;i<14;i++){var a=i/14*Math.PI*2,r1=30,r2=i%2?120:170;h+='<path d="M'+F(C.x+Math.cos(a)*r1)+" "+F(C.y+Math.sin(a)*r1)+" L"+F(C.x+Math.cos(a+.07)*r2)+" "+F(C.y+Math.sin(a+.07)*r2)+" L"+F(C.x+Math.cos(a-.07)*r2)+" "+F(C.y+Math.sin(a-.07)*r2)+'Z" fill="url(#o4rg)"/>'}
      L.hi.insertAdjacentHTML("beforeend",'<svg class="ot4-x ot4-fx" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'"><defs><radialGradient id="o4rg" cx="'+F(C.x)+'" cy="'+F(C.y)+'" r="170" gradientUnits="userSpaceOnUse"><stop offset="0" stop-color="#fff" stop-opacity=".95"/><stop offset=".4" stop-color="'+gm+'" stop-opacity=".75"/><stop offset="1" stop-color="'+gm+'" stop-opacity="0"/></radialGradient><radialGradient id="o4core"><stop offset="0" stop-color="#fff"/><stop offset=".5" stop-color="#fff" stop-opacity=".85"/><stop offset="1" stop-color="'+gm+'" stop-opacity="0"/></radialGradient></defs>'+h+'<circle cx="'+F(C.x)+'" cy="'+F(C.y)+'" r="95" fill="url(#o4core)"/></svg>');f.style.opacity=".55"}
    else{var ink=css("--ts-ink"),pts=[];for(var j=0;j<20;j++){var a2=j/20*Math.PI*2,rr=j%2?58:112;pts.push(F(C.x+Math.cos(a2)*rr)+","+F(C.y+Math.sin(a2)*rr*0.9))}
      var shreds="";for(var s=0;s<7;s++){var a3=s/7*Math.PI*2+.3,d=135+(s%3)*14;shreds+='<path d="M'+F(C.x+Math.cos(a3)*d)+" "+F(C.y+Math.sin(a3)*d)+" q6 -8 12 0 t12 0\" fill=\"none\" stroke=\""+css("--ts-mat-balloon")+'" stroke-width="5" stroke-linecap="round" transform="rotate('+F(a3*57)+" "+F(C.x+Math.cos(a3)*d)+" "+F(C.y+Math.sin(a3)*d)+')"/>'}
      if(v==="b"){shreds="";pts=null;for(var u=0;u<16;u++){var bx=C.x-90+(u*53)%180,by=C.y-100+(u*71)%200,br=6+(u%4)*5;shreds+='<circle cx="'+F(bx)+'" cy="'+F(by)+'" r="'+br+'" fill="rgba(255,255,255,.35)" stroke="'+ink+'" stroke-width="2"/>'}}
      L.hi.insertAdjacentHTML("beforeend",'<svg class="ot4-x ot4-fx" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'">'+(pts?'<polygon points="'+pts.join(" ")+'" fill="'+gm+'" stroke="'+ink+'" stroke-width="3" stroke-linejoin="round"/><polygon points="'+pts.map(function(p){var q=p.split(",");return F(C.x+(q[0]-C.x)*.55)+","+F(C.y+(q[1]-C.y)*.55)}).join(" ")+'" fill="#fff"/><text x="'+F(C.x)+'" y="'+F(C.y+11)+'" text-anchor="middle" font-size="34" font-weight="900" fill="'+ink+'" font-family="var(--ts-font-display,inherit)">POP!</text>':"")+shreds+"</svg>");
      f.style.opacity=v==="b"?".35":".18"}
    return"burst"}
  /* frame 1: the flight. The panel is gone; the shrunk card (Premium) or a small balloon (Playful) on an S path toward the edge, with a fading trail */
  var f2=ph.querySelector(".tap-float"),A0=Q.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y},bg=photo(f2);O.def(1);var fb2=RB(f2.querySelector(".tcp-bunch__core")||f2.querySelector(".tcp-body")||f2);f2.style.visibility="hidden";
  var L2=Q.layers();L2.lo.querySelector(".ot2-g").innerHTML="";L2.hi.innerHTML="";var P0={x:fb2.x+fb2.w/2,y:fb2.y+fb2.h/2},yE=Math.max(190,Math.min(600,A0.y-140))+24,P3={x:60,y:yE};
  var c1={x:P0.x+90,y:P0.y+120},c2={x:P3.x+40,y:P3.y-160},ptAt=function(t){var u=1-t;return{x:u*u*u*P0.x+3*u*u*t*c1.x+3*u*t*t*c2.x+t*t*t*P3.x,y:u*u*u*P0.y+3*u*u*t*c1.y+3*u*t*t*c2.y+t*t*t*P3.y}};
  var d="M"+F(P0.x)+" "+F(P0.y)+" C"+F(c1.x)+" "+F(c1.y)+" "+F(c2.x)+" "+F(c2.y)+" "+F(P3.x)+" "+F(P3.y),gm2=css("--ts-wall-mark"),M=ptAt(.62),ghosts="";
  [.3,.42,.52].forEach(function(t,i){var g=ptAt(t);ghosts+=pf?'<circle cx="'+F(g.x)+'" cy="'+F(g.y)+'" r="'+(6+i*3)+'" fill="'+gm2+'" opacity="'+F(.25+i*.15)+'"/>':'<rect x="'+F(g.x-26)+'" y="'+F(g.y-12)+'" width="52" height="24" rx="12" fill="#fff" opacity="'+F(.18+i*.14)+'"/>'});
  L2.hi.insertAdjacentHTML("beforeend",'<svg class="ot4-x ot4-fx" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'"><path d="'+d+'" fill="none" stroke="'+gm2+'" stroke-width="4" stroke-dasharray="2 9" stroke-linecap="round" opacity=".9"/>'+ghosts+"</svg>"+
    (pf?'<span class="ot4-x ot4-fly ot4-fly--pf" style="left:'+F(M.x)+'px;top:'+F(M.y)+'px"><svg viewBox="0 0 40 64" width="40" height="64"><path d="M20 3 C33 3 37 14 36 22 C35 32 26 40 21.5 43 L18.5 43 C14 40 5 32 4 22 C3 14 7 3 20 3 Z" fill="'+css("--ts-mat-balloon")+'" stroke="'+css("--ts-ink")+'" stroke-width="2.6" stroke-linejoin="round"/><path d="M11 13 Q15 7 22 7" fill="none" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".9"/><path d="M17 43 L23 43 L24.5 47 L15.5 47 Z" fill="'+css("--ts-ink")+'"/><path d="M20 47 q-6 6 0 10 t0 6" fill="none" stroke="'+css("--ts-ink")+'" stroke-width="1.8"/></svg></span>':
      '<div class="ot4-x ot4-fly ot4-sm" style="left:'+F(M.x)+'px;top:'+F(M.y)+'px;scale:.72"><span class="ot2-cta__pic" style="background-image:'+bg+'"></span><span class="ot2-cta__t"><b>The Ribeira Palace</b></span></div>')+
    '<span class="ot4-x ot4-glow o1" style="top:'+F(yE-150)+'px"></span>');
    O.navCta();return"flight"};

var st=document.createElement("style");st.id="ot4bcss";st.textContent=[
 ".ot4-glow{position:absolute;left:0;z-index:6;width:30px;height:340px;background:radial-gradient(ellipse at 0% 50%,color-mix(in srgb,var(--ts-wall-mark) 90%,transparent) 0%,color-mix(in srgb,var(--ts-wall-mark) 35%,transparent) 45%,transparent 72%);pointer-events:none}",
 ".ot4-sm{position:absolute;left:0;z-index:7;display:flex;align-items:center;gap:8px;padding:6px 16px 6px 34px;border-radius:0 999px 999px 0;background:var(--ts-sheet-open);color:var(--ts-ink);box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 18px 6px color-mix(in srgb,var(--ts-wall-mark) 58%,transparent),0 6px 14px rgba(0,0,0,.25)}",
 ".ot4-sm.ts-tile{position:absolute!important;display:flex!important;margin:0!important;min-height:0!important;width:auto!important;max-width:none!important}",
 ".ot4-sm .ot2-cta__t{color:var(--ts-ink)}.ot4-sm .ot2-cta__t i{color:var(--ts-ink-2,var(--ts-ink))}.ot4-sm .ot2-cta__pic{box-shadow:0 0 0 2px var(--ts-wall-mark)}",
 ".ot4-sm--pf{border:var(--ts-outline-width) solid transparent;background:transparent;border-image:var(--hand-up);--hand:pill;--hand-face:var(--ts-sheet-open);--hand-lip:var(--ts-lip-m);--hand-volume:on;box-shadow:none;filter:drop-shadow(0 0 2px #fff) drop-shadow(0 0 6px var(--ts-wall-mark)) drop-shadow(0 0 13px var(--ts-wall-mark));left:-6px;padding-left:40px!important}",
 ".ot4-arw{position:absolute;left:-4px;z-index:8;width:52px;height:38px;filter:drop-shadow(0 0 6px var(--ts-wall-mark))}.ot4-arw svg{width:100%;height:100%}.ot4-arw--b{width:58px;height:44px}",
 ".ot4-arw--pf{left:2px}.ot4-arw--pf.o0{opacity:.3}.ot4-arw--pf.o1{opacity:.65}",
 ".ot4-glow.o0{opacity:.25}.ot4-glow.o1{opacity:.6}",
 ".ot4-fx{position:absolute;left:0;top:0;z-index:7;overflow:visible;pointer-events:none}",
 ".ot4-fly{position:absolute;z-index:8;translate:-50% -50%}.ot4-fly--pf{width:40px;height:64px;rotate:-22deg;filter:drop-shadow(0 0 8px var(--ts-wall-mark))}",
 ".ot4-fly.ot4-sm{left:auto;border-radius:999px;padding:5px 12px 5px 5px}"
].join("\n");document.head.appendChild(st)})();""
