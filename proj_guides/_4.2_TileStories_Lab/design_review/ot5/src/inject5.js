/* OT3 part B (page only): OT-72 the Playful Sub-row variations, AT-27..31 pointing away, OT-73 fixes. On top of inject4.js. */
(function(){if(!window.OT3||OT3.b)return;var O=OT3,Q=OT2;O.b=1;
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};
var hf=function(root){if(typeof handFit==="function")handFit(root)};
var CHV='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M7 14.5l5-5 5 5" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/></svg>';
/* the Playful Sub-row is drawn here (OT-72), so OT2's radial stays off */
var QS=Q.subrow;Q.subrow=function(f,L){if(O.on&&playful())return;return QS(f,L)};
var subsOf=function(){return[].slice.call(ph.querySelectorAll(".tapc .ts-subrow__subs .ts-btn,.tapc .ts-subrow__subs .ts-chip")).map(function(s){var i=s.querySelector(".ts-icon");return{ic:i?i.outerHTML:"",tx:(s.textContent||"").trim()}})};
var cbtn=function(s){return'<span class="ot3-sb"><span class="ot3-sb__i">'+s.ic+'</span><span class="ot3-sb__t">'+s.tx+"</span></span>"};
/* OT-72 variants. a Column: a painted column with a soft outline beside Media, the bunch steps left to make room. b Fan: compact
   balloons fall from Media on short strings in a fan. c Scroll: a parchment unrolls down from Media, z above the other balloons, the
   types on it, a soft chevron on its top roll. d Strip: the Sub-row's Row layout as a painted strip under the main balloon */
O.subB=function(f){var v=O.subV||"c",L=Q.layers(),hi=L.hi,subs=subsOf(),md=ph.querySelector('.tapc [data-tapact="media"] .ts-ibtn__disc');if(!md)return;
  ph.classList.add("ot2-sub-b","ot3-sb-"+v);var M=RB(md),Mc={x:M.x+M.w/2,y:M.y+M.h/2},h="",W=ph.offsetWidth;
  if(v==="a"){var x0=W-84,y0=Math.max(150,Mc.y-120),hh=subs.length*58+34;
    h='<div class="ot3-x ot3-col ot3-paper ts-tile" style="left:'+F(x0)+'px;top:'+F(y0)+'px;width:76px;height:'+hh+'px"><button class="ot3-chev2" aria-label="Close Media">'+CHV+"</button>"+subs.map(cbtn).join("")+"</div>"}
  if(v==="b"){subs.forEach(function(s,i){var a=(118+i*30)*Math.PI/180,R=92,P={x:Mc.x+R*Math.cos(a)*0.9,y:Mc.y+20+R*Math.sin(a)};
      h+='<svg class="ot3-x ot3-str" width="'+W+'" height="'+ph.offsetHeight+'"><path d="M'+F(Mc.x)+" "+F(Mc.y+M.h/2)+" Q"+F((Mc.x+P.x)/2+8)+" "+F(P.y-10)+" "+F(P.x)+" "+F(P.y-20)+'" fill="none" stroke="'+css("--ts-ink")+'" stroke-width="1.6"/></svg>'+
        '<span class="ot3-x ot3-fan ot3-paper ts-tile" style="left:'+F(P.x)+'px;top:'+F(P.y)+'px">'+cbtn(s)+"</span>"})}
  if(v==="c"){var w=124,xL=Math.min(W-w-6,Mc.x-w/2),yT=Mc.y+M.h*0.45,hh2=subs.length*54+18;
    h='<div class="ot3-x ot3-scroll" style="left:'+F(xL)+'px;top:'+F(yT)+'px;width:'+w+'px">'+
      '<span class="ot3-roll ot3-paper ts-tile"><button class="ot3-chev2" aria-label="Close Media">'+CHV+'</button></span>'+
      '<span class="ot3-sheet ot3-paper ts-tile" style="height:'+hh2+'px">'+subs.map(cbtn).join("")+'</span><span class="ot3-roll ot3-roll--b ot3-paper ts-tile"></span></div>'}
  if(v==="d"){var core=RB(f.querySelector(".ot2-ball")||f),y=core.y+core.h+18,w2=Math.min(W-16,subs.length*78+40),x=Math.max(8,Math.min(W-w2-8,core.x+core.w/2-w2/2));
    h='<div class="ot3-x ot3-strip ot3-paper ts-tile" style="left:'+F(x)+'px;top:'+F(y)+'px;width:'+w2+'px">'+subs.map(cbtn).join("")+'<button class="ot3-chev2" aria-label="Close Media">'+CHV+"</button></div>"}
  hi.insertAdjacentHTML("beforeend",h);hf(hi)};
var QO=O.open;O.open=function(){if(playful()&&O.subV==="a"&&ph.querySelector('.tapc [data-tapact="media"][aria-expanded="true"]'))Q.shift={x:-100,y:64};return QO()};

/* AT-27..30 pointing away: the camera pans (OT2.pan), the panel keeps on the screen and leans to the marker's side */
Q.OFF.squeeze=745;Q.OFF.away=790;
var arrow3d=function(cls,y){return'<span class="ot3-x ot3-a3 '+(cls||"")+'" style="top:'+F(y)+'px"><svg viewBox="0 0 64 44"><defs><linearGradient id="a3g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#FFE7A3"/><stop offset=".5" stop-color="'+css("--ts-wall-mark")+'"/><stop offset="1" stop-color="#B07A12"/></linearGradient></defs>'+
  '<path d="M4 22 L28 4 L28 14 L60 14 L60 30 L28 30 L28 40 Z" transform="translate(2 4)" fill="rgba(0,0,0,.28)"/><path d="M4 22 L28 4 L28 14 L60 14 L60 30 L28 30 L28 40 Z" fill="url(#a3g)" stroke="#5a3d05" stroke-width="2" stroke-linejoin="round"/>'+
  '<path d="M8 21 L27 7 L27 16 L58 16 L58 20 L27 20" fill="none" stroke="rgba(255,255,255,.75)" stroke-width="2" stroke-linejoin="round"/></svg></span>'};
var R0=O.reset,SL0=O.slotsR.slice(),PC0=O.picR;O.reset=function(){R0();Q.cm=6;O.slotsR=SL0.slice();O.picR=PC0;O.fr=2;ph.className=ph.className.replace(/ot3-(aw|sb)-\w+/g,"")};
O.fr=2;/* the blink frame: 0 dim, 1 mid, 2 lit */
O.away=function(state,v){var f=ph.querySelector(".tap-float");if(!f)return"no float";var pf=playful(),A0=Q.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y},off=Q.OFF[state],A={x:A0.x-off,y:A0.y};
  Q.Aov=A;O.on=1;ph.classList.add("ot3-on","ot3-aw-"+state);var b=RB(f.querySelector(".tcp-bunch__core")||f.querySelector(".tcp-body")||f);
  var dx=(state==="squeeze"?30:12)-b.x;if(pf)dx+=state==="squeeze"?20:40;Q.shift={x:dx,y:0};
  var yA=Math.max(170,Math.min(640,A.y-150)),L,lit=["o0","o1","o2"][O.fr];
  if(state==="squeeze"){Q.cm=2.6;/* the line pulled taut */
    if(pf){O.slotsR=[{x:86,y:-70},{x:104,y:-22},{x:100,y:26},{x:80,y:70}];O.picR={x:-58,y:-80};f.style.transformOrigin="0% 50%";f.style.scale="0.78 0.9";f.style.rotate="-5deg"}
    else{f.style.transformOrigin="0% 50%";f.style.scale=v==="r"?"0.9":"0.8 1"}
    if(v==="r"){f.style.transformOrigin="50% 0%";f.style.rotate="9deg"}}
  if(state==="edge"&&v==="r"){f.style.transformOrigin="50% 0%";f.style.rotate="7deg"}
  if(state==="away"){f.style.visibility="hidden";L=Q.layers();L.lo.querySelector(".ot2-g").innerHTML="";L.hi.innerHTML="";
    var bg="";[].some.call(f.querySelectorAll("*"),function(e){var s=getComputedStyle(e).backgroundImage;if(s&&s.indexOf("url(")===0){bg=s;return true}});
    var lab='<span class="ot2-cta__pic" style="background-image:'+bg.replace(/"/g,"'")+'"></span><span class="ot2-cta__t"><b>The Ribeira Palace</b><i>4 m · turn left</i></span>';
    if(v==="a")L.hi.insertAdjacentHTML("beforeend",arrow3d(lit,yA+6)+'<div class="ot3-x ot3-lbl ts-tile ot3-lit '+lit+'" style="top:'+F(yA)+'px;left:62px">'+lab+"</div>");
    if(v==="b")L.hi.insertAdjacentHTML("beforeend",'<div class="ot3-x ot3-lbl ts-tile ot3-lit '+lit+'" style="top:'+F(yA)+'px;left:8px"><span class="ot3-chv">'+CHV+"</span>"+lab+"</div>");
    if(v==="c")L.hi.insertAdjacentHTML("beforeend",'<div class="ot3-x ot3-lbl '+lit+'" style="top:'+F(yA)+'px;left:8px;background:var(--ts-accent)"><span class="ot3-chv" style="color:var(--ts-on-accent)">'+CHV+"</span>"+lab+"</div>");
    hf(L.hi);return"away"}
  var r=O.open();L=Q.layers();
  /* the edge arrow (AT-27): a, a soft chip at the screen edge on the marker's side; b, an arrowhead on the line where it leaves the screen; c, a glow along the edge */
  var fbx=RB(f.querySelector(".tcp-body")||f.querySelector(".tcp-bunch__core")||f);A.y=Math.min(A.y,fbx.y+fbx.h+80);
  if(state==="edge"||state==="squeeze"){var g=v==="b"||v==="c"?v:"a";
    if(g==="a")L.hi.insertAdjacentHTML("beforeend",'<span class="ot3-x ot3-ea '+lit+'" style="top:'+F(Math.max(120,Math.min(700,A.y-20)))+'px"><span class="ot3-chv">'+CHV+"</span></span>");
    if(g==="b"){var y2=Math.max(120,Math.min(700,A.y-10));L.hi.insertAdjacentHTML("beforeend",'<span class="ot3-x ot3-eb '+lit+'" style="top:'+F(y2)+'px"><svg viewBox="0 0 30 30"><path d="M4 15 L22 5 L18 15 L22 25 Z" fill="'+css("--ts-wall-mark")+'" stroke="'+css("--ts-ink")+'" stroke-width="1.8" stroke-linejoin="round"/></svg></span>')}
    if(g==="c")L.hi.insertAdjacentHTML("beforeend",'<span class="ot3-x ot3-ec '+lit+'" style="top:'+F(Math.max(80,A.y-200))+'px"></span>')}
  /* AT-28 the collision: Premium, shock-wave ripples from the contact; Playful, the bunch packed together (above), small strain marks */
  if(state==="squeeze"){var fb=RB(f.querySelector(".tcp-body")||f.querySelector(".tcp-bunch__core")||f),cy=fb.y+fb.h/2,h="";
    if(!pf||v==="w"){for(var i=0;i<3;i++){var R=18+i*16;var X0=fb.x-2;h+='<path d="M'+F(X0)+" "+F(cy-R*1.9)+" Q"+F(X0+R)+" "+F(cy)+" "+F(X0)+" "+F(cy+R*1.9)+'" fill="none" stroke="'+css("--ts-wall-mark")+'" stroke-width="'+F(3.4-i*0.8)+'" opacity="'+F(0.85-i*0.25)+'" stroke-linecap="round"/>'}}
    else{[[-30,0],[0,8],[30,0]].forEach(function(o){h+='<path d="M'+F(10)+" "+F(cy+o[0]-6)+" l"+F(10+o[1])+" 6 l"+F(-10-o[1])+' 6" fill="none" stroke="'+css("--ts-ink")+'" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"/>'})}
    L.hi.insertAdjacentHTML("beforeend",'<svg class="ot3-x ot3-rip" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'">'+h+"</svg>")}
  return r};

/* AT-31 guidance patterns from flight sims and 3D games, drawn on the AR screen with the place off to the left (4 m) */
O.nav=function(k){var L=Q.layers(),W=ph.offsetWidth,H=ph.offsetHeight,pf=playful(),gold=css("--ts-wall-mark"),ink=css("--ts-ink"),h="";O.on=1;ph.classList.add("ot3-on");
  if(k==="pip")h='<div class="ot3-x ot3-pip ot3-lit o2" style="top:380px"><svg viewBox="0 0 24 24"><path d="M15 5l-8 7 8 7" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg><b>4 m</b></div>';
  if(k==="ribbon"){var t="";for(var i=-6;i<=6;i++){t+='<span class="ot3-tick'+(i%3?"":" ot3-tick--m")+'" style="left:'+F(W/2-30+i*24)+'px"></span>'}
    h='<div class="ot3-x ot3-rib">'+t+'<span class="ot3-rib__c">N</span><span class="ot3-rib__mk ot3-lit o2"><span class="ot3-chv">'+CHV+'</span>The Ribeira Palace · 4 m</span></div>'}
  if(k==="arrow")h=arrow3d("o2 ot3-a3--big",H-250);
  if(k==="trail"){for(var j=0;j<6;j++){var x=W/2-j*58,y=H-280-Math.sin(j/5*Math.PI)*40,s=1-j*0.11;h+='<span class="ot3-x ot3-dot" style="left:'+F(x)+'px;top:'+F(y)+'px;scale:'+F(s)+';opacity:'+F(1-j*0.1)+'"></span>'}
    h+='<span class="ot3-x ot3-ea o2" style="top:'+F(H-300)+'px"><span class="ot3-chv">'+CHV+"</span></span>"}
  if(k==="glow")h='<span class="ot3-x ot3-ec o2" style="top:120px;height:520px"></span><div class="ot3-x ot3-pip ot3-lit o2" style="top:360px"><svg viewBox="0 0 24 24"><path d="M15 5l-8 7 8 7" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg><b>4 m</b></div>';
  L.hi.insertAdjacentHTML("beforeend",h);hf(L.hi);return k};

var st=document.createElement("style");st.id="ot3bcss";st.textContent=[
 /* the painted paper the Playful variants share (hand generator: box, soft outline) */
 ".ot3-paper{border:var(--ts-outline-width) solid transparent;background:transparent;border-image:var(--hand-up);--hand:box;--hand-r:16px;--hand-face:var(--ts-sheet-open);--hand-lip:var(--ts-lip-m);--hand-lip-col:var(--ts-shadow-hard);--hand-volume:on;--hand-lw:.8;box-sizing:border-box}",
 ".ot3-x.ts-tile{position:absolute!important;margin:0!important;min-height:0!important;max-width:none!important;padding:0}.ot3-scroll .ts-tile{position:relative!important;width:auto!important;margin:0!important;min-height:0!important}.ot3-col.ts-tile{display:flex!important;flex-direction:column!important;align-items:center!important;justify-content:flex-start!important;gap:4px!important;padding:30px 4px 6px!important}.ot3-strip.ts-tile{display:flex!important;padding:6px 30px 6px 8px!important}.ot3-sheet.ts-tile{display:flex!important;flex-direction:column!important;align-items:center!important;justify-content:space-evenly!important;padding:6px 0!important;margin-top:-6px!important}.ot3-roll.ts-tile{display:grid!important;margin:0 -8px!important}.ot3-roll--b.ts-tile{margin:-6px -8px 0!important}.ot3-fan.ts-tile{padding:0!important;display:grid!important;place-items:center!important;width:62px!important;height:62px!important}",
 ".ot3-lbl.ts-tile{display:flex!important;padding:6px 14px 6px 6px!important;width:auto!important}",
 ".ot3-col,.ot3-strip,.ot3-scroll,.ot3-fan{position:absolute;z-index:6}.ot3-col{display:flex;flex-direction:column;align-items:center;padding:30px 4px 6px;gap:4px}",
 ".ot3-sb{display:flex;flex-direction:column;align-items:center;gap:1px;min-width:56px;min-height:46px;justify-content:center;font:800 11px/1.05 var(--ts-font-ui,inherit);color:var(--ts-ink);text-align:center}",
 ".ot3-sb__i .ts-icon{width:22px;height:22px;display:block;color:var(--ts-role-media-ink,var(--ts-ink))}.ot3-sb__i{display:grid;place-items:center;width:34px;height:30px;border-radius:12px;background:var(--ts-role-media)}",
 ".ot3-chev2{border:0;background:none;padding:0;width:34px;height:22px;display:grid;place-items:center;color:color-mix(in srgb,var(--ts-ink) 45%,transparent)}.ot3-chev2 svg{width:20px;height:20px}",
 ".ot3-col .ot3-chev2{position:absolute;top:4px;left:50%;translate:-50% 0}",
 ".ot3-fan{translate:-50% -50%;padding:4px;--hand:circle}.ot3-str{position:absolute;left:0;top:0;z-index:5;overflow:visible}",
 ".ot3-scroll{display:flex;flex-direction:column;align-items:stretch}.ot3-roll{display:grid;place-items:center;height:26px;margin:0 -8px;--hand:pill;--hand-face:var(--ts-mat-balloon);position:relative;z-index:2}",
 ".ot3-roll--b{height:20px;margin-top:-6px}.ot3-sheet{display:flex;flex-direction:column;align-items:center;justify-content:space-evenly;margin-top:-6px;--hand-lip:0;--hand-r:6px;padding:6px 0}",
 ".ot3-strip{display:flex;align-items:center;justify-content:space-around;padding:6px 30px 6px 8px;--hand-r:22px}.ot3-strip .ot3-chev2{position:absolute;right:2px;top:50%;translate:0 -50%;rotate:-90deg}",
 /* the lit gold of the CTA style (AT-25) on guidance pieces, with the blink frames */
 ".ot3-lit{box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 18px 6px color-mix(in srgb,var(--ts-wall-mark) 60%,transparent),0 6px 14px rgba(0,0,0,.25)}",
 ".o0{opacity:.45}.o1{opacity:.75}.o0.ot3-lit{box-shadow:0 0 0 2px var(--ts-wall-mark)}",
 ".ot3-lbl{position:absolute;z-index:6;display:flex;align-items:center;gap:8px;padding:6px 14px 6px 6px;border-radius:999px;background:var(--ts-sheet-open);color:var(--ts-ink)}",
 ".ot3-lbl .ot2-cta__t{color:var(--ts-ink)}.ot3-lbl .ot2-cta__t i{color:var(--ts-ink-2,var(--ts-ink))}.ot3-lbl .ot2-cta__pic{box-shadow:0 0 0 2px var(--ts-wall-mark)}",
 ".ts-style-balloons .ot3-lbl{border:var(--ts-outline-width) solid transparent;background:transparent;border-image:var(--hand-up);--hand:pill;--hand-face:var(--ts-sheet-open);--hand-lip:var(--ts-lip-m);--hand-volume:on}",
 ".ts-style-balloons .ot3-lit{box-shadow:none;filter:drop-shadow(0 0 2px #fff) drop-shadow(0 0 6px var(--ts-wall-mark)) drop-shadow(0 0 14px var(--ts-wall-mark))}",
 ".ot3-chv{display:grid;place-items:center;width:26px;height:26px;rotate:-90deg}.ot3-chv svg{width:24px;height:24px}",
 ".ot3-a3{position:absolute;left:6px;z-index:6;width:56px;height:40px;filter:drop-shadow(0 0 8px var(--ts-wall-mark))}.ot3-a3 svg{width:100%;height:100%}.ot3-a3--big{left:50%;translate:-50% 0;width:110px;height:76px;rotate:-8deg;transform:perspective(300px) rotateX(28deg)}",
 ".ot3-ea{position:absolute;left:4px;z-index:6;display:grid;place-items:center;width:34px;height:34px;border-radius:50%;background:color-mix(in srgb,var(--ts-sheet-open) 85%,transparent);color:var(--ts-ink);box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 14px 4px color-mix(in srgb,var(--ts-wall-mark) 55%,transparent)}",
 ".ot3-eb{position:absolute;left:2px;z-index:6;width:30px;height:30px;filter:drop-shadow(0 0 6px var(--ts-wall-mark))}",
 ".ot3-ec{position:absolute;left:0;z-index:6;width:26px;height:400px;background:radial-gradient(ellipse at 0% 50%,color-mix(in srgb,var(--ts-wall-mark) 85%,transparent) 0%,transparent 70%);pointer-events:none}",
 ".ot3-rip{position:absolute;left:0;top:0;z-index:5;overflow:visible;pointer-events:none}",
 ".ot3-pip{position:absolute;left:6px;z-index:6;display:flex;align-items:center;gap:2px;padding:6px 10px 6px 4px;border-radius:12px;background:var(--ts-sheet-open);color:var(--ts-ink);font:800 13px/1 var(--ts-font-ui,inherit)}.ot3-pip svg{width:22px;height:22px}",
 ".ot3-rib{position:absolute;left:0;right:0;top:118px;height:40px;z-index:6;background:linear-gradient(90deg,transparent,color-mix(in srgb,var(--ts-sheet-open) 80%,transparent) 15%,color-mix(in srgb,var(--ts-sheet-open) 80%,transparent) 85%,transparent)}",
 ".ot3-tick{position:absolute;top:24px;width:2px;height:8px;background:var(--ts-ink);opacity:.6}.ot3-tick--m{height:14px;top:20px}.ot3-rib__c{position:absolute;left:50%;top:3px;translate:-50% 0;font:800 12px/1 var(--ts-font-ui,inherit);color:var(--ts-ink)}",
 ".ot3-rib__mk{position:absolute;left:6px;top:4px;display:flex;align-items:center;gap:2px;padding:3px 10px 3px 2px;border-radius:999px;background:var(--ts-sheet-open);font:800 12px/1 var(--ts-font-ui,inherit);color:var(--ts-ink)}.ot3-rib__mk .ot3-chv{width:20px;height:20px}",
 ".ot3-dot{position:absolute;width:16px;height:16px;translate:-50% -50%;border-radius:50%;background:var(--ts-wall-mark);box-shadow:0 0 0 2px #fff,0 0 10px 3px color-mix(in srgb,var(--ts-wall-mark) 60%,transparent);z-index:6}"
].join("\n");document.head.appendChild(st)})();""
