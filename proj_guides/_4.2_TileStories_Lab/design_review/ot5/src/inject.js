/* OT1 mockup inject (page only, never src). Each piece names the decision it shows. */
(function(){if(window.OT1)return;window.OT1={on:true};var B=TAP_DECL.bunch;
/* OT-56: per-slot places of the bunch, shares of the balloon's width from the hand (x right, y up); Guide low-left, the rest climb the
   right side toward the picture balloon. d = disc share of the balloon width (OT-08: main ~27 %, others ~22 %), k the stable seed (OT-07) */
OT1.slots=[{x:-0.33,y:0.17,d:0.27,k:1},{x:0.33,y:0.15,d:0.22,k:0.96},{x:0.63,y:0.45,d:0.22,k:1.05},{x:0.72,y:0.80,d:0.22,k:0.93}];
OT1.sag=[-16,12,18,22];
var ballOf=function(e){return e.querySelector(".tcp-mini__ball,.tcp-piece,.ts-ibtn__disc,.ts-chip")||e};
var bunchMine=function(plan){return plan&&plan.body==="balloon"&&plan.place==="strings"&&!(ui.tap&&ui.tap.land)};
/* OT-55: the main string's last hand_pt falls plumb from the knot; the hand sits right under the tie */
var route0=tcpRoute;tcpRoute=function(A,E,kind,route,m,s){var pl=ui.tap&&ui.tap.plan;if(!OT1.on||!bunchMine(pl))return route0(A,E,kind,route,m,s);
  var H={x:E.x,y:E.y+B.hand_pt*s},p=route0(A,H,kind,route,m,s);return p.concat([E])};
var fit0=tcpBunchFit;tcpBunchFit=function(f,plan){if(!OT1.on||!bunchMine(plan))return fit0(f,plan);var bu=f.querySelector(".tcp-bunch");if(!bu)return;
  var core=bu.querySelector(".tcp-bunch__core"),its=[].slice.call(bu.querySelectorAll(":scope > .tcp-bunch__item"));core.style.position="relative";core.style.left=core.style.top="0px";
  var cw=core.offsetWidth,ch=core.offsetHeight,Hx=cw/2,Hy=ch+B.tie_h+B.hand_pt,btn=its.filter(function(e){return!e.classList.contains("tcp-bunch__item--pic")}),pic=its.filter(function(e){return e.classList.contains("tcp-bunch__item--pic")})[0],cen=[];
  btn.forEach(function(e,i){var S=OT1.slots[i%OT1.slots.length],d=Math.max(44,cw*S.d*S.k);e.style.setProperty("--d",d.toFixed(1)+"px")});
  btn.forEach(function(e,i){var S=OT1.slots[i%OT1.slots.length];cen.push({e:e,x:Hx+S.x*cw,y:Hy-S.y*cw})});
  if(pic)cen.push({e:pic,x:cw*B.pic_at[0],y:ch*B.pic_at[1]});
  var pts=cen.map(function(q){var bl=ballOf(q.e),bo=tcpIn(q.e,bl)||{x:0,y:0};return{e:q.e,x:q.x-bo.x-bl.offsetWidth/2,y:q.y-bo.y-bl.offsetHeight/2,w:q.e.offsetWidth,h:q.e.offsetHeight}});
  var x0=0,y0=0,x1=cw,y1=Hy+6;pts.forEach(function(q){x0=Math.min(x0,q.x);y0=Math.min(y0,q.y);x1=Math.max(x1,q.x+q.w);y1=Math.max(y1,q.y+q.h)});
  bu.style.width=(x1-x0).toFixed(1)+"px";bu.style.height=(y1-y0).toFixed(1)+"px";core.style.position="absolute";core.style.left=(-x0).toFixed(1)+"px";core.style.top=(-y0).toFixed(1)+"px";
  pts.forEach(function(q){q.e.style.left=(q.x-x0).toFixed(1)+"px";q.e.style.top=(q.y-y0).toFixed(1)+"px"})};
/* OT-06 + OT-58: every small balloon's string curves from its foot to the hand, in the line's own skin */
var ties0=tcpTiesDraw;tcpTiesDraw=function(f,pts,org,s,plan){if(!OT1.on||!bunchMine(plan))return ties0(f,pts,org,s,plan);var bu=f.querySelector(".tcp-bunch"),bo=bu&&tcpIn(f,bu);if(!bo||!pts||pts.length<2)return;
  var w=(TAP_DECL.line_pt[plan.line]||3)*0.7,hw=w+2*TAP_DECL.halo_pt*0.8,at=tcpTieAt(pts,B.hand_pt*s),hx=(at.x-org.x)/s-bo.x,hy=(at.y-org.y)/s-bo.y,h="",i=0,
    seg=function(d){return'<path class="tcp-ties__halo" d="'+d+'" style="stroke-width:'+hw.toFixed(1)+'px"/><path class="tcp-ties__core" d="'+d+'" style="stroke-width:'+w.toFixed(1)+'px"/>'};
  [].forEach.call(bu.querySelectorAll(":scope > .tcp-bunch__item:not(.tcp-bunch__item--pic)"),function(e){var r=tcpIn(f,ballOf(e));if(!r)return;var x0=r.x+r.w/2-bo.x,y0=r.y+r.h-bo.y,sg=OT1.sag[i%OT1.sag.length];i++;
    var cx=x0*0.45+hx*0.55+sg,cy=y0+(hy-y0)*0.55;h+=seg("M"+x0.toFixed(1)+" "+y0.toFixed(1)+" Q"+cx.toFixed(1)+" "+cy.toFixed(1)+" "+hx.toFixed(1)+" "+hy.toFixed(1))});
  h+='<circle class="ot1-hand" cx="'+hx.toFixed(1)+'" cy="'+hy.toFixed(1)+'" r="3.2"/>';
  var old=bu.querySelector(":scope > .tcp-ties");if(old)old.remove();bu.insertAdjacentHTML("afterbegin",'<svg class="tcp-ties" aria-hidden="true">'+h+'</svg>')};
/* OT-19 + WP-45: the line a little thicker, its edge thin */
TAP_DECL.line_pt.string=4.2;TAP_DECL.halo_pt=0.9;
var css=[
 /* OT-19 / WP-45 / OT-58: the line and the ties in the panel's face colour, the contrast held by a thin ink edge */
 "svg.tcp-line,.tapc .tcp-ties{--ot1-face:var(--ts-ontap-face);--ot1-edge:var(--ts-ontap-ink)} .ts-style-balloons svg.tcp-line,.ts-style-balloons .tcp-ties{--ot1-face:var(--ts-mat-balloon);--ot1-edge:var(--ts-ink)}",
 "svg.tcp-line .tcp-line__halo,.tapc .tcp-ties__halo{stroke:var(--ot1-edge)} svg.tcp-line .tcp-line__core,.tapc .tcp-ties__core{stroke:var(--ot1-face)}",
 "svg.tcp-line .tcp-joint,.tapc .ot1-hand{fill:var(--ot1-face);stroke:var(--ot1-edge);stroke-width:1.5px}",
 /* OT-20 / OT-C2: no ring over a marker that shows; it is selected by its colour only */
 "svg.tcp-line .tcp-ring,svg.tcp-line .tcp-ring__halo,svg.tcp-line .tcp-ring__dot{display:none}",
 /* OT-07 / OT-08: the disc's size from its slot */
 ".tapc .tcp-bunch__item .ts-ibtn__disc.ts-ibtn__disc{width:var(--d,var(--ts-icon-button-m));height:var(--d,var(--ts-icon-button-m))}",
 /* OT-12 / OT-13 / OT-C3 (App tab 1.2.4, new default): Main = accent in every material (the material sets the surface, never the kind's face) */
 ".ts-style-balloons .ts-ibtn--material-balloon.ts-ibtn--main .ts-ibtn__disc.ts-ibtn__disc{--hand-face:var(--ts-accent);color:var(--ts-on-accent)}"
].join("\n");
var st=document.createElement("style");st.id="ot1css";st.textContent=css;document.head.appendChild(st)})();""
