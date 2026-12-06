/* The placement gestures' geometry (P8.1, _3.9 §4 "The placement gestures fix the corner cases"): the one home of the places and the
   path both placers read, the tips' gdSolve (guidance/present.js) and the tour's besideWords (guide/dock.js), and the peek
   (mascot/peek.js). Pure where it can be: every box in the phone's px ({l, t, r, b}), the figure as its opaque part inside its host's box
   ({l, t, w, h} from the box's top-left). The records' knobs (mascot/gestures.js: edge, sit, hop) come through the director's
   gestureMay, so Mascot Off, Calm, Reduce Motion and the liveliness' gain apply once.
   - The edge lean: a place at each side of the phone, the figure partly past the screen's edge (the share in_view kept in the phone;
     the phone clips the rest), side on (mascot/azu3d.js's stance); its costs read only the part that shows.
   - The sit: a point on a block's top edge where the figure's part above the edge and its front arm below it cover no words; the peek
     rises from the same point.
   - The hop over: an arc whose lowest point over what lies between (a block, its words, its picture, a marker) clears its top, with
     the record's lift above it (Calm lower); its pose crouch, air, land by phase.
   Unity: AzuPlacement (plain C#, EditMode-tested), read by the tip's solver and the tour's MascotService; the clip by the screen's
   RectMask. */
/* how far the visible figure may stand from its target and still read as pointing (px); further costs 1 a px (the look-at turns the
   head to it: a place a little further away still points) */
var AZ_EDGE_REACH=110;
/* the edge place's cost: after every place whose bubble sits beside the head (0, 30, 60: right, left, above), before a bubble above or
   below the head (60 + 60, 90 + ...): so it wins where today's places cover words or a marker, or leave the bubble no side */
var AZ_EDGE_COST=61;
/* the edge lean's box for a side ("left" | "right") of a phone W wide: the figure (fr, its frontal box in the host's box) placed so its
   in_view share stays in the phone; y the box's top. Returns the box {l, t, r, b} (w, h the host's) */
function azEdgeBox(side,W,fr,w,h,y,inView){var l=side==="right"?W-fr.l-inView*fr.w:inView*fr.w-fr.l-fr.w;l=Math.round(l);y=Math.round(y);return{l:l,t:y,r:l+w,b:y+h}}
/* the part of a box inside the phone (0..W): the pixels that show */
function azShown(b,W,H){return{l:Math.max(0,b.l),t:Math.max(0,b.t),r:Math.min(W,b.r),b:Math.min(H==null?1e9:H,b.b)}}
/* the share of a figure's width inside the phone */
function azInView(F,W){var w=F.r-F.l;return w>0?Math.max(0,Math.min(W,F.r)-Math.max(0,F.l))/w:0}
/* the edge record's knobs now (the director's: Calm, Reduce Motion, the gain), or null when it may not play (Mascot Off) */
function azEdgeNow(){var d=gestureMay("edge");return d.ok?d.o:null}

/* ----- the sit: a point on a block's top edge (the peek's too) ----- */
/* the figure's part above the edge (fig: its opaque box in the sit box, 0..1 of the box; the box's bottom on the edge) and, below the
   edge, its front arm (arm: its opaque box, 0..1 of the box, or null): for a sit box w x h at x (its left), the edge at y. Returns
   [above, below] boxes in the phone's px */
function azSitParts(x,y,w,h,fig,arm){var top=y-h,out=[{l:x+fig.l*w,t:top+fig.t*h,r:x+fig.r*w,b:Math.min(y,top+fig.b*h)}];
  if(arm&&arm.b*h+top>y)out.push({l:x+arm.l*w,t:Math.max(y,top+arm.t*h),r:x+arm.r*w,b:top+arm.b*h});return out}
/* the block's visible surface (call 96 b): the top of the first box that paints inside it (a background, a border, a shadow, a picture,
   or a word's ink), never the element's own box, which starts above the card's surface (its top padding, the eyebrow's room). Returns
   {l, t, r, b} in the phone's px (l / r / b the block's), or null when nothing in it paints. Unity: the first VisualElement under the
   block's root whose resolvedStyle paints (backgroundColor alpha, backgroundImage, a border width, a text or an image), its worldBound */
