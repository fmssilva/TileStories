/* OT2 mockup inject (page only, never src): App tab button states (AT-22), the «Balão completo» component (AT-23), On tap instances
   (OT-59..68) and the guidance-to-marker states (AT-24). Each piece names its decision. */
(function(){if(window.OT2&&OT2.v)return;var O=window.OT2={v:2,wind:0,subLayout:"a",chev:"line",cm:6.0};
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};
var rgb=function(v){var m=String(v||"").match(/[\d.]+/g);return m?m.slice(0,3).map(Number):[0,0,0]};
var mix=function(a,b,t){return"rgb("+a.map(function(x,i){return Math.round(x*(1-t)+b[i]*t)}).join(",")+")"};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
O.clear=function(){ph.classList.remove("ot2-spec-on","ot2-on","ot2-sq-hide","ot2-sub-p","ot2-sub-b","ot2-aw","ot2-away-on");[].forEach.call(document.querySelectorAll(".ot2-low,.ot2-hi,.ot2-board,.ot2-spec,.ot2-cta,.ot2-note"),function(e){e.remove()})};
O.reset=function(){O.clear();O.tilt=0;O.Aov=null;O.shift=null;O.wind=0;O.subLayout="a";O.chev="line"};
/* the two layers of the component: low = under the world canvas (lines pass behind the marker, the 3D model and every panel/balloon:
   AT-23 z «behind»); hi = over the On tap layer (ribbons, the Sub-row radial, chevrons) */
O.layers=function(){var W=ph.offsetWidth,H=ph.offsetHeight,lo=ph.querySelector(".ot2-low"),hi=ph.querySelector(".ot2-hi");
  if(!lo){lo=document.createElementNS("http://www.w3.org/2000/svg","svg");lo.setAttribute("class","ot2-low");var wc=ph.querySelector("canvas.world");ph.insertBefore(lo,wc?wc.nextSibling:ph.firstChild)}
  if(!hi){hi=document.createElement("div");hi.className="ot2-hi";ph.appendChild(hi)}
  lo.setAttribute("viewBox","0 0 "+W+" "+H);if(!lo.querySelector("#ot2m"))lo.innerHTML='<defs><mask id="ot2m" maskUnits="userSpaceOnUse"><rect x="-50" y="-50" width="'+(W+100)+'" height="'+(H+100)+'" fill="#fff"/><circle class="ot2-mk" cx="-99" cy="-99" r="27" fill="#000"/></mask></defs><g class="ot2-g" mask="url(#ot2m)"></g>';lo.setAttribute("width",W);lo.setAttribute("height",H);return{lo:lo,hi:hi}};
/* AT-23 Line: from a start object/point to the CENTRE of the end object; a simple S (one swing each side), wind-blown; the wave 0.5-2 cm
   by its length; ends leave along the chord (the envelope sin² keeps the end tangents on it), so the balloon can turn its foot onto it */
O.linePts=function(A,E,o){o=o||{};var dx=E.x-A.x,dy=E.y-A.y,L=Math.hypot(dx,dy)||1,nx=-dy/L,ny=dx/L,cm=O.cm,
    amp=Math.min(2,Math.max(0.5,L/cm/25))*cm*(o.k||1)*(O.wind?1.25:1),ph0=(o.phase||0)+(O.wind?0.9:0),sg=o.sgn||1,pts=[];
  for(var i=0;i<=40;i++){var t=i/40,s=Math.sin(Math.PI*t),off=1.55*amp*s*s*Math.sin(2*Math.PI*t+ph0)*sg;pts.push({x:A.x+dx*t+nx*off,y:A.y+dy*t+ny*off})}return pts};
O.pathD=function(p){var d="M"+F(p[0].x)+" "+F(p[0].y);for(var i=1;i<p.length-1;i++){var mx=(p[i].x+p[i+1].x)/2,my=(p[i].y+p[i+1].y)/2;d+=" Q"+F(p[i].x)+" "+F(p[i].y)+" "+F(mx)+" "+F(my)}return d+" L"+F(p[p.length-1].x)+" "+F(p[p.length-1].y)};
O.skin=function(){var c=ph.querySelector("svg.tcp-line .tcp-line__core"),h=ph.querySelector("svg.tcp-line .tcp-line__halo");
  var face=c?getComputedStyle(c).stroke:css(playful()?"--ts-mat-balloon":"--ts-ontap-face"),edge=h?getComputedStyle(h).stroke:css("--ts-ink");return{face:face,edge:edge}};
O.drawLine=function(lo,pts,w,sk){var d=O.pathD(pts);(lo.querySelector(".ot2-g")||lo).insertAdjacentHTML("beforeend",'<path d="'+d+'" fill="none" stroke="'+sk.edge+'" stroke-width="'+F(w+1.8)+'" stroke-linecap="round"/><path d="'+d+'" fill="none" stroke="'+sk.face+'" stroke-width="'+F(w)+'" stroke-linecap="round"/>')};
/* the point where a line leaves an ellipse (centre C, radii rx, ry): its foot; and the turn (deg, CSS rotate) that puts the balloon's
   bottom on it: R(t)(0,1) = the unit vector C → foot */
O.foot=function(pts,C,rx,ry){for(var i=pts.length-1;i>=0;i--){var u=(pts[i].x-C.x)/rx,v=(pts[i].y-C.y)/ry;if(u*u+v*v>1)return{p:pts[i],i:i}}return{p:pts[0],i:0}};
O.turn=function(C,P,lim){var dx=P.x-C.x,dy=P.y-C.y,a=Math.atan2(-dx,dy)*180/Math.PI;return Math.max(-lim,Math.min(lim,a))};
O.along=function(pts,i0,dist){var acc=0;for(var i=i0;i>0;i--){acc+=Math.hypot(pts[i].x-pts[i-1].x,pts[i].y-pts[i-1].y);if(acc>=dist)return{p:pts[i-1],i:i-1}}return{p:pts[0],i:0}};
/* AT-23 Ribbon: a cloth band tied round the line just under the balloon's foot, centred on the line, folded tails both ends, a soft wave;
   its paper = the balloon's role paper, its words in that paper's ink (≥ 4.5:1) */
O.ribbon=function(hi,P,text,face,ink,edge,tilt){var fs=11,w=Math.max(34,text.length*6.3+14),h=17,t=6,x0=-w/2,x1=w/2,y0=-h/2,y1=h/2,wv=1.6;
  var band="M"+F(x0)+" "+F(y0)+" Q"+F(x0+w/4)+" "+F(y0-wv)+" 0 "+F(y0)+" T"+F(x1)+" "+F(y0)+" L"+F(x1)+" "+F(y1)+" Q"+F(x1-w/4)+" "+F(y1+wv)+" 0 "+F(y1)+" T"+F(x0)+" "+F(y1)+" Z";
  var tl="M"+F(x0+2)+" "+F(y0+3)+" L"+F(x0-t-4)+" "+F(y0+4)+" L"+F(x0-t+1)+" "+F((y0+y1)/2+2)+" L"+F(x0-t-4)+" "+F(y1+3)+" L"+F(x0+2)+" "+F(y1+1)+" Z",
      tr="M"+F(x1-2)+" "+F(y0+3)+" L"+F(x1+t+4)+" "+F(y0+4)+" L"+F(x1+t-1)+" "+F((y0+y1)/2+2)+" L"+F(x1+t+4)+" "+F(y1+3)+" L"+F(x1-2)+" "+F(y1+1)+" Z";
  var deep=mix(rgb(face),rgb(edge),0.28);
  hi.insertAdjacentHTML("beforeend",'<svg class="ot2-rib" style="left:'+F(P.x-w)+'px;top:'+F(P.y-h*1.5)+'px" width="'+F(w*2)+'" height="'+F(h*3)+'" viewBox="'+F(-w)+' '+F(-h*1.5)+' '+F(w*2)+' '+F(h*3)+'">'+
    '<g transform="rotate('+F(tilt)+')"><path d="'+tl+'" fill="'+deep+'" stroke="'+edge+'" stroke-width="1.4" stroke-linejoin="round"/><path d="'+tr+'" fill="'+deep+'" stroke="'+edge+'" stroke-width="1.4" stroke-linejoin="round"/>'+
    '<path d="'+band+'" fill="'+face+'" stroke="'+edge+'" stroke-width="1.6" stroke-linejoin="round"/>'+
    '<text x="0" y="'+F(fs*0.36)+'" text-anchor="middle" font-size="'+fs+'" font-weight="800" fill="'+ink+'" style="font-family:var(--ts-font-ui,inherit)">'+text+'</text></g></svg>')};
var faceOf=function(disc){try{var k=JSON.parse(disc.dataset.handk||"{}");return{face:k.face||getComputedStyle(disc).backgroundColor,ink:k.ink||css("--ts-ink")}}catch(e){return{face:getComputedStyle(disc).backgroundColor,ink:css("--ts-ink")}}};
var roleInk=function(disc){var b=disc.closest("[class*=ts-ibtn--role-]"),m=b&&b.className.match(/ts-ibtn--role-(\w+)/);return m?css("--ts-role-"+m[1]+"-ink")||css("--ts-ink"):css("--ts-ink")};

/* AT-22: the three button states. Selected = neutral (tinted flat face, ink icon, bold words, pressed in; never the accent);
   CTA = .ts-hi (the accent lit, raised, a glow); CTA + Selected = CTA pressed in with a gap ring. Playful paints its faces by the
   hand generator, so the Selected face is computed here as a plain rgb (paper 82 % + ink 18 %) */
O.paintSel=function(root){if(!playful())return;var ink=rgb(css("--ts-ink"));
  [].forEach.call((root||ph).querySelectorAll(".ts-ibtn--open .ts-ibtn__disc,.ts-ibtn--selected .ts-ibtn__disc,.ts-btn.ts-btn--open"),function(d){if(d.closest(".ot2-cta-sel")||d.classList.contains("ts-hi"))return;
    d.style.removeProperty("--hand-face");var cs=getComputedStyle(d),f=cs.getPropertyValue("--hand-face").trim();if(!f||f==="auto"||/var\(/.test(f))f=cs.backgroundColor;
    var fr=rgb(f),dk=(0.2126*fr[0]+0.7152*fr[1]+0.0722*fr[2])/255<0.35;
    d.style.setProperty("--hand-face",dk?mix(fr,[255,255,255],0.3):mix(fr,ink,0.18));d.style.setProperty("--hand-shine","none");d.style.setProperty("--hand-volume","off");d.style.setProperty("--hand-lip","0px");d.style.setProperty("--hand-ring","none");
    if(typeof handFitOne==="function"){delete d.dataset.handk;handFitOne(d)}})};
O.cta=function(el){if(!el)return;var t=el.classList.contains("ts-ibtn")?el.querySelector(".ts-ibtn__disc"):el;t.classList.add("ts-hi");if(el.classList.contains("ts-btn"))t.classList.add("ot2-hi-btn");if(typeof handFitOne==="function"){delete t.dataset.handk;handFitOne(t)}};

O.icons=function(){if(O._ic)return O._ic;var m={};tapOpen("ribeira_palace");[].forEach.call(ph.querySelectorAll(".tapc [data-tapact]"),function(b){var i=b.querySelector(".ts-icon");if(i)m[b.dataset.tapact]=i.outerHTML});tapClose(true);
  var nb=ph.querySelectorAll(".ts-navbar .ts-icon, .mainc .ts-icon");return O._ic=m};
O.setIcons=function(root){var m=O.icons();[].forEach.call(root.querySelectorAll("[data-ot2ic]"),function(e){var i=e.querySelector(".ts-icon"),h=m[e.dataset.ot2ic];if(i&&h)i.outerHTML=h})};
O.statesBoard=function(){O.clear();O.icons();var bd=document.createElement("div");bd.className="ot2-board";var ic=function(){return"star"};
  var rows=[["Normal","",""],["CTA (realce)","cta",""],["Selected","","sel"],["CTA + Selected","cta","sel"]],h='<div class="ot2-board__t">Botões · estados da tab App</div>';
  rows.forEach(function(r){var cta=r[1]==="cta",sel=r[2]==="sel";
    h+='<div class="ot2-board__r"><span class="ot2-board__k">'+r[0]+'</span>'+compHtml("button",{label:"Guide",icon:"star",kind:cta?"main":"tonal",attrs:' data-ot2ic="guide"',state:sel?"open":"",hook:"ot2-s"+(cta?" ot2-mkcta":"")+(cta&&sel?" ot2-cta-sel":"")})+
      compHtml("iconButton",{icon:"star",label:cta?"Guide":"Media",kind:cta?"main":"",state:sel?"open":"",attrs:cta?' data-ot2ic="guide"':' data-ot2ic="media"',hook:"ot2-s"+(cta?" ot2-mkcta":"")+(cta&&sel?" ot2-cta-sel":"")})+'</div>'});
  h+='<div class="ot2-board__t ot2-board__t2">Barra · Explore escolhido, ✦ CTA</div><div class="ot2-board__r ot2-board__bar">'+
    compHtml("iconButton",{icon:"list",label:"Explore",state:"open",hook:"ot2-s"})+compHtml("iconButton",{icon:"star",label:"Ask",kind:"main",attrs:' data-ot2ic="guide"',hook:"ot2-s ot2-mkcta"})+compHtml("iconButton",{icon:"user",label:"You",hook:"ot2-s"})+'</div>'+
    '<div class="ot2-board__t ot2-board__t2">Barra · painel do ✦ aberto (CTA + Selected)</div><div class="ot2-board__r ot2-board__bar">'+
    compHtml("iconButton",{icon:"list",label:"Explore",hook:"ot2-s"})+compHtml("iconButton",{icon:"star",label:"Ask",kind:"main",state:"open",attrs:' data-ot2ic="guide"',hook:"ot2-s ot2-mkcta ot2-cta-sel"})+compHtml("iconButton",{icon:"user",label:"You",hook:"ot2-s"})+'</div>';
  bd.innerHTML=h;ph.appendChild(bd);O.setIcons(bd);[].forEach.call(bd.querySelectorAll(".ot2-mkcta"),O.cta);if(typeof handFit==="function")handFit(bd);O.paintSel(bd);
  return bd.querySelectorAll(".ts-btn,.ts-ibtn").length};

/* AT-23 specimen: the component's parts on the wall (balloon · + line · + ribbon), the wave by length, the turn to its line */
O.compBoard=function(){O.clear();ph.classList.add("ot2-spec-on");var L=O.layers(),sk=O.skin(),W=ph.offsetWidth,sp=document.createElement("div");sp.className="ot2-spec";L.hi.appendChild(sp);
  if(!ph.querySelector("svg.tcp-line")){var pf=playful();sk={face:pf?css("--ts-mat-balloon"):"rgba(255,255,255,.92)",edge:css("--ts-ink")}}
  var bt=(D.app.onTap.buttons||[]),ic=function(a){var b=bt.filter(function(x){return x.a===a})[0];return b&&b.icon||"star"};
  var mk=function(a,role,x,y,d){sp.insertAdjacentHTML("beforeend",'<span class="ot2-spec__it" style="left:'+F(x)+'px;top:'+F(y)+'px">'+compHtml("iconButton",{icon:ic(a),label:"",role:role,material:"balloon",context:"chrome"})+'</span>');
    var it=sp.lastElementChild,dc=it.querySelector(".ts-ibtn__disc");dc.style.width=dc.style.height=d+"px";dc.style.setProperty("--hand-tail","b 50%");return it};
  var cap=function(t,x,y){sp.insertAdjacentHTML("beforeend",'<span class="ot2-cap" style="left:'+F(x)+'px;top:'+F(y)+'px">'+t+'</span>')};
  var dot=function(P){L.lo.insertAdjacentHTML("beforeend",'<circle cx="'+F(P.x)+'" cy="'+F(P.y)+'" r="5" fill="'+sk.face+'" stroke="'+sk.edge+'" stroke-width="1.8"/>')};
  var cases=[{t:"Balão",a:"media",role:"media",C:{x:62,y:200},line:0,rib:0},{t:"+ Linha",a:"media",role:"media",C:{x:195,y:200},A:{x:175,y:330},line:1,rib:0},{t:"+ Fita",a:"media",role:"media",C:{x:328,y:200},A:{x:345,y:330},line:1,rib:1,w:"Media"},
    {t:"Linha curta · onda 0,5 cm",a:"save",role:"save",C:{x:80,y:440},A:{x:96,y:530},line:1,rib:1,w:"Save"},{t:"Linha longa · onda 2 cm",a:"story",role:"story",C:{x:195,y:458},A:{x:300,y:760},line:1,rib:1,w:"About"},
    {t:"Puxado da esquerda",a:"guide",role:"guide",C:{x:110,y:600},A:{x:20,y:700},line:1,rib:1,w:"Guide"}];
  if(typeof handFit==="function")0;
  var items=cases.map(function(c){var d=56,it=mk(c.a,c.role,0,0,d);return{c:c,it:it,d:d}});if(typeof handFit==="function")handFit(sp);
  items.forEach(function(o,i){var c=o.c,dc=o.it.querySelector(".ts-ibtn__disc"),r=RB(dc),k=0;
    o.it.style.left=F(c.C.x-r.w/2)+"px";o.it.style.top=F(c.C.y-o.d/2)+"px";cap(c.t,c.C.x,c.C.y-o.d/2-24);
    if(!c.line)return;var pts=O.linePts(c.A,c.C,{sgn:i%2?-1:1});O.drawLine(L.lo,pts,3.6,sk);dot(c.A);
    var ft=O.foot(pts,c.C,o.d/2,o.d/2),th=O.turn(c.C,ft.p,45);dc.style.rotate=F(th)+"deg";
    if(c.rib){var fc=faceOf(dc),rp=O.along(pts,ft.i,16).p;O.ribbon(L.hi,rp,c.w,fc.face,roleInk(dc),sk.edge,th*0.35)}});
  return items.length};

/* OT-59..63: the On tap with the component. The line's S lives on its visible part (start → the edge it meets on the chord to the
   centre), then runs straight on behind the panel/balloon to the centre: the wave 0.5-2 cm by that visible length, the foot exactly on
   the chord, so the balloon's bottom turns onto it. Small balloons: their lines leave the tie (~2 cm under the main foot) and rise into
   each balloon from below (a cubic S), so each ribbon hangs on its own line under its balloon */
/* places from the main balloon's centre (pt on the phone at the panel scale): Guide low-left; About, Media, Save up the right; the picture balloon upper-left */
O.slots={a:[{x:-145,y:79},{x:139,y:103},{x:161,y:27},{x:133,y:-51}],pic:{x:-141,y:-75}};
O.Aov=null;O.shift=null;
O.toEdge=function(A,C,inside){var dx=C.x-A.x,dy=C.y-A.y,lo=0,hi=1;for(var n=0;n<30;n++){var m=(lo+hi)/2;if(inside({x:A.x+dx*m,y:A.y+dy*m}))hi=m;else lo=m}return{x:A.x+dx*lo,y:A.y+dy*lo}};
O.compLine=function(A,C,inside,o){var Q=O.toEdge(A,C,inside),p=O.linePts(A,Q,o||{});p.push(C);return{pts:p,Q:Q}};
O.cubic=function(P0,P1,P2,P3){var p=[];for(var i=0;i<=40;i++){var t=i/40,u=1-t;p.push({x:u*u*u*P0.x+3*u*u*t*P1.x+3*u*t*t*P2.x+t*t*t*P3.x,y:u*u*u*P0.y+3*u*u*t*P1.y+3*u*t*t*P2.y+t*t*t*P3.y})}return p};
O.apply=function(){var f=ph.querySelector(".tap-float");if(!f)return"no float";var L=O.layers(),sk=O.skin(),sp=ui.tap&&ui.tap.spot;if(!sp)return"no spot";
  if(O.shift){f.style.translate=F(O.shift.x)+"px "+F(O.shift.y)+"px"}
  var G=L.lo.querySelector(".ot2-g");G.innerHTML="";L.hi.innerHTML="";var A=O.Aov||{x:sp.A.x,y:sp.A.y},mk=L.lo.querySelector(".ot2-mk");mk.setAttribute("cx",A.x);mk.setAttribute("cy",A.y);O.dbg={A:A};
  ph.classList.add("ot2-on");
  var g=ph.querySelector('.tapc [data-tapact="guide"]');if(g&&!g.querySelector(".ts-hi")&&!g.classList.contains("ts-hi"))O.cta(g);
  O.paintSel(ph.querySelector(".tapc"));
  if(!playful()){var body=f.querySelector(".tcp-body")||f,b=RB(body),C={x:b.x+b.w/2,y:b.y+b.h/2};
    var cl=O.compLine(A,C,function(p){return p.x>b.x&&p.x<b.x+b.w&&p.y>b.y&&p.y<b.y+b.h},{sgn:-1});O.drawLine(G,cl.pts,3.9,sk);O.dbg.Q=cl.Q;O.subrow&&O.subrow(f,L);return"premium"}
  var core=f.querySelector(".tcp-bunch__core"),svg=core&&core.querySelector(".tcp-balloon");if(!svg)return"no balloon";
  var ball=core.querySelector(".ot2-ball");if(!ball){core.insertAdjacentHTML("afterbegin",'<span class="ts-ibtn__disc ot2-ball" aria-hidden="true"></span>');ball=core.firstElementChild;
    /* OT-61: the same gloss as the small balloons: the cream face a touch deeper so the component's white shine reads at their strength */
    ball.style.setProperty("--hand-face",mix(rgb(css("--ts-mat-balloon",ball)),rgb(css("--ts-ink")),playful()&&rgb(css("--ts-mat-balloon",ball))[0]>200?0.07:0));if(typeof handFitOne==="function")handFitOne(ball)}
  core.style.rotate="0deg";var sb=RB(svg),k=sb.w/232,C={x:sb.x+116*k,y:sb.y+100*k},rx=116*k,ry=104*k;
  var cl=O.compLine(A,C,function(p){var u=(p.x-C.x)/rx,v=(p.y-C.y)/(ry+10*k);return u*u+v*v<1},{sgn:-1}),pts=cl.pts,th=O.turn(C,cl.Q,8)+(O.wind?3:0)+(O.tilt||0);
  O.dbg.C=C;O.dbg.th=th;core.style.transformOrigin="116px 100px";core.style.rotate=F(th)+"deg";O.drawLine(G,pts,3.9,sk);
  var qi=pts.length-2,T=O.along(pts,qi,2*O.cm+4).p;O.T=T;
  var its=[].slice.call(f.querySelectorAll(".tcp-bunch > .tcp-bunch__item")),pic=its.filter(function(e){return e.classList.contains("tcp-bunch__item--pic")})[0],list=[];
  var place=function(e,dc,P){var r=RB(dc);e.style.left=F(parseFloat(e.style.left||0)+(P.x-(r.x+r.w/2))/k)+"px";e.style.top=F(parseFloat(e.style.top||0)+(P.y-(r.y+r.h/2))/k)+"px"};
  var sh=O.shift||{x:0,y:0};
  its.filter(function(e){return e!==pic}).forEach(function(e,i){var s=O.slots.a[i];if(!s)return;
    var dc=e.querySelector(".ts-ibtn__disc")||e;dc.style.rotate="0deg";place(e,dc,{x:C.x+s.x,y:C.y+s.y});list.push({e:e,dc:dc})});
  if(pic){var pd=pic.querySelector(".tcp-piece,.ts-ibtn__disc")||pic;place(pic,pd,{x:C.x+O.slots.pic.x,y:C.y+O.slots.pic.y});list.push({e:pic,dc:pd,pic:1})}
  list.forEach(function(o,i){var r=RB(o.dc),Cs={x:r.x+r.w/2,y:r.y+r.h/2},rise=Math.max(30,(T.y-Cs.y)*0.55),
      p2=O.cubic(T,{x:T.x+(Cs.x-T.x)*0.55,y:T.y-8},{x:Cs.x,y:Cs.y+rise},Cs),f2=O.foot(p2,Cs,r.w/2,r.h/2),a=O.turn(Cs,f2.p,30)+(O.wind?4:0);
    if(!ph.classList.contains("ot2-sq-hide")||o.pic)O.drawLine(G,p2,2.9,sk);if(o.pic)return;o.dc.style.transformOrigin="50% 50%";o.dc.style.rotate=F(a)+"deg";
    if(!o.dc.dataset.ot2t){o.dc.dataset.ot2t=1;o.dc.style.setProperty("--hand-tail","b 50%");if(typeof handFitOne==="function"){delete o.dc.dataset.handk;handFitOne(o.dc)}}
    var lb=o.e.querySelector(".ts-ibtn__label"),tx=lb?lb.textContent:"",fc=faceOf(o.dc),rp=O.along(p2,f2.i,13).p,hi=o.dc.classList.contains("ts-hi");
    if(tx)O.ribbon(L.hi,rp,tx,hi?css("--ts-accent"):fc.face,hi?css("--ts-on-accent"):roleInk(o.dc),sk.edge,a*0.3)});
  G.insertAdjacentHTML("beforeend",'<circle cx="'+F(T.x)+'" cy="'+F(T.y)+'" r="2.6" fill="'+sk.face+'" stroke="'+sk.edge+'" stroke-width="1.4"/>');
  O.subrow&&O.subrow(f,L);
  return"playful th="+F(th)};

/* OT-64..66: the Sub-row. Premium: the App tab row, compact buttons (icon over label) on one line. Playful: the Sub-row's Radial
   layout, a curved arc out of the Media balloon, above every balloon (z), three placements (a over, b fan down-left, c down the right
   edge). The chevron that closes it: on the Sub-row's line (its end) or on the Media button */
var CHEV='<svg viewBox="0 0 24 24" class="ot2-chev__i" aria-hidden="true"><path d="M6 15l6-6 6 6" fill="none" stroke="currentColor" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"/></svg>';
O.subrow=function(f,L){var open=ph.querySelector('.tapc [data-tapact="media"][aria-expanded="true"]');if(!open)return;
  var subs=[].slice.call(ph.querySelectorAll(".tapc .ts-subrow__subs .ts-btn,.tapc .ts-subrow__subs .ts-chip"));
  if(!playful()){ph.classList.add("ot2-sub-p");
    if(O.chev==="line"){var rule=ph.querySelector(".tapc .ts-subrow__rule");if(rule&&!ph.querySelector(".ot2-chev")){rule.parentElement.style.position="relative";rule.insertAdjacentHTML("afterend",'<button class="ot2-chev ot2-chev--line" aria-label="Close Media">'+CHEV+'</button>')}}
    else{var d=open.querySelector(".ts-ibtn__disc")||open;if(!open.querySelector(".ot2-chev"))d.insertAdjacentHTML("beforeend",'<span class="ot2-chev ot2-chev--btn" aria-hidden="true">'+CHEV+'</span>')}
    return}
  ph.classList.add("ot2-sub-b");var md=open.querySelector(".ts-ibtn__disc")||open,r=RB(md),M={x:r.x+r.w/2,y:r.y+r.h/2},n=subs.length,lay=O.subLayout,
    R={a:120,b:120,c:260}[lay],a0={a:275,b:90,c:12}[lay],a1={a:175,b:190,c:60}[lay],Mc=lay==="c"?{x:M.x-260,y:M.y-10}:M;
  var hi=L.hi,pts=[],h="";for(var i=0;i<n;i++){var t=n>1?i/(n-1):0.5,ang=(a0+(a1-a0)*t)*Math.PI/180;pts.push({x:Mc.x+R*Math.cos(ang),y:Mc.y+R*Math.sin(ang)})}
  /* the Sub-row's line as an arc: the short line under Media is its start, the long line runs through the types (OT-45 in radial) */
  var arc=[];for(var j=0;j<=24;j++){var aa=(a0+(a1-a0+(lay==="c"?6:14)*Math.sign(a1-a0))*j/24)*Math.PI/180;arc.push({x:Mc.x+R*Math.cos(aa),y:Mc.y+R*Math.sin(aa)})}
  arc.unshift(M);var acc=css("--ts-accent"),ed=css("--ts-ink");
  h+='<svg class="ot2-arc" width="'+ph.offsetWidth+'" height="'+ph.offsetHeight+'"><path d="'+O.pathD(arc)+'" fill="none" stroke="'+ed+'" stroke-width="5.6" stroke-linecap="round" opacity=".9"/><path d="'+O.pathD(arc)+'" fill="none" stroke="'+acc+'" stroke-width="3.2" stroke-linecap="round"/></svg>';
  subs.forEach(function(s,i){var ic=s.querySelector(".ts-icon"),tx=(s.textContent||"").trim();
    h+='<span class="ot2-rad" style="left:'+F(pts[i].x)+'px;top:'+F(pts[i].y)+'px">'+compHtml("iconButton",{icon:"star",label:tx,size:"s",role:"media",material:"balloon",context:"chrome",hook:"ot2-radb"})+'</span>';
    pts[i].ic=ic&&ic.outerHTML});
  hi.insertAdjacentHTML("beforeend",h);
  [].forEach.call(hi.querySelectorAll(".ot2-rad"),function(e,i){var ic=e.querySelector(".ts-icon");if(ic&&pts[i].ic)ic.outerHTML=pts[i].ic});
  if(typeof handFit==="function")handFit(hi);
  if(O.chev==="line"){var E=arc[arc.length-1];hi.insertAdjacentHTML("beforeend",'<button class="ot2-chev ot2-chev--end" style="left:'+F(E.x)+'px;top:'+F(E.y)+'px" aria-label="Close Media">'+CHEV+'</button>')}
  else hi.insertAdjacentHTML("beforeend",'<span class="ot2-chev ot2-chev--onb" style="left:'+F(M.x+r.w*0.36)+'px;top:'+F(M.y-r.h*0.36)+'px" aria-hidden="true">'+CHEV+'</span>')};

/* AT-24: pointing away (the marker leaves the screen; metres on the wall from the panel's anchor). The camera turns by a pan; the
   marker's screen point follows a wall label of the place. States: view · edge (panel slides to the edge, pulled by its line) ·
   squeeze (~2 m: pressed and deformed against the edge) · away (~4 m: pops into a lit CTA label: picture + name + pulsing arrow) */
O.OFF={view:0,edge:300,squeeze:520,away:760};
O.pan=function(state){var off=O.OFF[state];if(!off)return;O.A0={x:ui.tap.spot.A.x,y:ui.tap.spot.A.y};var lb=function(){var e=ph.querySelector("canvas.ts-model-wall");return e?RB(e).x:null};
  var cx0=ui.camX,x0=lb();ui.camX=cx0+0.01;camPaint();var x1=lb(),ppu=x0!=null&&x1!=null&&x1!==x0?(x1-x0)/0.01:-3000;ui.camX=cx0-off/ppu;camPaint();if(typeof tapRelayout==="function")tapRelayout();
  };
O.away=function(state,v){var f=ph.querySelector(".tap-float");if(!f)return"no float";var A0=O.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y},W=ph.offsetWidth;
  var off=O.OFF[state];if(!off){O.apply();return"view"}
  var A={x:A0.x-off,y:A0.y};O.Aov=A;var b=RB(f.querySelector(".tcp-bunch__core")||f.querySelector(".tcp-body")||f);
  /* the panel keeps on the screen and leans to the marker's side: it slides to the left edge (margin 10) */
  var dx=(state==="squeeze"?2:10)-b.x;if(playful()&&state!=="squeeze")dx+=68;O.shift={x:dx,y:0};ph.classList.add("ot2-on");if(playful()&&state==="squeeze")ph.classList.add("ot2-sq-hide");
  ph.classList.remove("ot2-sq-a","ot2-sq-b","ot2-sq-c","ot2-aw");
  [].forEach.call(ph.querySelectorAll(".ot2-cta"),function(e){e.remove()});
  var mainLbl=[].filter.call(ph.querySelectorAll(".mainc *, .wall *"),function(e){return e.children.length<3&&/Ribeira Palace/.test(e.textContent)&&e.offsetWidth<260})[0];
  ph.classList.add("ot2-away-on");
  if(state==="edge"){if(v==="b"){f.style.rotate="-6deg";O.tilt=-10}if(v==="c")f.style.scale="0.82";O.apply();return"edge"}
  if(state==="squeeze"){ph.classList.add("ot2-sq-"+v);f.style.transformOrigin="0% 50%";
    if(v==="a"){f.style.scale="0.62 1";f.style.setProperty("border-radius","40%")}
    if(v==="b"){f.style.transform=(f.style.transform||"")+" perspective(600px) rotateY(48deg)"}
    if(v==="c"){f.style.scale="0.55"}
    O.apply();return"squeeze"}
  /* away: the panel pops; a lit CTA label at the edge on the marker's side */
  f.style.visibility="hidden";ph.classList.add("ot2-aw");var L=O.layers();L.lo.querySelector(".ot2-g").innerHTML="";L.hi.innerHTML="";
  var bg="";[].some.call(f.querySelectorAll("*"),function(e){var b=getComputedStyle(e).backgroundImage;if(b&&b.indexOf("url(")===0){bg=b;return true}});
  var y=Math.max(200,Math.min(620,A.y-120)),h;
  if(v==="a")h='<div class="ot2-cta ot2-cta--a ts-hi" style="top:'+y+'px"><span class="ot2-cta__ar">'+CHEV+'</span><span class="ot2-cta__pic" style="background-image:'+bg.replace(/"/g,"'")+'"></span><span class="ot2-cta__t"><b>The Ribeira Palace</b><i>4 m ← turn left</i></span></div>';
  else if(v==="b")h='<div class="ot2-cta ot2-cta--b ts-hi" style="top:'+y+'px"><span class="ot2-cta__pic" style="background-image:'+bg.replace(/"/g,"'")+'"></span><span class="ot2-cta__ar">'+CHEV+'</span></div>';
  else h='<div class="ot2-cta ot2-cta--c ts-hi" style="top:'+y+'px"><span class="ot2-cta__ar">'+CHEV+'</span><span class="ot2-cta__t"><b>The Ribeira Palace</b></span></div>';
  L.hi.insertAdjacentHTML("beforeend",h);if(typeof handFit==="function")handFit(L.hi);return"away"};

var st=document.createElement("style");st.id="ot2css";st.textContent=[
 ".ot2-low{position:absolute;left:0;top:0;z-index:1;pointer-events:none;overflow:visible}",
 ".ot2-hi{position:absolute;inset:0;z-index:4;pointer-events:none}.ot2-rib{position:absolute;overflow:visible}",
 /* OT-59: the Lab's own line, ties, tail and SVG balloon give way to the component */
 ".ot2-on svg.tcp-line,.ot2-on .tcp-ties,.ot2-on .tap-tail,.ot2-on .tcp-balloon{visibility:hidden}",
 ".ot2-on .tcp-bunch__item:not(.tcp-bunch__item--pic) .ts-ibtn__label{visibility:hidden}",".ot2-on .tcp-bunch .tcp-minib.tcp-minib{border-image:none!important;background:transparent!important;box-shadow:none!important}",".ot2-spec-on .wall{visibility:hidden}",
 /* OT-61 / AT-23 balloon: the main balloon is the same hand-drawn balloon (volume + gloss + knot) */
 ".ot2-ball{position:absolute;left:0;top:0;width:232px;height:208px;display:block;border:var(--ts-outline-width) solid transparent;background:transparent;border-image:var(--hand-up);"+
   "--hand:circle;--hand-face:var(--ts-mat-balloon);--hand-lip:var(--ts-lip-m);--hand-lip-col:var(--ts-shadow-hard);--hand-volume:on;--hand-tail:b 50%;box-sizing:border-box;pointer-events:none}",
 ".ot2-on .tcp-bunch__core>*:not(.ot2-ball){position:relative}",".ot2-on .tcp-bunch__core .tcp-body.tcp-body{background:transparent!important;box-shadow:none!important;border-image:none!important;border-color:transparent!important}",
 /* OT-63: the Premium Guide pill shows its icon */
 ".tapc .tap-b--pill .ts-icon{display:inline-block!important;width:18px;height:18px;margin-right:6px;fill:currentColor}",
 /* AT-22 CTA: on a pill button the hand shape is a pill; glass keeps .ts-hi's glow */
 ".ts-style-balloons .ot2-hi-btn.ts-hi{--hand:pill}.ts-btn.ts-hi{border-radius:var(--ts-pill-radius)}",
 /* AT-22 Selected, Glass: a neutral tint of the ink, ink icon, an inset ink edge, pressed in (no lift, no accent, no dark fill) */
 ".ts-ibtn.ts-ibtn--open:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc:not(.ts-hi),.ts-ibtn.ts-ibtn--selected:not(.ts-ibtn--material-balloon) .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc:not(.ts-hi){"+
   "background:color-mix(in srgb,var(--ts-ink) 16%,var(--ts-sheet-open));color:var(--ts-ink);box-shadow:inset 0 0 0 1.5px color-mix(in srgb,var(--ts-ink) 55%,transparent),inset 0 2px 4px color-mix(in srgb,var(--ts-ink) 22%,transparent);translate:0 1px}",
 ".ts-btn.ts-btn--open:not(.ts-hi){background:color-mix(in srgb,var(--ts-ink) 16%,var(--ts-sheet-open));color:var(--ts-ink);box-shadow:inset 0 0 0 1.5px color-mix(in srgb,var(--ts-ink) 55%,transparent)}",
 ".ts-ibtn--open .ts-ibtn__disc:not(.ts-hi) .ts-icon,.ts-btn--open:not(.ts-hi) .ts-icon{color:var(--ts-ink)!important}",
 ".ts-style-balloons .ts-ibtn.ts-ibtn--open .ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc.ts-ibtn__disc:not(.ts-hi){translate:0 var(--ts-lip-m);color:var(--ts-ink)}",
 ".ts-style-balloons .ts-ibtn.ts-ibtn--open:not(.ot2-cta-sel) .ts-ibtn__disc *,.ts-style-balloons .ts-ibtn.ts-ibtn--open.ts-ibtn--material-balloon .ts-ibtn__disc:not(.ts-hi) *{color:var(--ts-ink)!important}",
 /* AT-22 CTA + Selected: the CTA pressed in, with the gap ring */
 ".ot2-cta-sel .ts-hi,.ot2-cta-sel.ts-hi{translate:0 1px!important;box-shadow:0 0 0 var(--ts-focus-gap) var(--ts-dot-ring),0 0 0 calc(var(--ts-focus-gap) + var(--ts-chosen-border)) var(--ts-accent-ring),0 0 var(--ts-space-4) var(--ts-space-1) var(--ts-accent-ring)!important;background:var(--ts-accent)!important;color:var(--ts-on-accent)!important}",
 ".ot2-cta-sel .ts-hi *,.ot2-cta-sel.ts-hi *{color:var(--ts-on-accent)!important}",
 ".ts-style-balloons .ot2-cta-sel .ts-hi.ts-hi,.ts-style-balloons .ot2-cta-sel.ts-hi.ts-hi{background:transparent!important;box-shadow:none!important;--hand-ring:var(--ts-accent-ring)}",
 ".ts-hi,.ts-hi .ts-icon{color:var(--ts-on-accent)!important}",

 /* B: Premium dark Guide = CTA even over media */
 ".tapc .ts-btn.ts-hi.ts-hi.ts-hi{background:var(--ts-accent)!important;color:var(--ts-on-accent)!important;box-shadow:var(--ts-solid-volume),var(--ts-solid-drop),0 0 var(--ts-space-4) var(--ts-space-1) var(--ts-accent-ring)!important}",
 /* OT-64: compact Sub-row buttons, icon over label, one line */
 ".ot2-sub-p .ts-subrow__subs .ts-btn.ts-btn.ts-btn{flex-direction:column;height:auto;min-height:44px;padding:4px 8px 3px;gap:2px;font-size:11.5px;line-height:1.1}",
 ".ot2-sub-p .ts-subrow__subs .ts-btn .ts-icon{width:20px;height:20px;margin:0}",
 ".ot2-sub-b .tapc .ts-subrow__subs,.ot2-sub-b .tapc .ts-subrow__rule,.ot2-sub-b .tapc .ts-subrow__row{visibility:hidden}",
 ".ot2-arc{position:absolute;left:0;top:0;overflow:visible}.ot2-rad{position:absolute;translate:-50% -30%;z-index:2}.ot2-rad .ts-ibtn__label{font-size:11px;font-weight:800;background:var(--ts-sheet-open);padding:1px 5px;border-radius:7px;margin-top:2px}",
 ".ot2-sq-hide .tcp-bunch__item:not(.tcp-bunch__item--pic),.ot2-sq-hide .ot2-rib{visibility:hidden}",
 ".ot2-rad .ts-ibtn.ts-ibtn{border-image:none!important;background:none!important;box-shadow:none!important}",
 ".ot2-rad .ts-ibtn__disc{width:40px!important;height:40px!important}",
 /* OT-66 chevrons */
 ".ot2-chev{display:grid;place-items:center;border:0;padding:0;border-radius:50%;background:var(--ts-sheet-open);color:var(--ts-ink);box-shadow:0 0 0 1.5px var(--ts-ink),0 2px 6px rgba(0,0,0,.25)}",
 ".ot2-chev__i{width:16px;height:16px}.ot2-chev--line{position:absolute;right:-4px;top:-13px;width:26px;height:26px;z-index:3}",
 ".ot2-chev--btn{position:absolute;right:-6px;top:-6px;width:20px;height:20px}.ot2-chev--btn .ot2-chev__i{width:13px;height:13px}",
 ".ot2-chev--end{position:absolute;width:28px;height:28px;translate:-50% -50%;z-index:3}.ot2-chev--onb{position:absolute;width:22px;height:22px;translate:-50% -50%;z-index:3}",
 ".ts-style-balloons .ot2-chev{box-shadow:0 0 0 2px var(--ts-outline),2px 3px 0 var(--ts-shadow-hard)}",
 /* AT-24 away: the lit CTA label at the edge, the arrow pulsing toward the marker */
 ".ot2-cta{position:absolute;left:8px;display:flex;align-items:center;gap:8px;padding:6px 12px 6px 6px;border-radius:999px;z-index:5;animation:none}",
 ".ot2-cta--a{box-shadow:0 0 0 3px color-mix(in srgb,var(--ts-accent) 35%,transparent),0 0 26px 6px var(--ts-accent-ring),var(--ts-solid-drop)!important}",
 ".ot2-cta__pic{width:46px;height:46px;border-radius:50%;background-size:cover;background-position:center;box-shadow:0 0 0 2px var(--ts-on-accent)}",
 ".ot2-cta__t{display:flex;flex-direction:column;font:700 14px/1.15 var(--ts-font-ui,inherit);color:var(--ts-on-accent)}.ot2-cta__t i{font-style:normal;font-weight:600;font-size:11.5px;opacity:.9}",
 ".ot2-cta__ar{width:26px;height:26px;display:grid;place-items:center;rotate:-90deg;color:var(--ts-on-accent)}.ot2-cta__ar .ot2-chev__i{width:22px;height:22px}",
 ".ot2-cta__ar::after{content:'';position:absolute;width:30px;height:30px;border-radius:50%;box-shadow:0 0 0 3px var(--ts-on-accent);opacity:.45}",
 ".ot2-cta--b{padding:6px;flex-direction:row}.ot2-cta--b .ot2-cta__pic{width:58px;height:58px}.ot2-cta--c{padding:8px 14px 8px 8px}",
 ".ts-style-balloons .ot2-cta{border:var(--ts-outline-width) solid transparent;background:transparent;box-shadow:none!important;border-image:var(--hand-up);--hand:pill;--hand-face:var(--ts-accent);--hand-lip:var(--ts-lip-m);--hand-lip-col:var(--ts-shadow-hard);--hand-volume:on}",
 ".ts-style-balloons .ot2-cta--b{--hand:box;--hand-r:30px}",
 /* the specimen boards */
 ".ot2-board{position:absolute;left:14px;right:14px;top:70px;z-index:6;padding:14px 14px 16px;border-radius:22px;background:color-mix(in srgb,var(--ts-sheet-open) 88%,transparent);backdrop-filter:blur(14px);box-shadow:0 8px 30px rgba(0,0,0,.25)}",
 ".ot2-board__t{font:800 13px/1.2 var(--ts-font-ui,inherit);color:var(--ts-ink);margin:0 0 10px;letter-spacing:.02em;text-transform:uppercase;opacity:.8}.ot2-board__t2{margin-top:16px}",
 ".ot2-board__r{display:flex;align-items:center;gap:16px;min-height:74px;border-top:1px solid color-mix(in srgb,var(--ts-ink) 12%,transparent)}",
 ".ot2-board__k{width:96px;font:700 13px/1.2 var(--ts-font-ui,inherit);color:var(--ts-ink)}.ot2-board__bar{justify-content:space-around}",
 ".ot2-spec{position:absolute;inset:0}.ot2-spec__it{position:absolute}.ot2-spec .ts-ibtn__label{display:none}",
 ".ot2-cap{position:absolute;translate:-50% 0;white-space:nowrap;font:800 11.5px/1 var(--ts-font-ui,inherit);color:var(--ts-ink);background:color-mix(in srgb,var(--ts-sheet-open) 90%,transparent);padding:5px 8px;border-radius:9px}"
].join("\n");document.head.appendChild(st)})();""
