/* The tour on the wall tested in the prototype (round P9.0; Lab only): five scenes in Ask Azu's test console, each pressing the controls
   the developer presses (a tap on the place, On tap's Tour, the balloon's ⤢, the card's Back to the wall, the Mini's Rest, the preview
   bar's Lower the phone; the phone turned as Alt+drag turns it) and checking the phone: tw_start, tw_leash, tw_away, tw_lower, tw_card. */
var TWSC={keep:null};
/* a finger at a phone point (px): the touch's events on whatever is drawn there */
function twTouchAt(x,y){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,cx=r.left+x*q,cy=r.top+y*q,el=document.elementFromPoint(cx,cy)||ph,
  o={bubbles:true,cancelable:true,composed:true,pointerId:53,pointerType:"touch",isPrimary:true,clientX:cx,clientY:cy};
  el.dispatchEvent(new PointerEvent("pointerdown",o));el.dispatchEvent(new PointerEvent("pointerup",o));el.dispatchEvent(new MouseEvent("click",o));return el}
/* the phone moved as the Lab's drag of the wall stands in for it (world/wall.js: a drag of dx, dy px pans the camera's frame), in steps */
function twDrag(dx,dy,steps){var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,x=r.left+W2()*q,y=r.top+ph.offsetHeight*0.3*q,n=steps||8,el=document.getElementById("camera")||ph,
  o=function(xx,yy){return{bubbles:true,cancelable:true,composed:true,pointerId:54,pointerType:"touch",isPrimary:true,clientX:xx,clientY:yy}};
  el.dispatchEvent(new PointerEvent("pointerdown",o(x,y)));for(var i=1;i<=n;i++)el.dispatchEvent(new PointerEvent("pointermove",o(x+dx*q*i/n,y+(dy||0)*q*i/n)));el.dispatchEvent(new PointerEvent("pointerup",o(x+dx*q,y+(dy||0)*q)))}
function W2(){return ph.offsetWidth/2}
/* the Ribeira Palace on the panorama, frontal, in the middle of the phone, nothing playing */
function twSetup(){TWSC.keep={mute:P.guide.mute,lowered:LAB.lowered,where:D.guide.tourWhere,manual:G.gd&&G.gd.manual};if(G.gd)G.gd.manual=true;if(G.on)stopTour();wtEnd();tapClose();if(G.gd&&G.gd.cur)gdStop("a tour scene");LAB.lowered=false;P.guide.mute=true;P.introSeen=true;
  if(LAB.wall!=="lisbon")setWall("lisbon");goScreen("main",{stop:"closed"});renderPhone(false);var p=twPlace(),g=camGeom(),sx=g.dw-g.W,sy=g.dh-g.H;
  if(sx>0)ui.camX=Math.max(0,Math.min(1,(p.pos.x/D.wall.plane.w*g.dw-g.W/2)/sx));if(sy>0)ui.camY=Math.max(0,Math.min(1,(p.pos.y/D.wall.plane.h*g.dh-g.H*0.45)/sy));camTurn(0,0,0)}
function twPut(r){var k=TWSC.keep||{};if(G.gd&&k.manual!=null)G.gd.manual=k.manual;if(G.on)stopTour();wtEnd();tapClose();LAB.lowered=!!k.lowered;if(k.mute!=null)P.guide.mute=k.mute;if(k.where)D.guide.tourWhere=k.where;camTurn(0,0,0);goScreen("main",{stop:"closed"});renderPhone(false);return r}
function twPlace(){return D.wall.pois.filter(function(p){return p.id==="ribeira_palace"})[0]}
function twBox(sel){var e=ph.querySelector(sel);if(!e||!e.getClientRects().length)return null;var r=phRect(e);return{l:r.l,t:r.t,r:r.l+r.w,b:r.t+r.h}}
function twHit(a,b){return!!a&&!!b&&a.l<b.r&&b.l<a.r&&a.t<b.b&&b.t<a.b}
/* the tour started the way a visitor starts it: a tap on the place, then On tap's Tour */
function twStart(){var p=twPlace(),t0=performance.now()+800;
  // the wall shown again reveals its places first (world/world.js placeStart): the finger waits until the palace takes a tap
  return new Promise(function(res){(function w(){var P=worldToScreen(p.pos.x,p.pos.y),h=worldHit(P.x,P.y),n=performance.now();if(n>t0&&(h&&h.id===p.id||n-t0>4000))res(P);else setTimeout(w,100)})()}).then(function(P){
    if(G.gd&&G.gd.cur)gdStop("a tour scene");twTouchAt(P.x,P.y);return gsWait(700)}).then(function(){var t=ph.querySelector('.tapc [data-tapact="tour"]');if(!t)return false;gsTouch(t);return gsWait(2600).then(function(){return true})})}
