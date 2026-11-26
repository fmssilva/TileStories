/* The walk to the wall: in Ask about the view, Azu leaves the panel, travels over the camera view to the first point the answer lights and
   stands there, smaller (farther away). The 3D model's live canvas goes into the walker (mascot/azu3d.js's az3dHost: .azwalker, its walk
   clip while it travels), else the walker shows the model's still. Unity: its screen box handed to a world-space mascot on the wall's
   plane, the size matched by depth. */
D.guide.azuWalk=true;
function azWalk(id,done){var poi=D.wall.wallPois.filter(function(p){return p.id===id})[0];if(!poi){done&&done();return}if(ui.stop!=="closed"){sheetTo("closed");renderPhone(false)}
  var o=ph.querySelector(".azwalker");if(o)o.remove();var w=document.createElement("div");w.className="azwalker";w.setAttribute("aria-hidden","true");w.innerHTML=mascotStill();ph.appendChild(w);az3dPlace();
  var from={x:ph.offsetWidth-44,y:ph.offsetHeight-120},to=poiScreen(poi),t0=performance.now(),dur=motionOf("travel")!=="play"?1:1600;G.azWalk=true;
  var step=function(now){var k=Math.min(1,(now-t0)/dur),e=k<.5?2*k*k:1-Math.pow(-2*k+2,2)/2,x=from.x+(to.x-from.x)*e,y=from.y+(to.y-from.y)*e-Math.sin(e*Math.PI)*70,s=1-.42*e;
    w.style.transform="translate("+(x-32).toFixed(1)+"px,"+(y-70).toFixed(1)+"px) scale("+s.toFixed(3)+")";if(k<1){requestAnimationFrame(step);return}
    G.azWalk=false;w.classList.add("arrived");done&&done()};if(motionOf("travel")!=="play")step(t0+dur);else requestAnimationFrame(step)}
/* the tour on the wall (round P9.0, call 106; world/world-tour.js): the walker is Azu's wall host, marked az-wall. azWallStand puts
   his feet at a phone point (px) at a size (px, never under the 64 pt floor the caller keeps); hop: an arc there from where he was
   (from the guide's button the first time), Reduce Motion or Calm's travel a cut (he appears). Unity: the world-space mascot under the
   wall's root at the ledge, the hop a short spline.
   walk (round P10.0, a route's link, study T4): he walks there along the ledge at a walking pace (azWallPace: the long duration's 240 px a
   step's time), his feet bobbing (Fun skips: a higher bob), each frame from where he is, so a phone that moves meanwhile only changes
   where he walks to; Reduce Motion or Calm's travel: he appears there. w._walking says he is on his way. Unity: the mascot's walk clip
   along the ledge spline (Unity Splines) at its walk speed */
function azWallPace(){return 240/((themeMs("--ts-duration-long")||1100)/1000)}
function azWallStand(to,size,hop,done,walk){var w=ph.querySelector(".azwalker.az-wall"),fresh=!w;
  if(!w){w=document.createElement("div");w.className="azwalker az-wall";w.setAttribute("aria-hidden","true");w.innerHTML=mascotStill();ph.appendChild(w);az3dPlace()}
  var k=size/64,put=function(x,y,lift){w.style.transform="translate("+(x-32).toFixed(1)+"px,"+(y-70-(lift||0)).toFixed(1)+"px) scale("+k.toFixed(3)+")"};
  if(hop&&motionOf("travel")==="play"){var from=w._at||(fresh?{x:ph.offsetWidth-44,y:ph.offsetHeight-120}:to),t0=performance.now(),dur=themeMs("--ts-duration-long")||1100;w._hop=true;
    var step=function(now){var t=Math.min(1,(now-t0)/dur),e=t<.5?2*t*t:1-Math.pow(-2*t+2,2)/2;put(from.x+(to.x-from.x)*e,from.y+(to.y-from.y)*e,Math.sin(e*Math.PI)*60);
      if(t<1){requestAnimationFrame(step);return}w._hop=false;w._at=to;done&&done()};requestAnimationFrame(step)}
  else if(walk&&!w._hop&&w._at&&motionOf("travel")==="play"){var now=performance.now(),dt=w._wt?Math.min(0.1,(now-w._wt)/1000):0,a=w._at,dx=to.x-a.x,dy=to.y-a.y,d=Math.hypot(dx,dy),st=Math.min(d,azWallPace()*dt);w._wt=now;
    if(d<=1){w._walking=false;put(to.x,to.y);w._at=to;done&&done()}
    else{var n={x:a.x+dx/d*st,y:a.y+dy/d*st},ph2=(w._ph||0)+st/(size*0.35),bob=Math.abs(Math.sin(ph2*Math.PI))*size*(audienceNow()==="fun"?0.12:0.05);w._ph=ph2;w._walking=true;put(n.x,n.y,bob);w._at=n}}
  else if(!w._hop){w._walking=false;w._wt=0;put(to.x,to.y);w._at=to;done&&done()}
  return w}