function azPaints(cs){var a=function(c){var m=/rgba?\(([^)]+)\)/.exec(c);if(!m)return c!=="transparent";var p=m[1].split(",");return p.length<4||parseFloat(p[3])>0};
  return a(cs.backgroundColor)||cs.backgroundImage!=="none"||parseFloat(cs.borderTopWidth)>0&&cs.borderTopStyle!=="none"&&a(cs.borderTopColor)||cs.boxShadow!=="none"}
function azSurface(el){if(!el)return null;var e=gdPR(el),top=null,rg=document.createRange(),
    w=document.createTreeWalker(el,NodeFilter.SHOW_ELEMENT|NodeFilter.SHOW_TEXT,{acceptNode:function(n){if(n.nodeType===3)return NodeFilter.FILTER_ACCEPT;var cs=getComputedStyle(n);
      return cs.display==="none"||cs.visibility==="hidden"||cs.opacity==="0"?NodeFilter.FILTER_REJECT:NodeFilter.FILTER_ACCEPT}}),n,see=function(t){if(top==null||t<top)top=t};
  if(azPaints(getComputedStyle(el)))see(e.t);
  while((n=w.nextNode())){if(n.nodeType===3){if(!/\S/.test(n.nodeValue))continue;rg.selectNodeContents(n);[].forEach.call(rg.getClientRects(),function(r){if(r.width&&r.height)see(gdPR({getBoundingClientRect:function(){return r}}).t)});continue}
    if(azPaints(getComputedStyle(n))||/^(IMG|CANVAS|VIDEO|SVG)$/i.test(n.tagName)){var r=gdPR(n);if(r.r-r.l>0&&r.b-r.t>0)see(r.t)}}
  return top==null?null:{l:e.l,t:top,r:e.r,b:e.b}}
/* the room the sit keeps from a word or a picture (px): the figure never touches them */
var AZ_SIT_GAP=6;
/* an overlap under this many px counts as touching, not covering (P10.5, test8q): the arm's bottom and its gap can land a sub-pixel
   into a line's box after the layout's rounding; call 96 b holds, the figure never covers words by a whole pixel */
var AZ_SIT_TOUCH=1;
/* the sit spot on a block's top edge: the points from its right end (today's peek: right - 92) leftward, every 4 px, inside the block
   and the phone's gutters; the first whose parts (azSitParts) cover no text box (words: [{l,t,r,b}], each grown by AZ_SIT_GAP, an overlap under AZ_SIT_TOUCH only touching) and sit below
   the screen's top band (topMin). Returns {x, y} (the sit box's left and the edge) or null: then the figure goes elsewhere, never over
   the words */
function azSitSpot(edge,words,w,h,fig,arm,o){o=o||{};var gap=o.gap==null?AZ_SIT_GAP:o.gap,gut=o.gut==null?12:o.gut,W=o.W||390,x0=Math.min(edge.r-w-22,W-gut-w),x1=Math.max(edge.l+4,gut);
  if(edge.t-h+fig.t*h<(o.topMin||0))return null;
  for(var x=x0;x>=x1;x-=4){var parts=azSitParts(x,edge.t,w,h,fig,arm),hit=false;
    for(var i=0;i<parts.length&&!hit;i++)for(var j=0;j<words.length;j++){var a=parts[i],b=words[j];var ov=Math.min(Math.min(a.r,b.r+gap)-Math.max(a.l,b.l-gap),Math.min(a.b,b.b+gap)-Math.max(a.t,b.t-gap));if(ov>0&&ov>=AZ_SIT_TOUCH){hit=true;break}}
    if(!hit)return{x:Math.round(x),y:Math.round(edge.t)}}
  return null}

/* ----- the edge lean's tap target (call 102's round, the FULL tier's [44 px] / [inside]; calls 95-96) ----- */
/* the drawn figure stands partly past the phone's edge by design (call 96), but its tap target never does: in the edge lean the host
   carries a hit area (.az-hit, mascot/play.css) at least the touch target (--ts-touch-target) square, wholly inside the phone, its outer
   side on the phone's edge and grown inward from the figure's part in view, level with the figure's middle. Elsewhere the host's own
   box is its target. Unity: the figure's RawImage keeps its rect; a transparent Button child (raycast target) clamped inside the safe
   area. A tip's bubble opens beside the head, over the inward part of that square (the figure's part in view is narrower than the touch
   target): the square then steps below the bubble (above it when the phone has no room below), so the bubble never covers it and its
   tail stays on the head. Unity: the Button child's anchoredPosition from the bubble's rect */