/* the place's marker box (its touch target) on the phone */
function twMark(){var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2;return{l:P.x-r,t:P.y-r,r:P.x+r,b:P.y+r}}
AGSCENES.push({id:"tw_start",where:"wall",label:"Tour on the wall · On tap's Tour starts it: the balloon by the place, its string, Azu on the ledge, the Mini",
  q:T("nothing: taps the Ribeira Palace on the wall, then On tap's Tour","nada: toca no Paço da Ribeira na parede, depois na Visita do toque"),
  expect:T("The card stays closed; the balloon stands beside the palace (never over it) tied by its string; Azu hops onto a ledge by it, at least 64 pt and outside its box; the Mini at the foot with Rest.","O cartão fica fechado; o balão fica ao lado do paço (nunca por cima) preso pelo fio; o Azu salta para um parapeito junto dele, com pelo menos 64 pt e fora da sua caixa; o Mini em baixo com Descansar."),
  setup:twSetup,act:function(){return twStart().then(function(ok){if(!ok)return twPut([false,"On tap's Tour was not there to press"]);
    var b=twBox(".wt-ball"),m=twMark(),az=ui.wt&&ui.wt.azu,azb=az?{l:az.x-az.size/2,t:az.y-az.size,r:az.x+az.size/2,b:az.y}:null,str=ph.querySelector(".wt-string path"),rest=ph.querySelector('.gdock [data-wt="rest"]');
    var d={stop:ui.stop,on:G.on,ball:b,mark:m,azu:az,string:!!str&&str.style.display!=="none"&&!!str.getAttribute("d"),rest:!!rest,state:ui.wt&&ui.wt.look.state};
    var good=G.on&&ui.stop==="closed"&&!!b&&!twHit(b,m)&&d.string&&!!az&&az.size>=64&&!twHit(azb,m)&&d.rest;
    return twPut(good?[true,"the tour plays on the wall: the balloon beside the palace, its string, Azu on the ledge ("+Math.round(az.size)+" px), the Mini with Rest",d]:[false,"the tour on the wall is not all there",d])})}});
