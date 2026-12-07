/* OT4 part A (page only, never src), on top of OT3 (inject4/5). AT-32 button hues (Selected = own hue, stronger), AT-33 one balloon
   model, OT-74 the split knot ~2 cm under the main balloon, OT-75 Premium small panel, OT-76 parchment scroll, OT-77 Sub-row corner,
   OT-78 review fixes (CTA labels, navbar ✦ as the AT-25 CTA). */
(function(){if(window.OT4)return;var Q=window.OT2,O3=window.OT3,O=window.OT4={hues:0,scrollV:"a",tieGap:44};
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};
var fit=function(e){if(typeof handFitOne==="function"){delete e.dataset.handk;handFitOne(e)}};
var SL3=O3.slotsR.slice();
O.reset=function(){O.hues=0;O.scrollV="a";O.on=0;ph.classList.remove("ot4-on","ot4-hues");O3.slotsR=SL3.slice();
  [].forEach.call(document.querySelectorAll(".ot4-x"),function(e){e.remove()});O.navCta()};

/* AT-32: Selected keeps the button's own hue, only stronger (light pink → deep pink): the role colour (--ts-role-<r>-lip) at
   saturation 90 %, lightness 52 % (Unity: Color.RGBToHSV, same numbers). Buttons without a hue keep the accent. Playful: hues on by
   default; Premium: offered, off (OT4.hues = 1 shows it on) */
var rgb=function(s){var m=(s||"").match(/[\d.]+/g);return m?m.slice(0,3).map(Number):[0,0,0]};
var toHsl=function(c){var r=c[0]/255,g=c[1]/255,b=c[2]/255,mx=Math.max(r,g,b),mn=Math.min(r,g,b),h=0,l=(mx+mn)/2,d=mx-mn,s=d?d/(1-Math.abs(2*l-1)):0;
  if(d){h=mx===r?((g-b)/d)%6:mx===g?(b-r)/d+2:(r-g)/d+4;h*=60;if(h<0)h+=360}return[h,s,l]};
var hsl=function(h,s,l){var c=(1-Math.abs(2*l-1))*s,x=c*(1-Math.abs((h/60)%2-1)),m=l-c/2,r=[[c,x,0],[x,c,0],[0,c,x],[0,x,c],[x,0,c],[c,0,x]][Math.floor(h/60)%6];
  return"rgb("+r.map(function(v){return Math.round((v+m)*255)}).join(",")+")"};
var lum=function(c){var a=c.map(function(v){v/=255;return v<=.03928?v/12.92:Math.pow((v+.055)/1.055,2.4)});return .2126*a[0]+.7152*a[1]+.0722*a[2]};
var ROLE={guide:"guide",about:"story",card:"story",story:"story",media:"media",save:"save",guide3:"guide"};
O.roleOf=function(btn){var t=btn.closest("[data-tapact]"),ta=t&&ROLE[t.getAttribute("data-tapact")];if(ta)return ta;var m=(btn.className.match(/ts-ibtn--role-(\w+)/)||[])[1];if(m)return m;var a=btn.getAttribute("data-tapact")||btn.getAttribute("data-ot3ic")||(btn.closest("[data-tapact]")||{getAttribute:function(){return""}}).getAttribute("data-tapact");return ROLE[a]||""};
/* a look without role tokens (Glass) takes the App tab role hues (the client may set its own) */
var HUE={guide:43,story:206,media:338,save:142,play:270};
O.hueOf=function(r){var v=playful()&&css("--ts-role-"+r+"-lip");return v?toHsl(rgb(v))[0]:HUE[r]||0};
O.strong=function(r){return hsl(O.hueOf(r),.9,.52)};
O.light=function(r){return playful()&&css("--ts-role-"+r)||hsl(O.hueOf(r),.85,.86)};
O.onStrong=function(r){return lum(rgb(O.strong(r)))>.42?css("--ts-ink-strong")||"#1b1446":"#fff"};
var M3=O3.mark;O3.mark=function(btn,cta,sel){M3(btn,cta,sel);if(btn)O.hue(btn,sel)};
O.hue=function(btn,sel){var pf=playful(),r=O.roleOf(btn),d=btn.classList.contains("ts-ibtn")?btn.querySelector(".ts-ibtn__disc"):btn;if(!d||!r)return;
  if(!pf&&!O.hues)return;var st=O.strong(r),ic=d.querySelector(".ts-icon");
  if(pf){if(sel){d.style.setProperty("--hand-face",st);fit(d);if(ic)ic.style.setProperty("color",O.onStrong(r),"important")}return}
  /* Premium with hues: Normal = glass tinted by the role colour; Selected = the strong hue */
  if(sel){d.style.setProperty("background",st,"important");if(ic)ic.style.setProperty("color",O.onStrong(r),"important")}
  else if(!btn.classList.contains("ot3-cta")){var t="color-mix(in srgb,"+O.light(r)+" 80%,transparent)";d.style.setProperty("background",t,"important");d.style.setProperty("box-shadow","inset 0 0 0 40px "+t+",0 1px 3px rgba(0,0,0,.2)","important")}
  else d.style.setProperty("background-color",O.light(r),"important")};

/* OT-78: the live navbar ✦ wears the AT-25 CTA (the normal face lit gold), never the old filled accent */
O.navCta=function(){[].forEach.call(ph.querySelectorAll(".gbtn.ts-hi,.ts-navbar__icon.ts-hi"),O.navOne)};
O.navOne=function(n){n.classList.add("ot4-navcta");var gm=css("--ts-wall-mark"),P=function(k,v){n.style.setProperty(k,v,"important")};
  P("color",css("--ts-ink"));[].forEach.call(n.querySelectorAll(".ts-icon"),function(i){i.style.setProperty("color",css("--ts-ink"),"important")});
  if(playful()){n.style.setProperty("--hand-face",css("--ts-mat-balloon")||css("--ts-sheet-open"));fit(n);P("filter","drop-shadow(0 0 2px #fff) drop-shadow(0 0 6px "+gm+") drop-shadow(0 0 14px "+gm+")");P("translate","0 -4px")}
  else{P("background","color-mix(in srgb,"+css("--ts-sheet-open")+" 94%,transparent)");P("box-shadow","0 0 0 2px "+gm+",0 0 16px 5px color-mix(in srgb,"+gm+" 55%,transparent),0 6px 14px rgba(0,0,0,.22)");P("translate","0 -4px")}};

/* OT-74: the small lines leave a knot ~2 cm under the main balloon's knot (OT4.tieGap pt along the line) and fan out to each balloon
   with a soft outward bow, so they show naturally instead of climbing behind the main balloon */
var QA=Q.along;Q.along=function(pts,i0,dist){if(O.on&&playful()&&dist===2*Q.cm+4)dist=O.tieGap;return QA(pts,i0,dist)};
var QK=Q.cubic;Q.cubic=function(P0,P1,P2,P3){if(!O.on||!playful()||O.noFan)return QK(P0,P1,P2,P3);var up=Math.max(0,P0.y-P3.y),dx=P3.x-P0.x,p=[];
  var A={x:P0.x+dx*0.55,y:P0.y-up*0.08},B={x:P3.x-dx*0.12,y:P3.y+Math.max(26,up*0.42)};
  for(var i=0;i<=40;i++){var t=i/40,u=1-t;p.push({x:u*u*u*P0.x+3*u*u*t*A.x+3*u*t*t*B.x+t*t*t*P3.x,y:u*u*u*P0.y+3*u*u*t*A.y+3*u*t*t*B.y+t*t*t*P3.y})}return p};

/* OT-76: the parchment scroll, drawn (SVG): two wooden rollers with turned knobs (top and bottom), the parchment between them with
   torn long edges and a paper grain; any height (rollers fixed, sheet stretches). Unity: the same drawing baked to three sprites
   (top roller, sheet 9-slice, bottom roller) */
var seed=function(n){return function(){n=(n*9301+49297)%233280;return n/233280}};
O.parch=function(w,h){var kx=12,rh=17,W=w+2*kx,R=seed(7),L=[],Rt=[],y,top=rh-5,bot=h-rh+5;
  for(y=top;y<=bot;y+=5){L.push([kx+3+R()*4.5,y]);Rt.push([kx+w-3-R()*4.5,y])}
  var sheet="M"+L.map(function(p){return F(p[0])+" "+F(p[1])}).join(" L")+" L"+Rt.reverse().map(function(p){return F(p[0])+" "+F(p[1])}).join(" L")+" Z";
  var roll=function(y0){return'<g transform="translate(0 '+F(y0)+')">'+
    '<rect x="'+F(kx-5)+'" y="1" width="'+F(w+10)+'" height="'+(rh-2)+'" rx="'+F((rh-2)/2)+'" fill="url(#o4wood)" stroke="#4a2b10" stroke-width="1.1"/>'+
    '<rect x="'+F(kx-1)+'" y="3.2" width="'+F(w+2)+'" height="2.2" rx="1.1" fill="rgba(255,236,200,.55)"/>'+
    [kx-5,kx+w+5].map(function(x,i){var s=i?1:-1;return'<rect x="'+F(x-(i?0:4))+'" y="-2" width="4" height="'+(rh+4)+'" rx="1.6" fill="#5a3414" stroke="#3b200a" stroke-width=".8"/>'+
      '<path d="M'+F(x+s*4)+' '+F(rh/2-3)+' q'+F(s*3)+' 0 '+F(s*4)+' 3 q'+F(-s*1)+' 3 '+F(-s*4)+' 3 Z" fill="#6b4320"/>'+
      '<ellipse cx="'+F(x+s*10)+'" cy="'+F(rh/2)+'" rx="4.6" ry="6" fill="url(#o4knob)" stroke="#3b200a" stroke-width=".8"/>'}).join("")+"</g>"};
  return'<svg class="ot4-parch" width="'+F(W)+'" height="'+F(h)+'" viewBox="0 0 '+F(W)+" "+F(h)+'" aria-hidden="true"><defs>'+
    '<linearGradient id="o4wood" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#d9a868"/><stop offset=".35" stop-color="#b07a3c"/><stop offset=".75" stop-color="#7a4a1e"/><stop offset="1" stop-color="#5a3414"/></linearGradient>'+
    '<radialGradient id="o4knob" cx=".35" cy=".3" r=".8"><stop offset="0" stop-color="#c58f52"/><stop offset=".6" stop-color="#7a4a1e"/><stop offset="1" stop-color="#4a2b10"/></radialGradient>'+
    '<linearGradient id="o4paper" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#c99a5c"/><stop offset=".12" stop-color="#e3c48f"/><stop offset=".5" stop-color="#efd8a8"/><stop offset=".88" stop-color="#e3c48f"/><stop offset="1" stop-color="#c99a5c"/></linearGradient>'+
    '<filter id="o4grain" x="0" y="0" width="100%" height="100%"><feTurbulence type="fractalNoise" baseFrequency=".85" numOctaves="2" seed="3"/><feColorMatrix values="0 0 0 0 .45 0 0 0 0 .3 0 0 0 0 .12 0 0 0 .16 0"/><feComposite in2="SourceGraphic" operator="in"/></filter></defs>'+
    '<path d="'+sheet+'" fill="url(#o4paper)" stroke="#9a6a2e" stroke-width="1" stroke-linejoin="round"/><path d="'+sheet+'" fill="#000" filter="url(#o4grain)"/>'+
    '<rect x="'+F(kx+4)+'" y="'+F(rh-3)+'" width="'+F(w-8)+'" height="7" fill="rgba(90,52,20,.22)"/><rect x="'+F(kx+4)+'" y="'+F(h-rh-4)+'" width="'+F(w-8)+'" height="7" fill="rgba(90,52,20,.18)"/>'+
    roll(0)+roll(h-rh)+"</svg>"};
var CHV='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M7 14.5l5-5 5 5" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round"/></svg>';
var subsOf=function(){return[].slice.call(ph.querySelectorAll(".tapc .ts-subrow__subs .ts-btn,.tapc .ts-subrow__subs .ts-chip")).map(function(s){var i=s.querySelector(".ts-icon");return{ic:i?i.outerHTML:"",tx:(s.textContent||"").trim()}})};
/* a: hangs from Media, right-aligned on the screen, Save steps aside to its left (rec.); b: hangs under Save, nothing moves; p: a painted PNG */
O.scroll=function(f){var v=O.scrollV,L=Q.layers(),md=ph.querySelector('.tapc [data-tapact="media"] .ts-ibtn__disc'),sv=ph.querySelector('.tapc [data-tapact="save"] .ts-ibtn__disc');if(!md)return;
  [].forEach.call(ph.querySelectorAll(".ot3-scroll,.ot3-col,.ot3-strip,.ot3-fan,.ot3-str"),function(e){e.remove()});
  var subs=subsOf(),M=RB(md),S=sv?RB(sv):M,Wp=ph.offsetWidth,w=96,kx=12,rh=17,h=subs.length*54+2*rh+14,W=w+2*kx,x=Wp-6-W,y=v==="b"?S.y+S.h+30:M.y+M.h+26;
  var items='<div class="ot4-items" style="top:'+(rh+4)+'px;left:'+kx+'px;width:'+w+'px;height:'+(h-2*rh-8)+'px">'+subs.map(function(s){return'<span class="ot4-sb"><span class="ot4-sb__i">'+s.ic+'</span><span class="ot4-sb__t">'+s.tx+"</span></span>"}).join("")+"</div>";
  var bg=v==="p"?'<img class="ot4-png" src="ot4_scroll.png" alt="" style="width:'+W+'px;height:'+h+'px">':O.parch(w,h);
  L.hi.insertAdjacentHTML("beforeend",'<div class="ot4-x ot4-scroll'+(v==="p"?" ot4-scroll--png":"")+'" style="left:'+F(x)+'px;top:'+F(y)+'px;width:'+W+'px;height:'+h+'px">'+bg+items+
    '<button class="ot4-chev" aria-label="Close Media" style="left:'+F(W-kx-26)+'px;top:'+(v==="p"?10:-2)+'px">'+CHV+"</button></div>");
  return{x:x,y:y,W:W,h:h}};

/* the On tap, OT4: the OT3 open + the pieces above. Premium (OT-75): the panel opens small (image strip ~118 pt over the words), grows
   by the Sub-row only when Media opens; OT-77 the raised Sub-row's top-right corner round too (no edge fog cuts it) */
O.open=function(){var f=ph.querySelector(".tap-float");if(!f)return"no float";O.on=1;ph.classList.add("ot4-on");if(O.hues)ph.classList.add("ot4-hues");var pf=playful();
  var mo=!!ph.querySelector('.tapc [data-tapact="media"][aria-expanded="true"]');
  if(pf&&mo&&O.scrollV!=="b"){O3.slotsR=SL3.slice();O3.slotsR[3]={x:104,y:92}}
  if(!pf){var b=f.querySelector(".tcp-body"),bl=f.querySelector(".tap-bleed"),wd=f.querySelector(".tcp-words,.tap-words");
    if(b&&wd){var row=f.querySelector(".tcp-row,.tapc");b.style.minHeight="0";b.classList.add("ot4-small")}}
  var r=O3.open();
  if(!pf&&O.hues)[].forEach.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){var i=b.classList.contains("ts-ibtn")?b:b.querySelector(".ts-ibtn");if(i&&!i.classList.contains("ot3-sel")&&!i.classList.contains("ot3-cta"))O.hue(i,false)});
  if(!pf&&O.hues)[].forEach.call(ph.querySelectorAll(".tapc .ts-subrow__subs .ts-btn,.tapc .ts-subrow__subs .ts-chip"),function(b){b.style.setProperty("background",O.light("media"),"important")});
  if(pf&&mo)O.scroll(f);
  O.navCta();return r};