function azHitPlace(h){if(!h||!h.isConnected)return;var x=h.querySelector(":scope > .az-hit"),pl=h.dataset.azPlace||"";
  if(!/^edge-/.test(pl)){if(x)x.remove();return}
  if(!x){x=document.createElement("i");x.className="az-hit";x.setAttribute("aria-hidden","true");h.appendChild(x)}
  var r=gdPR(h),W=ph.offsetWidth,T=parseFloat(themeVar("--ts-touch-target"))||48,l=Math.max(0,r.l),rt=Math.min(W,r.r),w=Math.max(T,rt-l),ht=Math.max(T,r.b-r.t),cy=(r.t+r.b)/2;
  if(pl==="edge-right")l=rt-w;else rt=l+w;
  var t=cy-ht/2,bub=ph.querySelector(".gdbub:not(.gd-out)");
  if(bub){var B=gdPR(bub),H=ph.offsetHeight;if(gdOver({l:l,t:t,r:l+w,b:t+ht},B)>0)t=B.b+2+ht<=H?B.b+2:B.t-2-ht>=0?B.t-2-ht:t}
  x.style.left=Math.round(l-r.l)+"px";x.style.width=Math.round(w)+"px";x.style.top=Math.round(t-r.t)+"px";x.style.height=Math.round(ht)+"px"}
setInterval(function(){ph.querySelectorAll(".mascot,.azfab").forEach(azHitPlace)},150);

/* ----- the hop over ----- */
/* the hop's phase at t (0..1 of its time): crouch (0..1: before the take-off and on the landing) and air (0..1, the middle). The arc's
   own share of the time is HOP_ARC (the crouch holds the start before it, the landing the end after it) */
var HOP_ARC=[0.18,0.82];
function hopPhase(t){t=Math.max(0,Math.min(1,t));var c=t<.12?t/.12:t<HOP_ARC[0]?(HOP_ARC[0]-t)/(HOP_ARC[0]-.12):t<HOP_ARC[1]?0:t<.9?(t-HOP_ARC[1])/(.9-HOP_ARC[1]):(1-t)/.1;
  var a=t>HOP_ARC[0]&&t<HOP_ARC[1]?Math.sin(Math.PI*(t-HOP_ARC[0])/(HOP_ARC[1]-HOP_ARC[0])):0;return{crouch:Math.max(0,Math.min(1,c)),air:a}}
/* the arc's point at u (0..1 of the arc): x held for its first and last fifth, eased in and out between (up, across, down: it rises
   in its own column before it crosses), y on its way up early or down late, a parabola of height hgt above that line: so it hops
   over, never through, what lies between */
function hopAt(x0,y0,x1,y1,hgt,u){var w=Math.max(0,Math.min(1,(u-.2)/.6)),e=w*w*(3-2*w),v=y1<y0?1-(1-u)*(1-u):u*u;return{x:x0+(x1-x0)*e,y:y0+(y1-y0)*v-hgt*4*u*(1-u)}}
function hopBase(y0,y1,u){return y0+(y1-y0)*(y1<y0?1-(1-u)*(1-u):u*u)}
/* the arc from the host's translate (x0, y0) to (x1, y1), its figure fig ({l, t, w, h} in the host's box at translate 0, its home box
   at `home`: {l, t}), over the boxes between (obs: [{l, t, r, b}]: a box the figure's start or end column already stands on is "between"
   only where the figure has left both columns). The least height whose figure's bottom stays at or above every box's top where the
   figure is over it, then the record's lift above it (lift_px; Calm's lower). Returns {h, need, low (the least clearance over what lies
   between, px; null: nothing between), frames (the WAAPI keyframes: translate, the crouch's hold before and the landing's after),
   path (the figure's bottom-centre at 24 points), over (the boxes it passed over)} or {fade: why} when no arc inside the phone clears
   them */
