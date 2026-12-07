/* OT5 (page only, never src), on top of OT4 (inject6/7). OT-79 Playful buttons closer to the main balloon; AT-41 Premium small
   panel words sit on the row; AT-42 the 4 m small panel's chevron (blinking) + steady edge glow; AT-43 the chevron and the squeeze
   on the edge where the line leaves the screen (any of 4); AT-44 glow tokens per look x mode. */
(function(){if(!window.OT4||window.OT5)return;var O=OT4,O3=OT3,Q=OT2,X=window.OT5={dir:"l"};
var playful=function(){return ph.classList.contains("ts-style-balloons")||!!ph.querySelector(".ts-style-balloons")||document.body.classList.contains("ts-style-balloons")};
var css=function(n,el){return getComputedStyle(el||ph).getPropertyValue(n).trim()};
var RB=function(e){var b=e.getBoundingClientRect(),p=ph.getBoundingClientRect(),k=p.width/ph.offsetWidth;return{x:(b.left-p.left)/k,y:(b.top-p.top)/k,w:b.width/k,h:b.height/k}};
var F=function(v){return(+v).toFixed(1)};var lerp=function(a,b,t){return a+(b-a)*t};
var lum=function(c){var m=c.match(/[\d.]+/g);if(!m)return 0;return(.2126*m[0]+.7152*m[1]+.0722*m[2])/255};

/* OT-79: the button balloons move in toward the main balloon (their ribbons may touch it, the lines pass a little behind it).
   Mutated in place so OT4's reset copies and the 2→4 m interpolation start from the new spread */
[[134,-112],[150,-40],[150,34],[136,106]].forEach(function(p,i){var s=O3.slotsR[i];if(s){s.x=p[0];s.y=p[1]}});

/* AT-44 glow tokens per look x mode: ring (crisp gold line), halo (alpha, blur, spread), edge glow (peak, mid), burst, Playful rim
   + two drop-shadows. Dark modes: the same gold, far less light (no "lighthouse") */
X.TOK={pl:{rw:"2px",ra:"100%",ha:"42%",hb:"12px",hs:"2px",ea:"72%",eb:"24%",bu:"1"},
       pd:{rw:"1.5px",ra:"78%",ha:"22%",hb:"10px",hs:"0px",ea:"40%",eb:"12%",bu:".55"},
       fl:{rw:"2px",ra:"100%",ha:"40%",hb:"11px",hs:"1px",ea:"66%",eb:"22%",bu:"1",rim:"#fff",d1:"5px",d1a:"70%",d2:"11px",d2a:"38%"},
       fd:{rw:"1.5px",ra:"75%",ha:"20%",hb:"9px",hs:"0px",ea:"38%",eb:"10%",bu:".65",rim:"rgba(255,244,214,.45)",d1:"4px",d1a:"46%",d2:"9px",d2a:"20%"}};
X.old=0;
X.tok=function(){var dark=lum(css("--ts-ink"))>.5,k=(playful()?"f":"p")+(dark?"d":"l"),t=X.TOK[k];X.k=k;ph.classList.toggle("ot5-tok",!X.old);
  for(var n in t)ph.style.setProperty("--g-"+n,t[n]);if(!t.rim){ph.style.setProperty("--g-rim","#fff");ph.style.setProperty("--g-d1","5px");ph.style.setProperty("--g-d1a","70%");ph.style.setProperty("--g-d2","11px");ph.style.setProperty("--g-d2a","38%")}return k};
var GM="var(--ts-wall-mark)",MIX=function(a){return"color-mix(in srgb,"+GM+" "+a+",transparent)"};
X.halo=function(){return"0 0 0 var(--g-rw) "+MIX("var(--g-ra)")+",0 0 var(--g-hb) var(--g-hs) "+MIX("var(--g-ha)")+",0 6px 14px rgba(0,0,0,.22)"};
X.drop=function(){return"drop-shadow(0 0 1.5px var(--g-rim)) drop-shadow(0 0 var(--g-d1) "+MIX("var(--g-d1a)")+") drop-shadow(0 0 var(--g-d2) "+MIX("var(--g-d2a)")+")"};
var NO=O.navOne;O.navOne=function(n){NO(n);if(X.old)return;X.tok();n.style.setProperty(playful()?"filter":"box-shadow",playful()?X.drop():X.halo(),"important")};

/* the edge chevron: the small gold chevron (dark outline for the wall), pointing out of the screen toward the marker */
var CHV='<svg viewBox="0 0 24 24"><path d="M15 5l-7 7 7 7" fill="none" stroke="#3d2602" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/><path d="M15 5l-7 7 7 7" fill="none" stroke="'+GM+'" stroke-width="3.2" stroke-linecap="round" stroke-linejoin="round"/></svg>';
X.cue=function(e,pos,fr,glowFr){var L=Q.layers(),FR=["o0","o1","o2"],gp=e==="l"||e==="r"?"top:"+F(pos-170)+"px":"left:"+F(pos-170)+"px",cp=e==="l"||e==="r"?"top:"+F(pos-13)+"px":"left:"+F(pos-13)+"px";
  L.hi.insertAdjacentHTML("beforeend",'<span class="ot4-x ot5-glow ot5-glow--'+e+" "+FR[glowFr==null?2:glowFr]+'" style="'+gp+'"></span><span class="ot4-x ot5-chv ot5-chv--'+e+" "+FR[fr==null?2:fr]+'" style="'+cp+'">'+CHV+"</span>")};

/* AT-43: where the line leaves the screen. Sample the longest line path in the low layer; the first crossing of the screen frame
   gives the edge (l, r, t, b) and the coordinate along it */
X.exit=function(){var L=Q.layers(),W=ph.offsetWidth,H=ph.offsetHeight,best=null,bl=0,pr=ph.getBoundingClientRect(),k=pr.width/W;
  [].forEach.call(L.lo.querySelectorAll("path"),function(p){try{var l=p.getTotalLength();if(l>bl&&getComputedStyle(p).visibility!=="hidden"){bl=l;best=p}}catch(e){}});
  if(!best)return null;var m=best.getScreenCTM(),pts=[];for(var i=0;i<=240;i++){var q=best.getPointAtLength(bl*i/240),s=new DOMPoint(q.x,q.y).matrixTransform(m);pts.push({x:(s.x-pr.left)/k,y:(s.y-pr.top)/k})}
  var ins=function(p){return p.x>=0&&p.x<=W&&p.y>=0&&p.y<=H};
  for(i=1;i<pts.length;i++)if(ins(pts[i-1])!==ins(pts[i])){var a=ins(pts[i-1])?pts[i-1]:pts[i],o=ins(pts[i-1])?pts[i]:pts[i-1];
    var e=o.x<0?"l":o.x>W?"r":o.y<0?"t":"b";return{e:e,pos:e==="l"||e==="r"?a.y:a.x}}
  return null};

/* AT-43 the 2→4 m pull, generalised to the four edges: the marker off-screen on side d; the panel slides to that edge and
   flattens against it (scale on the axis across the edge), the shock waves / packed bunch on that side; the chevron and the
   glow sit where the line leaves the screen */
X.def=function(t,v,d){d=d||X.dir;var f=ph.querySelector(".tap-float");if(!f)return"no float";var pf=playful(),A0=Q.A0||{x:ui.tap.spot.A.x,y:ui.tap.spot.A.y},off=700+90*t,W=ph.offsetWidth,H=ph.offsetHeight;O.t=t;
  Q.Aov={x:A0.x+(d==="l"?-off:d==="r"?off:0),y:A0.y+(d==="t"?-off:d==="b"?off:0)};O3.on=1;ph.classList.add("ot3-on","ot3-aw-squeeze");
  var b=RB(f.querySelector(".tcp-bunch__core")||f.querySelector(".tcp-body")||f),pad=pf?50:30;
  var fa=RB(f);Q.shift=d==="l"?{x:pad-b.x,y:0}:d==="r"?{x:W-(pf?24:pad)-(pf?fa.x+fa.w:b.x+b.w),y:0}:d==="t"?{x:0,y:(pf?96:70)-b.y}:{x:0,y:H-150-b.y-b.h};Q.cm=lerp(4.2,2.4,t);
  var org={l:"0% 50%",r:"100% 50%",t:"50% 0%",b:"50% 100%"}[d],k1=pf?.3:.36,k2=pf?.14:.05,hz=d==="l"||d==="r";f.style.transformOrigin=org;
  f.style.scale=hz?F(1-k1*t)+" "+F(1-k2*t):F(1-k2*t)+" "+F(1-k1*t);
  if(pf){var SL=O3.slotsR0,PK=[{x:86,y:-70},{x:104,y:-22},{x:100,y:26},{x:80,y:70}];O3.slotsR=SL.map(function(s,i){return{x:lerp(s.x,PK[i].x,t),y:lerp(s.y,PK[i].y,t)}});O.freeTurn=1}
  if(v==="d"){f.style.transformOrigin="50% 0%";f.style.rotate=F(4+9*t)+"deg"}
  var r=O.open(),L=Q.layers(),fb=RB(f.querySelector(".tcp-body")||f.querySelector(".tcp-bunch__core")||f);
  [].forEach.call(L.hi.querySelectorAll(".ot4-glow,.ot3-ea,.ot5-glow,.ot5-chv"),function(e){e.remove()});
  var x=X.exit()||{e:d,pos:hz?fb.y+fb.h/2:fb.x+fb.w/2};X.cue(x.e,Math.max(60,Math.min((x.e==="l"||x.e==="r"?H:W)-60,x.pos)),pf?O.fr:2,pf?O.fr:2);
  var h="",gm=css("--ts-wall-mark"),ink=css("--ts-ink");
  if(!pf){var cx=fb.x+fb.w/2,cy=fb.y+fb.h/2;for(var i=0;i<1+Math.round(2*t+0.4);i++){var R=14+i*15+10*t,pth;
      if(d==="l"){var X0=fb.x-2;pth="M"+F(X0)+" "+F(cy-R*1.9)+" Q"+F(X0+R)+" "+F(cy)+" "+F(X0)+" "+F(cy+R*1.9)}
      else if(d==="r"){var X1=fb.x+fb.w+2;pth="M"+F(X1)+" "+F(cy-R*1.9)+" Q"+F(X1-R)+" "+F(cy)+" "+F(X1)+" "+F(cy+R*1.9)}
      else if(d==="t"){var Y0=fb.y-2;pth="M"+F(cx-R*1.9)+" "+F(Y0)+" Q"+F(cx)+" "+F(Y0+R)+" "+F(cx+R*1.9)+" "+F(Y0)}
      else{var Y1=fb.y+fb.h+2;pth="M"+F(cx-R*1.9)+" "+F(Y1)+" Q"+F(cx)+" "+F(Y1-R)+" "+F(cx+R*1.9)+" "+F(Y1)}
      h+='<path d="'+pth+'" fill="none" stroke="'+gm+'" stroke-width="'+F(3.2-i*.7)+'" opacity="'+F((.5+.4*t)-i*.2)+'" stroke-linecap="round"/>'}}
  else{var n=Math.round(1+3*t);for(var j=0;j<n;j++){var bx=fb.x+20+((j*37)%60),by=fb.y+fb.h*0.9-j*26,rr=3+(j%3)*2;h+='<circle cx="'+F(bx)+'" cy="'+F(by)+'" r="'+rr+'" fill="none" stroke="'+ink+'" stroke-width="1.6" opacity=".7"/>'}}
  L.hi.insertAdjacentHTML("beforeend",'<svg class="ot4-x ot3-rip" width="'+W+'" height="'+H+'">'+h+"</svg>");return r};
O3.slotsR0=O3.slotsR.slice();
var D7=O.def;O.def=function(t,v){if(X.old)return D7(t,v);return X.def(t,v,X.dir)};

/* AT-42: the 4 m small panel. The cartoon arrow becomes the small gold chevron, blinking, in the gap between the screen edge and
   the photo; the screen-edge glow stays on (steady) after the burst. d = "t": the panel hugs the top edge, chevron above the photo */
var S7=O.small;O.small=function(arw,fr){if(X.old)return S7(arw,fr);X.tok();var r=S7("b",fr),L=Q.layers();if(r!=="small")return r;
  [].forEach.call(L.hi.querySelectorAll(".ot4-arw,.ot4-glow"),function(e){e.remove()});var sm=L.hi.querySelector(".ot4-sm");if(!sm)return r;
  var bf=fr==null?O.fr:fr;
  if(X.dir==="t"){var W=ph.offsetWidth,A0=Q.A0||{x:ui.tap.spot.A.x},cx=Math.max(110,Math.min(W-110,A0.x));sm.classList.add("ot5-sm--t");sm.style.top="0px";
    var w=RB(sm).w;sm.style.left=F(cx-w/2)+"px";var p=sm.querySelector(".ot2-cta__pic"),pb=RB(p);X.cue("t",pb.x+pb.w/2,bf,2)}
  else{var pic=sm.querySelector(".ot2-cta__pic"),pb2=RB(pic);X.cue("l",pb2.y+pb2.h/2,bf,2)}
  return r};

/* frame 0 of the burst: its light follows the burst token */
var B7=O.burst;O.burst=function(fr,v){var r=B7(fr,v);if(fr===0&&!X.old)[].forEach.call(ph.querySelectorAll(".ot4-fx"),function(e){e.classList.add("ot5-burst")});if(fr===1&&!X.old){var g=ph.querySelector(".ot4-glow.o1");if(g)g.classList.replace("o1","o2")}return r};

/* AT-41 Premium small panel: the words sit low, right on the button row (no gap); the photo shows above them */
var OP=O.open;O.open=function(){X.tok();var r=OP();if(!X.old&&!playful())X.low();return r};
X.low=function(){var f=ph.querySelector(".tap-float"),w=f&&f.querySelector(".tcp-words"),row=f&&f.querySelector(".tcp-row");if(!w||!row)return;
  var sc=(f.style.scale||"1 1").split(" "),sy=+(sc[1]||sc[0])||1,k=ph.getBoundingClientRect().width/ph.offsetWidth,mt=parseFloat(getComputedStyle(w).marginTop)||0,gap=row.getBoundingClientRect().top-w.getBoundingClientRect().bottom;
  w.style.setProperty("margin-top",F(Math.max(0,mt+gap/(k*sy)-4))+"px","important")};
var ST=O.states;O.states=function(){X.tok();return ST()};
X.reset=function(){X.dir="l";X.old=0;ph.classList.remove("ot5-low","ot5-tok")};

var st=document.createElement("style");st.id="ot5css";st.textContent=[
 /* AT-41 */
 
 /* AT-42/43 edge cue */
 ".ot5-glow{position:absolute;z-index:6;pointer-events:none}",
 ".ot5-glow--l,.ot5-glow--r{width:30px;height:340px}.ot5-glow--t,.ot5-glow--b{height:30px;width:340px}",
 ".ot5-glow--l{left:0;background:radial-gradient(ellipse at 0% 50%,"+MIX("var(--g-ea,90%)")+" 0%,"+MIX("var(--g-eb,35%)")+" 45%,transparent 72%)}",
 ".ot5-glow--r{right:0;background:radial-gradient(ellipse at 100% 50%,"+MIX("var(--g-ea,90%)")+" 0%,"+MIX("var(--g-eb,35%)")+" 45%,transparent 72%)}",
 ".ot5-glow--t{top:0;background:radial-gradient(ellipse at 50% 0%,"+MIX("var(--g-ea,90%)")+" 0%,"+MIX("var(--g-eb,35%)")+" 45%,transparent 72%)}",
 ".ot5-glow--b{bottom:0;background:radial-gradient(ellipse at 50% 100%,"+MIX("var(--g-ea,90%)")+" 0%,"+MIX("var(--g-eb,35%)")+" 45%,transparent 72%)}",
 ".ot5-chv{position:absolute;z-index:9;width:26px;height:26px;pointer-events:none}.ot5-chv svg{width:100%;height:100%;display:block}",
 ".ot5-chv--l{left:3px}.ot5-chv--r{right:3px;rotate:180deg}.ot5-chv--t{top:3px;rotate:90deg}.ot5-chv--b{bottom:3px;rotate:-90deg}",
 ".ot5-glow.o0{opacity:.25}.ot5-glow.o1{opacity:.6}.ot5-chv.o0{opacity:.2}.ot5-chv.o1{opacity:.6}",
 ".ot4-sm.ot5-sm--t{border-radius:0 0 22px 22px!important;padding:30px 14px 8px 12px!important;flex-direction:row}",
 ".ot4-sm.ot5-sm--t.ot4-sm--pf{padding:34px 16px 10px 14px!important}",
 /* AT-44: every glow reads the tokens */
 "#ph.ot5-tok .ts-ibtn.ot3-cta:not(.ts-ibtn--material-balloon) .ts-ibtn__disc,#ph.ot5-tok .ts-btn.ot3-cta:not(.ot3-sel),#ph.ot5-tok .ts-navbar__icon.ot4-navcta.ts-hi{box-shadow:"+X.halo()+"!important}",
 "#ph.ot5-tok .ot3-lit,#ph.ot5-tok .ot3-ea{box-shadow:"+X.halo()+"!important}",
 "#ph.ot5-tok .ot4-sm:not(.ot4-sm--pf){box-shadow:"+X.halo()+"!important}#ph.ot5-tok .ot4-sm .ot2-cta__pic{box-shadow:0 0 0 var(--g-rw) "+MIX("var(--g-ra)")+"!important}",
 "#ph.ot5-tok .ts-ibtn--material-balloon.ot3-cta .ts-ibtn__disc,#ph.ot5-tok .ts-style-balloons .ot3-cta .ts-ibtn__disc,#ph.ot5-tok.ts-style-balloons .ot3-cta .ts-ibtn__disc,#ph.ot5-tok .ot4-sm--pf{filter:"+X.drop()+"!important}",
 "#ph.ot5-tok .ot4-fx.ot5-burst{opacity:var(--g-bu)}",
 "#ph.ot5-tok .ot4-fly--pf{filter:drop-shadow(0 0 var(--g-d1) "+MIX("var(--g-d1a)")+")}"
].join("\n");document.head.appendChild(st);
X.tok()})();""