O.states=function(){O.on=1;ph.classList.add("ot4-on");if(O.hues)ph.classList.add("ot4-hues");var r=O3.states();O.navCta();return r};

var st=document.createElement("style");st.id="ot4css";st.textContent=[
 /* OT-78: the CTA label above the gold glow (it read washed out) */
 ".ot3-on .ts-ibtn .ts-ibtn__label{position:relative;z-index:3}.ot3-on .ot3-cta .ts-ibtn__label{color:var(--ts-ink)!important;opacity:1!important}",
 /* navbar ✦ = AT-25 CTA: the normal face, ink icon, the wall gold halo, raised */
 ".ts-navbar__icon.ot4-navcta.ts-hi{background:color-mix(in srgb,var(--ts-sheet-open) 94%,transparent)!important;color:var(--ts-ink)!important;box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 16px 5px color-mix(in srgb,var(--ts-wall-mark) 55%,transparent),0 6px 14px rgba(0,0,0,.22)!important;translate:0 -4px}",
 ".ts-navbar__icon.ot4-navcta .ts-icon,.ts-navbar__icon.ot4-navcta svg{color:var(--ts-ink)!important;fill:currentColor}",
 ".ts-style-balloons .ts-navbar__icon.ot4-navcta.ts-hi,.ts-style-balloons.ot4-navcta{box-shadow:none!important;background-color:transparent!important;filter:drop-shadow(0 0 2px #fff) drop-shadow(0 0 6px var(--ts-wall-mark)) drop-shadow(0 0 14px var(--ts-wall-mark))}",
 /* OT-75 Premium small panel: the image strip shrinks, the panel hugs words + row */
 ".ot4-on .tcp-body.ot4-small>.tcp-words{margin-top:58px!important}",
 /* OT-77: the raised Sub-row rounds all four corners; no fog mask at its right edge */
 ".ot4-on .ot3-card,.ot4-on .ot3-card *{-webkit-mask-image:none!important;mask-image:none!important}.ot4-on .ot3-card{border-radius:18px!important;overflow:hidden}",
 ".ot4-on .ts-subrow,.ot4-on .ts-subrow__subs{-webkit-mask-image:none!important;mask-image:none!important}",
 /* OT-76 the scroll */
 ".ot4-scroll{position:absolute;z-index:7;filter:drop-shadow(0 6px 8px rgba(40,20,0,.35))}.ot4-parch,.ot4-png{position:absolute;left:0;top:0}",
 ".ot4-items{position:absolute;display:flex;flex-direction:column;align-items:center;justify-content:space-evenly}",
 ".ot4-sb{display:flex;flex-direction:column;align-items:center;gap:1px;min-height:46px;justify-content:center;font:800 11.5px/1.05 var(--ts-font-ui,inherit);color:#3e250c;text-align:center}",
 ".ot4-sb__i{display:grid;place-items:center;width:34px;height:28px;border-radius:11px;background:var(--ts-role-media);box-shadow:0 0 0 1.5px rgba(62,37,12,.55)}.ot4-sb__i .ts-icon{width:20px;height:20px;display:block;color:#3e250c}",
 ".ts-dark .ot4-sb__i,.ot4-sb__i:where(.ts-dark *){background:color-mix(in srgb,var(--ts-role-media) 55%,#f6e3c0)}",
 ".ot4-chev{position:absolute;width:26px;height:21px;border:0;padding:0;background:none;color:rgba(255,236,200,.85);display:grid;place-items:center;z-index:2}.ot4-chev svg{width:17px;height:17px}",
 ".ot4-scroll--png .ot4-chev{color:rgba(62,37,12,.6)}"
].join("\n");document.head.appendChild(st)})();""