function hopArc(x0,y0,x1,y1,fig,home,obs,lift,H){var N=48,fl=home.l+fig.l,ft=home.t+fig.t,need=0,over=[],
    colA=[x0+fl,x0+fl+fig.w],colB=[x1+fl,x1+fl+fig.w],inCol=function(a,b){return a<b[1]&&a+fig.w>b[0]};
  /* the figure crosses a box where it overlaps it out of its two columns: raised until it passes over it (its bottom at the box's top),
     again until nothing is crossed (a higher arc can meet a box it passed under) */
  for(var it=0;it<8;it++){var more=false;
    for(var i=1;i<N;i++){var u=i/N,p=hopAt(x0,y0,x1,y1,need,u),fx=p.x+fl,top=p.y+ft,bot=top+fig.h;if(inCol(fx,colA)||inCol(fx,colB))continue;
      obs.forEach(function(o){if(fx<o.r&&fx+fig.w>o.l&&bot>o.t+.5&&top<o.b){var base=hopBase(y0,y1,u)+ft+fig.h;need=Math.max(need,(base-o.t)/(4*u*(1-u)));more=true;if(over.indexOf(o)<0)over.push(o)}})}
    if(!more)break}
  var hgt=Math.max(need>0?need:0,24)+(need>0?lift:0),top=Math.min(y0,y1)+ft-hgt;
  if(H!=null&&top<8)return{fade:"no arc inside the phone clears what lies between (it would need "+Math.round(hgt)+" px)",from:x0+"px "+y0+"px",to:x1+"px "+y1+"px",over:over};
  var low=null,path=[],frames=[{translate:x0+"px "+y0+"px",offset:0},{translate:x0+"px "+y0+"px",offset:HOP_ARC[0]}];
  for(var k=1;k<N;k++){var u2=k/N,q=hopAt(x0,y0,x1,y1,hgt,u2),fx2=q.x+fl,b2=q.y+ft+fig.h;
    if(!inCol(fx2,colA)&&!inCol(fx2,colB))over.forEach(function(o){if(fx2<o.r&&fx2+fig.w>o.l){var c=o.t-b2;low=low==null?c:Math.min(low,c)}});
    if(k%2===0)frames.push({translate:q.x.toFixed(1)+"px "+q.y.toFixed(1)+"px",offset:+(HOP_ARC[0]+(HOP_ARC[1]-HOP_ARC[0])*u2).toFixed(4)});
    path.push({x:+(fx2+fig.w/2).toFixed(1),y:+b2.toFixed(1)})}
  frames.push({translate:x1+"px "+y1+"px",offset:HOP_ARC[1]},{translate:x1+"px "+y1+"px",offset:1});
  return{h:hgt,need:need,low:low,frames:frames,path:path,over:over}}
/* play a hop on a host (the tour's figure or the ✦'s Azu): the arc's keyframes on its translate, the pose by its phase (G.azHop, read
   by mascot/azu3d.js's az3dStance); under Reduce Motion (the travel kind's reduced form) or with no arc that clears, a fade out and in at
   the new place. Returns {ms, arc} (ms 0: no animation) */
function hopPlay(host,arc,dir,why){var d=gestureMay("hop"),how=motionOf("travel");if(!host||!host.animate)return{ms:0,arc:arc};
  if(!d.ok){return{ms:0,arc:arc}}
  gesturePlay("hop",{why:why||""});
  if(how!=="play"||arc.fade){var f=motionMs("fade");if(how==="cut"||!f)return{ms:0,arc:arc};
    var A0=arc.from||arc.frames[0].translate,A1=arc.to||arc.frames[arc.frames.length-1].translate;
    var fa=host.animate([{opacity:1,translate:A0},{opacity:0,translate:A0,offset:.5},{opacity:0,translate:A1,offset:.5},{opacity:1,translate:A1}],{duration:f+f,easing:motionEase("linear")});G.azHop=null;return{ms:f+f,arc:arc,fade:true,anim:fa}}
  var ms=Math.round(d.o.dur_s*1000)||700;G.azHop={host:host,at:performance.now(),ms:ms,dir:dir,arc:arc};
  var an=host.animate(arc.frames,{duration:ms,easing:motionEase("linear")});return{ms:ms,arc:arc,anim:an}}

/* ----- Ask Azu's test console (P8.4; memory "tests run in the prototype, by hand"): each placement gesture in its real case, by Set up
   and Set up and ask (Run all scenes): the edge lean at the Ribeira Palace's own pan (Tap here., with its hop from the ✦ over the
   marker), the sit on the flip card's edge. Each puts back what it changed ----- */