/* the tour on the wall is over: Azu goes home (the dock's figure takes the live canvas again) */
function azWallOff(){var w=ph.querySelector(".azwalker.az-wall");if(w)w.remove()}
/* in Ask about the view, Azu walks to the first point the answer lights */
on("camLight.after",function(ids){if(D.guide.azuWalk&&ids&&ids.length&&overlayOn("ask")){var w=ph.querySelector(".azwalker");if(!w||w.dataset.at!==ids[0])azWalk(ids[0],function(){var x=ph.querySelector(".azwalker");if(x)x.dataset.at=ids[0]})}});
on("camLayer.after",function(){if(!overlayOn("ask")){var w=ph.querySelector(".azwalker:not(.az-wall)");if(w)w.remove()}});

/* Editor: Guide tab > Mascot gets Walks to the wall, and a Try for the peek (mascot/peek.js), the walk and think */
on("edCard.html",function(h){var d=document.createElement("div");d.innerHTML=h;
  addRows(d,"s7mascot",row("Walks to the wall",pseg("D.guide.azuWalk",["true","false"],["On","Off"]),"In Ask about the view, the mascot leaves the panel, walks to the first point the answer lights and stands there, smaller (farther away). Unity: its screen box is handed to a world-space mascot on the wall’s plane, the size matched by depth.")+
    row("Try",'<div class="btnrow"><button class="del" type="button" data-azqtry="peek">Peek from behind a block</button><button class="del" type="button" data-azqtry="walk">Walk to the Torreão</button><button class="del" type="button" data-azqtry="think">Think</button></div>',"Peek: the mascot rises from behind the block’s top edge (a box that clips it). Walk: to the Torreão, on the Ribeira wall. Think: its think clip for three seconds.",true));
  return d.innerHTML});
ed.addEventListener("click",function(e){var t=e.target.closest("[data-azqtry]");if(!t)return;e.stopPropagation();var k=t.dataset.azqtry;
  if(k==="peek"){if(!G.on){goScreen("main");if(ui.stop==="closed"||ui.stop==="peek")sheetTo("half");renderPhone(false)}azPeek()}
  else if(k==="walk"){if(G.on)stopTour();if(!D.wall.wallPois.some(function(p){return p.id==="torreao"}))setWall("ribeira");goScreen("main");setOverlay("ask",true);sheetTo("closed");renderPhone(false);azWalk("torreao")}
  else{if(!G.on)startTour();G.azThinkTill=performance.now()+3200}},true);
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("D\\.guide\\.(","D\\.guide\\.(azuWalk|"));
/* the row's demo: a question on the wall, Azu walking to the point it lights */
rowDemos({"D.guide.azuWalk":{wall:"open",act:function(){camAsk("","what")},ring:".azwalker|.camask"}});