AGSCENES.push({id:"tw_leash",where:"wall",label:"Tour on the wall · the phone turns: the balloon follows on its spring up to the leash, the string stretching",
  q:T("nothing: starts the tour on the wall, then moves the phone (a drag of the wall) a little, then more","nada: começa a visita na parede e move o telemóvel (arrastar a parede) um pouco, depois mais"),
  expect:T("While the palace stays in the middle the balloon stays put on the wall (it moves with the wall, by the palace); once the palace leaves the dead zone the balloon slides after the phone without wobbling, the string stretched and thinner.","Enquanto o paço fica no meio o balão não se mexe; quando sai da zona morta o balão desliza atrás do telemóvel sem oscilar, o fio esticado e mais fino."),
  setup:twSetup,act:function(){return twStart().then(function(ok){if(!ok)return twPut([false,"On tap's Tour was not there to press"]);
    var b0=twBox(".wt-ball"),w0=parseFloat(ph.querySelector(".wt-string path").style.strokeWidth)||0;twDrag(-50,0);
    return gsWait(500).then(function(){var b1=twBox(".wt-ball"),st1=ui.wt.look.state;twDrag(-110,0,4);var xs=[],t0=performance.now();
      // the anchor's distance to its target on the wall, frame by frame: it only shrinks and never changes side (critically damped, no wobble)
      return new Promise(function(res){(function f(){var w=ui.wt;if(w&&w.to&&w.s)xs.push(w.s.x-w.to.x);if(performance.now()-t0<900)requestAnimationFrame(f);else res()})()}).then(function(){
        var b2=twBox(".wt-ball"),w2=parseFloat(ph.querySelector(".wt-string path").style.strokeWidth)||0,st2=ui.wt.look.state,back=0;
        for(var i=2;i<xs.length;i++)if(Math.abs(xs[i])>Math.abs(xs[i-1])+0.5||xs[i]*xs[1]<0&&Math.abs(xs[i])>0.5)back++;
        var d={still:b0&&b1?Math.round(b1.l-b0.l):null,st1:st1,st2:st2,moved:b0&&b2?Math.round(b2.l-b0.l):null,back:back,width:[w0,w2],stretch:ph.querySelector(".wtour").dataset.stretch};
        var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y);d.place=Math.round(P.x);d.still=b0&&b1?Math.round(b1.l-b0.l-(-50)):null;
        var good=st1==="in_view"&&st2==="edging"&&Math.abs(d.still)<=2&&back===0&&w2<w0&&+d.stretch>0.05;
        return twPut(good?[true,"in the dead zone it stays; out of it the balloon follows on its spring (no swing back), the string thinner ("+w0+" -> "+w2.toFixed(2)+" px)",d]:[false,"the balloon did not follow on its spring as it should",d])})})})}});
AGSCENES.push({id:"tw_away",where:"wall",label:"Tour on the wall · the place goes out of view: the string lets go, the Bead docks at the edge with its arrow, Azu leans there",
  q:T("nothing: starts the tour on the wall, moves the phone well away (a drag of the wall), then back","nada: começa a visita na parede, move o telemóvel para longe (arrastar a parede), depois de volta"),
  expect:T("After the grace (1 s) the balloon becomes a Bead at the screen's edge on the palace's side with an arrow to it, Azu at that edge; turned back, the string ties again.","Depois da tolerância (1 s) o balão passa a uma conta na borda do ecrã do lado do paço com uma seta para ele, o Azu nessa borda; de volta, o fio prende-se outra vez."),
  setup:twSetup,act:function(){return twStart().then(function(ok){if(!ok)return twPut([false,"On tap's Tour was not there to press"]);twDrag(260,0);
    return gsWait(600).then(function(){var early=ui.wt.look.state;return gsWait(900).then(function(){var dk=twBox(".wt-dock"),arrow=!!ph.querySelector(".wt-dock .wt-arrow"),W=ph.offsetWidth,az=ui.wt.azu,st=ui.wt.look.state,side=wtDockSide();
      twDrag(-260,0);return gsWait(700).then(function(){var back=ui.wt.look.state,ball=!!ph.querySelector(".wt-ball");
        var d={early:early,state:st,dock:dk,side:side,azu:az,back:back,ball:ball};
        var edge=dk&&(side==="left"?dk.l<W*0.25:dk.r>W*0.75),azEdge=az&&(side==="left"?az.x<W*0.3:az.x>W*0.7);
        var good=early!=="away"&&st==="away"&&!!edge&&arrow&&!!azEdge&&back==="in_view"&&ball;
        return twPut(good?[true,"away after the grace: the Bead docked on the "+side+" with its arrow, Azu at that edge; back in view the string tied again",d]:[false,"the look-away did not play as it should",d])})})})})}});