/* the director's decisions on a gesture since t0 (mascot/director.js G.gs.log) */
function azScDecided(id,t0){return G.gs.log.filter(function(e){return e.id===id&&e.at>=t0})}
/* the live 3D mascot drawn (else its still, once it fails) and the tour's step landed with the mascot standing (guide/tour-scroll.js TS) */
function azScReady(tour){return(Azu3D.state().ready||!!Azu3D.state().failed)&&(!tour||G.on&&TS.landedAt>=(G.stepAt||0)&&!TS.tw&&performance.now()-TS.landedAt>900)}
AGSCENES.push({id:"az_edge",where:"wall",label:"Mascot · leans on the phone's edge: Tap here. at the Ribeira Palace's own pan",
  q:T("nothing: the Ribeira wall at the Ribeira Palace's own pan; Tap a marker shows now","nada: a parede da Ribeira na vista do Paço da Ribeira; Toque num marcador aparece já"),
  expect:T("The mascot hops from the ✦ to the right edge of the phone and leans on it, side on, its back to the edge; its bubble opens inward beside its head; nothing over the markers' names.","A mascote salta do ✦ para a margem direita do telemóvel e encosta-se, de lado, de costas para a margem; o balão abre para dentro, ao lado da cabeça; nada sobre os nomes dos marcadores."),
  /* a visit with no stopped tour to continue (its toast and its Continue offer gone), the live mascot drawn */
  setup:function(){G.resumeAt=null;hideStopUi();gdScSetup(1,true);sheetTo("closed");renderPhone(false)},
  act:function(){var t0=0;return gdScWait(function(){return azScReady(false)},10000).then(function(){t0=performance.now();gdStart(gdItemNow("tapmarker"),"a scene",{pull:true,ms:30000});
    return gdScWait(function(){var c=G.gd.cur,a=ph.querySelector(".azfab");return!!(c&&c.placedAt&&a&&!a.getAnimations().length&&performance.now()-c.placedAt>400)},6000).then(function(){
      var a=ph.querySelector(".azfab"),b=ph.querySelector(".gdbub:not(.gd-out)"),place=a&&a.dataset.azPlace||"",tail=b?b.dataset.tail:"",over=gdOverWords(),hop=azScDecided("hop",t0).filter(function(e){return e.act==="play"}).length;
      var ans="The mascot "+(place?"at "+place.replace(/^edge-/,"the ")+" edge":"beside the marker, not on an edge")+"; its bubble's tail "+(tail||"none")+"; "+over+" px² over words; the hop "+(hop?"played":"not played")+".";
      return gdScDone(/^edge-/.test(place)&&b&&over===0?[true,"the edge lean gives the bubble its inward side",ans]:[false,"the mascot did not lean on an edge, or covers words",ans])})})}});
AGSCENES.push({id:"az_sit",where:"card",label:"Mascot · sits on the told block's edge: the flip card, the tour paused",
  q:T("nothing: the tour at the flip card, paused; the mascot sits on the block's top edge, as the tour does when no place beside the words is free","nada: a visita no cartão, em pausa; a mascote senta-se na margem de cima do bloco, como a visita faz quando nenhum lugar ao lado das palavras está livre"),
  expect:T("The mascot behind the card, its head and shoulders over the card's visible edge, its hands resting in front of it; on no word and no picture.","A mascote atrás do cartão, a cabeça e os ombros por cima da margem visível, as mãos pousadas à frente; sobre nenhuma palavra e nenhuma imagem."),
  setup:function(){gsTour("g2","mini")},
  /* once the tour's scroll has landed and the mascot stands (guide/tour-scroll.js TS.landedAt), paused */
  act:function(){return gdScWait(function(){return azScReady(true)},10000).then(function(){
    /* V7g1: the block paints once its entrance has run (a block at opacity 0 has no surface: azSitOn answered "nothing paints" in one run in eight) */
    return gdScWait(function(){var e=stepEl(D.tour.guideSteps[G.i]);return!!(e&&azSurface(e))},3000)}).then(function(){pauseTour();var el=stepEl(D.tour.guideSteps[G.i]),sp=el?azPeek(el,{hold:true,forced:true,key:"step:"+G.i}):null;return gsWait(900).then(function(){
      var s=G.azSit,ans=sp?"The mascot sits on the card's top edge, "+Math.round(sp.x-gdPR(el).l)+" px from its left"+(s&&s.front?", its front arm drawn in front":"")+".":"No free point on the card's top edge ("+(G.azSitWhy||"no block")+").";
      var ok=!!(s&&s.hold&&ph.querySelector(".azsit"));azSitEnd(false);if(G.on)stopTour();return ok?[true,"the sit on the told block's visible edge",ans]:[false,"the mascot did not sit",ans]})})}});
