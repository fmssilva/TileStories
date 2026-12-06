/* The peek and the sit (P8.1: the gesture sit, _3.7 §4): Azu on the top edge of the block being told, its body behind the block (a box
   that clips it at the block's top edge), its head and shoulders over the edge. One place for both: mascot/placement.js's azSitSpot, a
   point on the edge where the figure's part that shows, measured by its opaque pixels, covers no words; none free: no peek, no sit (the
   figure goes elsewhere, never over the words). The peek rises, then sinks back; the sit (the tour's told block, guide/dock.js) holds until
   its step or its place changes. The 3D model's live canvas goes into the box (mascot/azu3d.js's az3dHost: .azpeek-in), else the box shows
   the model's still. Unity: an element with overflow hidden over the card, its bottom on the block's top edge, the mascot's
   RenderTexture inside it (the MascotBack camera's). */
/* the box: 70 x 44, the 64 px figure 4 px from its top, so the edge crosses the figure at about 62 % of its height (its chest): the arms, drawn in front, rest over the edge (call 96 b) */
var AZ_SIT={w:70,h:44,inX:3,inY:4,fig:64};
/* the figure's opaque part as a share of the sit box (the canvas, else the still, else the whole box) */
function azSitFig(){var c=Azu3D.canvas(),i=!c&&ph.querySelector(".mascot .azstill,.azfab .azstill"),f=null,Z=AZ_SIT;
  try{f=c?gdFigPx(c,c.width,c.height):i&&i.naturalWidth?gdFigPx(i,i.naturalWidth,i.naturalHeight):null}catch(e){f=null}if(!f)f={l:0,t:0,r:1,b:1};
  return{l:(Z.inX+Z.fig*f.l)/Z.w,t:(Z.inY+Z.fig*f.t)/Z.h,r:(Z.inX+Z.fig*f.r)/Z.w,b:(Z.inY+Z.fig*f.b)/Z.h}}
/* the sit spot on a block now ({x, y} in the phone's px, the box's left and the edge), or null: the edge is the block's visible surface
   (mascot/placement.js's azSurface: its card's background or the first box that paints, call 96 b); the parts are the figure above the
   edge and the front arm below it (azSitArm: drawn in front of the block, so it too keeps off the words); the obstacles the words of the
   card that show and its pictures (a picture's subject is never covered: the picture's whole box, as Unity's Image / background has no
   subject box) */
function azSitOn(el){G.azSitWhy="";if(!el||!el.getClientRects().length)return null;var e=azSurface(el),sb=gdPR(scr),top=sb.t,pr=ph.getBoundingClientRect(),lo=(freeHeight().bottom-pr.top)/(pr.height/ph.offsetHeight);
  /* the edge in the card's free height (below its top bar's band, above the dock and the foot) */
  if(!e||e.t<top+AZ_SIT.h-6||e.t>Math.min(sb.b,lo)){G.azSitWhy=!e?"nothing in this block paints":"this block's top edge is outside the card's free height ("+Math.round(e.t)+" px, free "+Math.round(top+AZ_SIT.h-6)+" to "+Math.round(Math.min(sb.b,lo))+")";return null}
  return azSitSpot(e,wordBoxes(el).concat(azPictures()),AZ_SIT.w,AZ_SIT.h,azSitFig(),azSitArm(),{W:ph.offsetWidth,topMin:top})}
/* the front arm's opaque part as a share of the sit box (the model's front-arm mesh drawn alone, mascot/azu3d.js), or null where the 3D
   does not draw or the model has no front arm */
function azSitArm(){var f=Azu3D.frontFig(),Z=AZ_SIT;if(!f)return null;return{l:(Z.inX+Z.fig*f.l)/Z.w,t:(Z.inY+Z.fig*f.t)/Z.h,r:(Z.inX+Z.fig*f.r)/Z.w,b:(Z.inY+Z.fig*f.b)/Z.h}}
/* the card's pictures that show (an image, a canvas, a video at least 16 px), in the phone's px */
function azPictures(){var sb=gdPR(scr),out=[];scr.querySelectorAll("img,canvas,video").forEach(function(x){if(!gdSeen(x))return;var r=gdPR(x);if(r.r-r.l<16||r.b-r.t<16||r.b<sb.t||r.t>sb.b)return;out.push(r)});return out}
/* Azu on a block's edge: the peek (rises, sinks back), or o.hold the sit (stays until azSitEnd). The spot is kept relative to the block, which
   it follows each frame (a sheet that moves, a scroll, a sticky section). The sit draws its front arm in front of the block (call 96 b):
   a second box, .azsit-front, over the card at the figure's own place, unclipped, that mascot/azu3d.js fills with the front-arm mesh
   alone (a second pass of the same canvas); so the figure reads as sitting on the edge, not peeking over it. Unity: the MascotFront
   camera's RenderTexture in a RawImage after the card, at the MascotBack one's place. o.forced (a scene's sit, mascot/placement.js az_sit): the placer never takes it down (it ends only by azSitEnd). Returns the spot, or null when the edge has no
   free point */
function azPeek(el,o){o=o||{};azSitEnd();el=el||stepEl(D.tour.guideSteps[G.i])||scr.querySelector('[data-ref^="b:"]');if(!el)return null;
  var sp=azSitOn(el);if(!sp){G.azSitWhy=G.azSitWhy||"this block's edge has words";return null}
  var box=document.createElement("div");box.className="azpeek"+(o.hold?" azsit":"");box.setAttribute("aria-hidden","true");var inner=document.createElement("div");inner.className="azpeek-in";
  inner.innerHTML=mascotStill();box.appendChild(inner);var e0=gdPR(el),dx=sp.x-e0.l,dy=sp.y-e0.t,front=null;
  if(o.hold){front=document.createElement("div");front.className="azsit-front";front.setAttribute("aria-hidden","true")}
  var mm=ph.querySelector(".mascot");if(mm)mm.style.visibility="hidden";gesturePlay("sit",{why:o.hold?"the tour: the told block's edge":"the peek"});
  ph.appendChild(box);if(front)ph.appendChild(front);az3dPlace();var follow=function(){if(!box.isConnected)return;var r=gdPR(el);
    box.style.top=(r.t+dy-AZ_SIT.h)+"px";box.style.left=(r.l+dx)+"px";
    if(front){var c=gdPR(inner);front.style.top=c.t+"px";front.style.left=c.l+"px"}requestAnimationFrame(follow)};follow();
  G.azSit={el:el,box:box,front:front,spot:sp,hold:!!o.hold,key:o.key||"",forced:!!o.forced};
  if(motionOf("mascot")==="play")requestAnimationFrame(function(){box.classList.add("up")});else box.classList.add("up");
  if(!o.hold)setTimeout(function(){if(G.azSit&&G.azSit.box===box)azSitEnd(true)},2600);return sp}
/* the peek or the sit ends: it sinks back (sink) or goes at once; the tour's figure shows again */
function azSitEnd(sink){var s=G.azSit;G.azSit=null;if(!s)return;var b=s.box;if(s.front)s.front.remove();var done=function(){b.remove();var m=ph.querySelector(".mascot");if(m)m.style.visibility="";az3dPlace()};
  if(sink&&motionOf("mascot")==="play"){b.classList.remove("up");setTimeout(done,700)}else done()}