AGSCENES.push({id:"tw_lower",where:"wall",label:"Tour on the wall · lowering the phone: the rest view (the wall's picture at the place's pose), and the Mini's Rest",
  q:T("nothing: starts the tour on the wall, presses Lower the phone, raises it, then the Mini's Rest and Live","nada: começa a visita na parede, baixa o telemóvel, levanta-o, depois Descansar e Ao vivo no Mini"),
  expect:T("Lowered for 1.5 s: the rest view, the palace in the middle, the balloon and Azu still there, the tour going on; raised: the live wall as it was. Rest does the same at once; Live goes back.","Em baixo 1,5 s: a vista de descanso, o paço no meio, o balão e o Azu ainda lá, a visita a continuar; levantado: a parede ao vivo como estava. Descansar faz o mesmo de imediato; Ao vivo volta."),
  setup:twSetup,act:function(){return twStart().then(function(ok){if(!ok)return twPut([false,"On tap's Tour was not there to press"]);camTurn(10,0,0);var lw=document.querySelector('[data-pt="lower"]');
    return gsWait(300).then(function(){if(!lw)return twPut([false,"no Lower the phone on the preview bar"]);gsTouch(lw);return gsWait(1900)}).then(function(r){if(Array.isArray(r))return r;
      var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y),d={state:ui.wt.look.state,resting:ph.classList.contains("wt-resting"),yaw:ui.camYaw,place:[Math.round(P.x),Math.round(P.y)],ball:!!ph.querySelector(".wt-ball"),on:G.on};
      gsTouch(document.querySelector('[data-pt="lower"]'));return gsWait(700).then(function(){d.raised=[ui.wt.look.state,ph.classList.contains("wt-resting"),Math.round(ui.camYaw)];var rb=ph.querySelector('.gdock [data-wt="rest"]');if(rb)gsTouch(rb);
        return gsWait(400).then(function(){d.rest=[ui.wt.look.state,ph.classList.contains("wt-resting")];var lb=ph.querySelector('.gdock [data-wt="live"]');if(lb)gsTouch(lb);return gsWait(400).then(function(){d.live=[ui.wt.look.state,ph.classList.contains("wt-resting")];
          var W=ph.offsetWidth,good=d.state==="lowered"&&d.resting&&Math.abs(d.yaw)<0.01&&Math.abs(P.x-W/2)<W*0.1&&d.ball&&d.on&&d.raised[1]===false&&d.raised[2]===10&&d.rest[1]===true&&d.live[1]===false;
          return twPut(good?[true,"lowered: the rest view at the palace's pose, the balloon still there, the tour on; raised: live as before; Rest and Live the same by the Mini",d]:[false,"the rest view did not come and go as it should",d])})})})})})}});
AGSCENES.push({id:"tw_card",where:"wall",label:"Tour on the wall · ⤢ opens the card at Half at the same step, Back to the wall brings the balloon back",
  q:T("nothing: starts the tour on the wall, presses the balloon's ⤢, then the card's Back to the wall","nada: começa a visita na parede, carrega no ⤢ do balão, depois em Voltar à parede no cartão"),
  expect:T("The card opens at Half, the tour going on there at the same step; Back to the wall closes it and the balloon comes back at that step.","O cartão abre a meio, a visita continua lá no mesmo passo; Voltar à parede fecha-o e o balão volta nesse passo."),
  setup:twSetup,act:function(){return twStart().then(function(ok){if(!ok)return twPut([false,"On tap's Tour was not there to press"]);var i0=G.i,cb=ph.querySelector('.wt-ball [data-wt="card"]');if(!cb){ui.wt.size="caption";ui.wt.key="";}
    return gsWait(200).then(function(){cb=ph.querySelector('.wt-ball [data-wt="card"]');if(!cb)return twPut([false,"no ⤢ on the balloon",{size:ui.wt&&ui.wt.size}]);gsTouch(cb);return gsWait(900).then(function(){
      var d={stop:ui.stop,on:G.on,i:[i0,G.i],back:!!ph.querySelector(".wt-back [data-wt=\"back\"]")},bb=ph.querySelector('.wt-back [data-wt="back"]');if(bb)gsTouch(bb);
      return gsWait(900).then(function(){d.after=[ui.stop,G.on,G.i,!!ph.querySelector(".wt-ball")];var good=d.stop==="half"&&d.on&&d.i[1]===i0&&d.back&&d.after[0]==="closed"&&d.after[1]&&d.after[2]===i0&&d.after[3];
        return twPut(good?[true,"⤢: the card at Half at the same step; Back to the wall: the balloon again at that step",d]:[false,"the card and back did not keep the step",d])})})})})}});
