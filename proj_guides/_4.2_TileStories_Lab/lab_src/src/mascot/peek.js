/* The peek: Azu rises from behind the block being told (a box that clips it at the block's top edge), then sinks back. The 3D model's live
   canvas goes into the box (mascot/azu3d.js's az3dHost: .azpeek-in), else the box shows the model's still. Unity: an element with overflow
   hidden over the card, the mascot's RenderTexture inside it. */
function azPeek(el){var o=ph.querySelector(".azpeek");if(o)o.remove();el=el||stepEl(D.tour.guideSteps[G.i])||scr.querySelector('[data-ref^="b:"]');if(!el)return;
  var box=document.createElement("div");box.className="azpeek";box.setAttribute("aria-hidden","true");var inner=document.createElement("div");inner.className="azpeek-in";
  inner.innerHTML=mascotStill();box.appendChild(inner);
  /* over the card, just above the block's top edge, following the block on the screen each frame (a sheet that moves, a scroll,
     a sticky section): the box clips Azu at the block's edge, so Azu rises from behind it */
  var mm=ph.querySelector(".mascot");if(mm)mm.style.visibility="hidden";
  ph.appendChild(box);az3dPlace();var follow=function(){if(!box.isConnected)return;var r=el.getBoundingClientRect(),pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight;
    box.style.top=((r.top-pr.top)/q-52)+"px";box.style.left=((r.right-pr.left)/q-92)+"px";requestAnimationFrame(follow)};follow();requestAnimationFrame(function(){box.classList.add("up")});
  setTimeout(function(){box.classList.remove("up");setTimeout(function(){box.remove();var m=ph.querySelector(".mascot");if(m)m.style.visibility="";az3dPlace()},700)},2600)}
