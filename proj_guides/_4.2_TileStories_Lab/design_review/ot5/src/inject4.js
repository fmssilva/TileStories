/* OT3 mockup inject (page only, never src), on top of OT2 (inject3.js). AT-25 button states, AT-26 pear balloon, OT-69 compact
   Guide, OT-70 Playful right column, OT-71 raised Sub-row, OT-72 Playful Sub-row variations, AT-27..31 pointing away. */
(function(){if(window.OT3&&OT3.v)return;var Q=window.OT2,O=window.OT3={v:1,on:0,subV:"",tweak:0};
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};
var fit=function(e){if(typeof handFitOne==="function"){delete e.dataset.handk;handFitOne(e)}};
O.reset=function(){O.on=0;O.wide=0;O.subV="";O.tweak=0;ph.classList.remove("ot3-on","ot3-tw","ot3-subA","ot3-subB");
  [].forEach.call(document.querySelectorAll(".ot3-board,.ot3-x"),function(e){e.remove()})};

/* AT-26: the balloon shape. A hand-drawn pear (wider at the top, narrowing to a soft point) with the knot under it, where the line
   ties: a new handOutline shape "balloon", so every hand-drawn piece can wear it (Lab path: components/frames.js handOutline;
   Unity: TsRoughFrame shape Balloon) */
O.pear=0.17;
var HO=handOutline;
handOutline=function(s,step){if(s.shape!=="balloon")return HO(s,step);
  var w=s.w,h=s.h,kn=Math.max(6,Math.min(16,h*0.14)),bh=h-kn,cx=w/2,rx=w/2,ry=bh/2.1,cy=ry,n=Math.max(40,Math.round(Math.PI*(rx+ry)/step)),out=[],kw=Math.max(2.6,w*0.06);
  for(var i=0;i<n;i++){var a=-Math.PI/2+2*Math.PI*i/n,c=Math.cos(a),sn=Math.sin(a),dn=Math.max(0,sn),wk=1-O.pear*dn*(0.55+0.45*dn),
      x=cx+rx*c*wk,y=cy+ry*sn+(dn>0?ry*0.1*Math.pow(dn,5):0);
    if(sn>0.9&&Math.abs(x-cx)<kw)continue;out.push([x,y])}
  /* the knot: the neck closes in, then a small flared tie under it (clockwise: right → left along the bottom) */
  var k=out.findIndex(function(p,j){return j>0&&out[j-1][0]>cx&&p[0]<cx&&p[1]>cy}),yb=cy+ry*1.1;
  if(k<0)k=Math.round(out.length/2);
  out.splice(k,0,[cx+kw,yb-0.5],[cx+kw*0.6,yb+kn*0.35],[cx+kw*1.8,h-0.6],[cx-kw*1.8,h-0.6],[cx-kw*0.6,yb+kn*0.35],[cx-kw,yb-0.5]);
  return out};
/* the tie point of a balloon (its knot's bottom), after its turn */
O.knot=function(dc){var r=RB(dc),C={x:r.x+r.w/2,y:r.y+r.h/2},a=(parseFloat(dc.style.rotate)||0)*Math.PI/180,hh=dc.offsetHeight/2;return{x:C.x-Math.sin(a)*hh,y:C.y+Math.cos(a)*hh}};

/* AT-25: CTA + Selected » Selected » CTA » Normal. Selected = the accent painted bold; CTA = the normal face lit by the wall gold
   (--ts-wall-mark, one gold in both looks), a touch bigger and raised; CTA + Selected = both. Playful paints by the hand generator,
   so its faces are set inline; Glass by classes. tweak: the Playful/dark lit cue gets sparkles so CTA and a gold Selected never meet */
O.mark=function(btn,cta,sel){if(!btn)return;var d=btn.classList.contains("ts-ibtn")?btn.querySelector(".ts-ibtn__disc"):btn;if(!d)return;
  [btn,d].forEach(function(e){e.classList.remove("ts-hi","ot2-hi-btn")});btn.classList.remove("ts-ibtn--main","ts-btn--main");
  btn.classList.toggle("ot3-cta",!!cta);btn.classList.toggle("ot3-sel",!!sel);
  if(playful()&&!d.dataset.ot3face){try{var k0=JSON.parse(d.dataset.handk||"{}");if(k0.face&&!sel)d.dataset.ot3face=k0.face}catch(e){}}
  if(playful()){var rl=(btn.className.match(/ts-ibtn--role-(\w+)/)||[])[1],selF=css("--ts-accent");
    d.style.setProperty("--hand-face",sel?selF:(d.dataset.ot3face||css("--ts-mat-balloon")));d.style.setProperty("--hand-volume","on");d.style.removeProperty("--hand-shine");
    d.style.setProperty("--hand-lip",sel?"1px":css("--ts-lip-m")||"4px");if(cta&&sel)d.style.setProperty("--hand-ring",css("--ts-ink"));else d.style.removeProperty("--hand-ring");fit(d)}
  if(cta&&(O.tweak||playful()||btn.classList.contains("ot3-spark"))&&!btn.querySelector(".ot3-sp"))btn.insertAdjacentHTML("beforeend",'<span class="ot3-sp ot3-x" aria-hidden="true"><i></i><i></i><i></i></span>')};
var ICON=function(a){var m=Q.icons();return m[a]||m.guide||""};
var setIc=function(root){[].forEach.call(root.querySelectorAll("[data-ot3ic]"),function(e){var i=e.querySelector(".ts-icon"),h=ICON(e.dataset.ot3ic);if(i&&h)i.outerHTML=h})};
O.states=function(tw){O.reset();O.tweak=tw?1:0;Q.icons();var bd=document.createElement("div");bd.className="ot3-board";var pf=playful();
  var cols=[["Normal",0,0],["CTA",1,0],["Selecionado",0,1],["CTA + Sel.",1,1]],h='<div class="ot3-board__t">Estados · tab App'+(tw?' · ajuste':'')+'</div><div class="ot3-board__hd"><span></span>'+cols.map(function(c){return"<b>"+c[0]+"</b>"}).join("")+"</div>";
  var row=function(k,mk){h+='<div class="ot3-board__r"><span class="ot3-board__k">'+k+"</span>"+cols.map(function(c,i){return'<span class="ot3-board__c" data-c="'+i+'">'+mk(c)+"</span>"}).join("")+"</div>"};
  row("Botão de ícone",function(c){return compHtml("iconButton",{icon:"star",label:"Media",role:pf?"media":"",material:pf?"balloon":"",attrs:' data-ot3ic="media"',hook:"ot3-s"})});
  row(pf?"Balão (pera)":"Botão de ícone · Guia",function(c){return compHtml("iconButton",{icon:"star",label:"Guide",role:pf?"guide":"",material:pf?"balloon":"",attrs:' data-ot3ic="guide"',hook:"ot3-s"+(pf?" ot3-pear":"")})});
  if(!pf)row("Botão",function(c){return compHtml("button",{label:"Guide",icon:"star",kind:"tonal",attrs:' data-ot3ic="guide"',hook:"ot3-s"})});
  h+='<div class="ot3-board__t ot3-board__t2">No lugar · a fila do On tap</div><div class="ot3-board__r ot3-board__live">'+
    [["guide","Guide",1,0],["about","About",0,0],["media","Media",0,1],["save","Save",0,0]].map(function(b){return compHtml("iconButton",{icon:"star",label:b[1],role:pf?({guide:"guide",about:"story",media:"media",save:"save"})[b[0]]:"",material:pf?"balloon":"",attrs:' data-ot3ic="'+b[0]+'" data-ot3m="'+b[2]+b[3]+'"',hook:"ot3-s"+(pf?" ot3-pear":"")})}).join("")+"</div>";
  h+='<div class="ot3-board__t ot3-board__t2">Barra · Explore escolhido, ✦ CTA · depois ✦ aberto</div><div class="ot3-board__r ot3-board__live">'+
    compHtml("iconButton",{icon:"list",label:"Explore",hook:"ot3-s",attrs:' data-ot3m="01"'})+compHtml("iconButton",{icon:"star",label:"Ask",attrs:' data-ot3ic="guide" data-ot3m="10"',hook:"ot3-s"})+
    compHtml("iconButton",{icon:"star",label:"Ask",attrs:' data-ot3ic="guide" data-ot3m="11"',hook:"ot3-s"})+compHtml("iconButton",{icon:"user",label:"You",hook:"ot3-s"})+"</div>";
  bd.innerHTML=h;ph.appendChild(bd);setIc(bd);ph.classList.add("ot3-on");if(tw)ph.classList.add("ot3-tw");
  [].forEach.call(bd.querySelectorAll(".ot3-pear .ts-ibtn__disc"),function(d){d.style.setProperty("--hand","balloon");d.style.removeProperty("--hand-tail")});
  if(typeof handFit==="function")handFit(bd);
  [].forEach.call(bd.querySelectorAll(".ot3-board__c"),function(c){var b=c.querySelector(".ts-ibtn,.ts-btn"),i=+c.dataset.c;O.mark(b,cols[i][1],cols[i][2])});
  [].forEach.call(bd.querySelectorAll("[data-ot3m]"),function(b){var m=b.dataset.ot3m;O.mark(b,m[0]==="1",m[1]==="1")});
  return bd.querySelectorAll(".ot3-s").length};

/* AT-26 specimen: three sizes (40 / 44 / 48 wide; icon 20 / 24 / 26), each with its line and ribbon; and the close-up of the knot on the line */
O.balBoard=function(){O.reset();Q.clear();ph.classList.add("ot2-spec-on","ot3-on");[].forEach.call(ph.querySelectorAll("[class*=ptr]"),function(e){e.style.visibility="hidden"});var L=Q.layers(),pf=playful(),sk={face:pf?css("--ts-mat-balloon"):"rgba(255,255,255,.92)",edge:css("--ts-ink")},sp=document.createElement("div");sp.className="ot2-spec ot3-x";L.hi.insertAdjacentHTML("beforeend",'<div class="ot3-board ot3-x" style="top:110px;bottom:96px;z-index:0"></div><svg class="ot3-x ot3-lsv" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'"></svg>');var LS=L.hi.querySelector(".ot3-lsv");L.hi.appendChild(sp);
  var cases=[{t:"40 · ícone 20",d:40,ic:20,C:{x:70,y:190},A:{x:86,y:330},role:"save",a:"save",w:"Save"},{t:"44 · ícone 24 (rec.)",d:44,ic:24,C:{x:195,y:190},A:{x:180,y:330},role:"media",a:"media",w:"Media",rec:1},
    {t:"48 · ícone 26",d:48,ic:26,C:{x:320,y:190},A:{x:340,y:330},role:"story",a:"story",w:"About"},{t:"Pormenor · o nó ata na linha (×2,5)",d:110,ic:56,C:{x:195,y:520},A:{x:130,y:730},role:"guide",a:"guide",w:"Guide",big:1}];
  cases.forEach(function(c,i){sp.insertAdjacentHTML("beforeend",'<span class="ot2-spec__it" style="left:0;top:0">'+compHtml("iconButton",{icon:"star",label:"",role:c.role,material:"balloon",context:"chrome",attrs:' data-ot3ic="'+c.a+'"'})+"</span>");
    var it=sp.lastElementChild,dc=it.querySelector(".ts-ibtn__disc");c.it=it;c.dc=dc;dc.style.width=c.d+"px";dc.style.height=Math.round(c.d*1.24)+"px";dc.style.setProperty("--hand","balloon");dc.style.removeProperty("--hand-tail");
    var ic=dc.querySelector(".ts-icon");if(ic){ic.style.width=ic.style.height=c.ic+"px"}});
  setIc(sp);if(typeof handFit==="function")handFit(sp);
  cases.forEach(function(c,i){var dc=c.dc,ic=dc.querySelector(".ts-icon");if(ic){ic.style.width=ic.style.height=c.ic+"px"}var r=RB(dc);c.it.style.left=F(c.C.x-r.w/2)+"px";c.it.style.top=F(c.C.y-r.h/2)+"px";
    var hh=dc.offsetHeight,ww=dc.offsetWidth,pts=Q.linePts(c.A,c.C,{sgn:i%2?-1:1});Q.drawLine(LS,pts,c.big?6:3.6,sk);
    var ft=Q.foot(pts,c.C,ww/2,hh/2),th=Q.turn(c.C,ft.p,40);dc.style.rotate=F(th)+"deg";
    var fc={face:getComputedStyle(dc).getPropertyValue("--hand-face").trim()||css("--ts-mat-balloon")};try{var k=JSON.parse(dc.dataset.handk||"{}");if(k.face)fc.face=k.face}catch(e){}
    var rp=Q.along(pts,ft.i,c.big?30:15).p;Q.ribbon(L.hi,rp,c.w,fc.face,css("--ts-ink"),sk.edge,th*0.3);
    sp.insertAdjacentHTML("beforeend",'<span class="ot2-cap'+(c.rec?" ot3-rec":"")+'" style="left:'+F(c.C.x)+'px;top:'+F(c.C.y-hh/2-30)+'px">'+c.t+"</span>");
    if(c.big){var K=O.knot(dc);L.hi.insertAdjacentHTML("beforeend",'<span class="ot3-x ot3-ring" style="left:'+F(K.x)+'px;top:'+F(K.y)+'px"></span>')}
    if(!c.big)sp.insertAdjacentHTML("beforeend",'<span class="ot3-x ot3-tgt" style="left:'+F(c.C.x)+'px;top:'+F(c.C.y)+'px;width:44px;height:44px"></span>')});
  return cases.length};

/* the On tap with the OT3 pieces: Guide = CTA (normal face lit gold), Media open = Selected (accent painted); Premium: the compact Guide
   (OT-69, the wide pill only when the row fits), the raised Sub-row (OT-71); Playful: the pear balloons in a right column (OT-70) */
O.ROW={compact:72,pill:150};
O.rowFits=function(f,n){return f.offsetWidth-24>=(n-1)*O.ROW.compact+O.ROW.pill};
O.slotsR=[{x:172,y:-118},{x:192,y:-42},{x:192,y:36},{x:174,y:112}];O.picR={x:-100,y:-112};
var QC=Q.cta,QP=Q.paintSel,QK=Q.cubic;
Q.cta=function(el){if(O.on)return;return QC(el)};Q.paintSel=function(r){if(O.on)return;return QP(r)};
/* OT-70: the small balloons' lines leave the tie, rise behind the main balloon and swing into each balloon from below: a slight S */
Q.cubic=function(P0,P1,P2,P3){if(!O.on||!playful())return QK(P0,P1,P2,P3);var up=P0.y-P3.y;
  return QK(P0,{x:P0.x+(P3.x-P0.x)*0.12,y:P0.y-Math.max(40,up*0.55)},{x:P3.x-(P3.x-P0.x)*0.38,y:P3.y+Math.max(34,up*0.5)},P3)};
O.open=function(){var f=ph.querySelector(".tap-float");if(!f)return"no float";O.on=1;ph.classList.add("ot3-on");var pf=playful();
  if(pf){Q.slots.a=O.slotsR;if(!Q.shift)Q.shift={x:-48,y:64};Q.slots.pic=O.picR;
    [].forEach.call(f.querySelectorAll(".tcp-bunch > .tcp-bunch__item:not(.tcp-bunch__item--pic) .ts-ibtn__disc"),function(d){var sv=f.querySelector(".tcp-balloon"),kk=sv?Math.max(.5,RB(sv).w/232):1;d.style.width=F(44/kk)+"px";d.style.height=F(54/kk)+"px";d.style.setProperty("--hand","balloon");d.style.removeProperty("--hand-tail");d.dataset.ot2t=1;
      var ic=d.querySelector(".ts-icon");if(ic){ic.style.width=ic.style.height="25px"}fit(d)});
    var core=f.querySelector(".tcp-bunch__core");if(core&&!core.querySelector(".ot2-ball")){Q.apply()}var ball=core&&core.querySelector(".ot2-ball");if(ball){ball.style.height="238px";ball.style.setProperty("--hand","balloon");ball.style.removeProperty("--hand-tail");fit(ball)}}
  var g=ph.querySelector('.tapc [data-tapact="guide"]'),m=ph.querySelector('.tapc [data-tapact="media"]'),mo=m&&m.getAttribute("aria-expanded")==="true";
  if(O.wide&&!pf){f.style.width=O.wide+"px";if(typeof tapRelayout==="function")tapRelayout()}
  if(!pf&&g&&!O.rowFits(f,4)&&!ph.querySelector(".ot3-gc")){var hit=g.closest(".tcp-hit"),ab=ph.querySelector('.tapc [data-tapact="about"]'),ah=ab&&ab.closest(".tcp-hit")||hit;ah.insertAdjacentHTML("beforebegin",'<span class="tcp-hit ot3-x ot3-gc">'+compHtml("iconButton",{icon:"star",label:"Guide",attrs:' data-ot3ic="guide" data-tapact="guide3"',hook:"ot3-s"})+"</span>");
    hit.style.display="none";var row=ah.parentElement;row.classList.add("ot3-row");setIc(row)}
  var gb=ph.querySelector(".ot3-gc .ts-ibtn")||g;O.mark(gb,1,0);
  if(m){O.mark(m,0,mo)}
  var r=Q.apply();
  if(pf){[].forEach.call(f.querySelectorAll(".tcp-bunch__item .ts-ibtn__disc"),function(d){if(d.style.getPropertyValue("--hand")!=="balloon"){d.style.setProperty("--hand","balloon");fit(d)}})}
  if(mo&&!pf)O.subP(f);if(mo&&pf&&O.subB)O.subB(f);
  return r};

/* OT-71: the Premium Sub-row lifted one level: its own lighter glass card with a soft shadow, the long line = its top edge (so the
   corners round under it), the short line close under Media, a soft low-contrast chevron inside the card. B: the card grows a tab under Media */
var CHV='<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M7 14.5l5-5 5 5" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"/></svg>';
O.subP=function(f){var subs=ph.querySelector(".tapc .ts-subrow__subs");if(!subs)return;var v=O.subV||"a";ph.classList.add(v==="b"?"ot3-subB":"ot3-subA");
  [].forEach.call(ph.querySelectorAll(".ot2-chev"),function(e){e.remove()});
  var wrap=subs.parentElement;wrap.classList.add("ot3-card");if(!wrap.querySelector(".ot3-chev"))wrap.insertAdjacentHTML("beforeend",'<button class="ot3-x ot3-chev" aria-label="Close Media">'+CHV+"</button>");
  if(v==="b"){var m=ph.querySelector('.tapc [data-tapact="media"] .ts-ibtn__disc'),wr=RB(wrap),mr=RB(m);if(!wrap.querySelector(".ot3-tab"))wrap.insertAdjacentHTML("afterbegin",'<span class="ot3-x ot3-tab" style="left:'+F(mr.x-wr.x-6)+'px;width:'+F(mr.w+12)+'px"></span>')}};

var st=document.createElement("style");st.id="ot3css";st.textContent=[
 /* AT-25 Glass */
 ".ot3-on .ts-ibtn.ot3-sel:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc,.ot3-on .ts-btn.ot3-sel.ts-btn.ts-btn{background:var(--ts-accent)!important;color:var(--ts-on-accent)!important;box-shadow:inset 0 1px 0 rgba(255,255,255,.28),0 1px 2px rgba(0,0,0,.28)!important;border-color:transparent!important;translate:0 1px}",
 ".ot3-on .ot3-sel .ts-ibtn__disc .ts-icon,.ot3-on .ts-btn.ot3-sel .ts-icon{color:var(--ts-on-accent)!important}",
 ".ot3-on .ot3-sel .ts-ibtn__label,.ot3-on .ts-btn.ot3-sel{font-weight:800!important}",
 ".ot3-on .ts-ibtn.ot3-cta:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc,.ot3-on .ts-btn.ot3-cta.ts-btn{box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 16px 5px color-mix(in srgb,var(--ts-wall-mark) 55%,transparent),0 6px 14px rgba(0,0,0,.22)!important;scale:1.08;translate:0 -3px}",
 ".ot3-on .ts-ibtn.ot3-cta.ot3-sel:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc,.ot3-on .ts-btn.ot3-cta.ot3-sel.ts-btn{background:var(--ts-accent)!important;box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 18px 6px color-mix(in srgb,var(--ts-wall-mark) 62%,transparent),0 6px 14px rgba(0,0,0,.24)!important}",
 ".ot3-on .ot3-cta .ts-ibtn__label{font-weight:800}",
 /* AT-25 Balloons: the lit cue as a gold glow round the drawn shape */
 ".ot3-on .ts-ibtn--material-balloon.ot3-cta .ts-ibtn__disc,.ot3-on .ts-style-balloons .ot3-cta .ts-ibtn__disc{filter:drop-shadow(0 0 2px #fff) drop-shadow(0 0 5px var(--ts-wall-mark)) drop-shadow(0 0 12px var(--ts-wall-mark)) drop-shadow(0 0 20px color-mix(in srgb,var(--ts-wall-mark) 60%,transparent));scale:1.1;translate:0 -3px}",
 ".ot3-on .ts-ibtn--material-balloon.ot3-sel .ts-ibtn__disc .ts-icon{color:var(--ts-on-accent)!important}",
 /* tweak: sparkles beside the lit button */
 ".ot3-sp{position:absolute;right:-8px;top:-10px;width:22px;height:22px;pointer-events:none;z-index:3}.ot3-sp i{position:absolute;background:var(--ts-wall-mark);border-radius:2px;box-shadow:0 0 0 1px color-mix(in srgb,var(--ts-ink) 55%,transparent)}",
 ".ot3-sp i:nth-child(1){left:9px;top:0;width:3px;height:9px}.ot3-sp i:nth-child(2){left:15px;top:8px;width:9px;height:3px;rotate:-25deg}.ot3-sp i:nth-child(3){left:2px;top:6px;width:3px;height:7px;rotate:-40deg}",
 ".ot3-tw .ts-ibtn--material-balloon.ot3-sel:not(.ot3-cta) .ts-ibtn__disc{filter:none}",
 ".ts-ibtn.ot3-cta,.ts-btn.ot3-cta{position:relative}",
 /* the navbar ✦ as the App tab CTA */
 ".ot3-on .ot3-navcta{box-shadow:0 0 0 2px var(--ts-wall-mark),0 0 16px 5px color-mix(in srgb,var(--ts-wall-mark) 55%,transparent),var(--ts-solid-drop)!important;translate:0 -4px}",
 ".ot3-on .ts-style-balloons .ot3-navcta,.ts-style-balloons.ot3-on .ot3-navcta{box-shadow:none!important;filter:drop-shadow(0 0 4px var(--ts-wall-mark)) drop-shadow(0 0 10px color-mix(in srgb,var(--ts-wall-mark) 70%,transparent))}",
 /* boards */
 ".ot3-board{position:absolute;left:10px;right:10px;top:64px;z-index:6;padding:12px 10px 14px;border-radius:22px;background:color-mix(in srgb,var(--ts-sheet-open) 90%,transparent);backdrop-filter:blur(14px);box-shadow:0 8px 30px rgba(0,0,0,.25)}",
 ".ot3-board__t{font:800 12.5px/1.2 var(--ts-font-ui,inherit);color:var(--ts-ink);margin:0 0 8px;letter-spacing:.02em;text-transform:uppercase;opacity:.8}.ot3-board__t2{margin-top:14px}",
 ".ot3-board__hd,.ot3-board__r{display:grid;grid-template-columns:62px repeat(4,1fr);align-items:center;gap:4px}.ot3-board__hd b{font:800 11px/1.1 var(--ts-font-ui,inherit);color:var(--ts-ink);text-align:center}",
 ".ot3-board__r{min-height:96px;border-top:1px solid color-mix(in srgb,var(--ts-ink) 12%,transparent)}.ot3-board__c{display:grid;place-items:center}",
 ".ot3-board__k{font:700 11px/1.15 var(--ts-font-ui,inherit);color:var(--ts-ink)}.ot3-board__live{display:flex;justify-content:space-around;min-height:100px}",
 ".ot3-board .ts-btn{padding:0 9px;font-size:12px;height:36px;min-height:36px;gap:4px}.ot3-board .ts-btn .ts-icon{width:15px;height:15px}.ot3-pear .ts-ibtn__disc{width:46px!important;height:57px!important}.ot3-pear .ts-ibtn__disc .ts-icon{width:25px;height:25px}",
 ".ot3-rec{background:var(--ts-wall-mark)!important;color:#1b1b1b!important}",
 ".ot3-lsv{position:absolute;left:0;top:0;overflow:visible}.ot2-spec{z-index:2}.ot3-ring{position:absolute;width:30px;height:30px;translate:-50% -50%;border-radius:50%;box-shadow:0 0 0 2px #e0245e;pointer-events:none}",
 ".ot3-tgt{position:absolute;translate:-50% -50%;border:1.5px dashed color-mix(in srgb,var(--ts-ink) 45%,transparent);border-radius:8px;pointer-events:none}",
 /* OT-69 compact Guide in the row */
 ".ot2-spec .ts-ibtn.ts-ibtn,.ot3-board .ts-ibtn--material-balloon.ts-ibtn{border-image:none!important;background:transparent!important;box-shadow:none!important}",
 ".ot3-row>.tcp-hit:not([style*=none]){margin:0!important;flex:1 1 0!important;max-width:none!important;min-width:0!important;display:flex!important;justify-content:center}",
 ".ot3-on .tapc .ts-btn.ot3-cta:not(.ot3-sel).ts-btn.ts-btn{background:color-mix(in srgb,var(--ts-sheet-open) 92%,transparent)!important;color:var(--ts-ink)!important;border-color:color-mix(in srgb,var(--ts-ink) 30%,transparent)!important}",
 ".ot3-on .tapc .ts-btn.ot3-cta:not(.ot3-sel) .ts-icon{color:var(--ts-ink)!important;fill:var(--ts-ink)!important}",
 ".ot3-row{flex-wrap:nowrap!important;justify-content:space-around!important;gap:0!important}",
 /* OT-71 raised Sub-row */
 ".ot3-subA .tapc .ts-subrow__rule,.ot3-subB .tapc .ts-subrow__rule{display:none!important}",
 ".ot3-card{position:relative;margin-top:2px!important;padding:6px 8px 6px;border-radius:18px;border-top:3px solid var(--ts-accent-ring);background:color-mix(in srgb,var(--ts-sheet-open) 78%,#fff 22%);"+
   "box-shadow:0 -1px 0 rgba(255,255,255,.7) inset,0 10px 22px -6px rgba(0,0,0,.32),0 2px 5px rgba(0,0,0,.14);translate:0 -6px}",
 ".ts-dark .ot3-card,.ot3-card:where(.ts-dark *){background:color-mix(in srgb,var(--ts-sheet-open) 82%,#fff 10%)}",
 ".ot3-card .ts-subrow__subs{padding-block:0!important}",
 ".ot3-chev{position:absolute;right:6px;top:4px;width:26px;height:22px;border:0;padding:0;background:none;color:color-mix(in srgb,var(--ts-ink) 42%,transparent);display:grid;place-items:center}.ot3-chev svg{width:18px;height:18px}",
 ".ot3-tab{position:absolute;top:-17px;height:16px;border-radius:12px 12px 0 0;background:inherit;border:3px solid var(--ts-accent-ring);border-bottom:0;pointer-events:none}",
 ".ot3-subB .ot3-card{border-top-left-radius:18px}",
 ".ot3-subA .tapc [data-tapact=media]::after,.ot3-subB .tapc [data-tapact=media]::after{bottom:-3px!important}"
].join("\n");document.head.appendChild(st)})();""
