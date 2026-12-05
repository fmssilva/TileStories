/* The tour on the wall tested in the prototype (round P9.0; Lab only): five scenes in Ask Azu's test console, each pressing the controls
   the developer presses (a tap on the place, On tap's Tour, the balloon's ⤢, the card's Back to the wall, the Mini's Rest, the preview
   bar's Lower the phone; the phone turned as Alt+drag turns it) and checking the phone: tw_start, tw_leash, tw_away, tw_lower, tw_card.
   Round P9.1 (calls 110-111): tw_spot (the spotlight and the balloon's fixes), tw_onwall (a world use at a word), tw_quake (the earthquake
   offered, Show me, its parts, the quiet, the rebuilding), tw_quake_calm (Calm's four stills, one an act: round P10.9), tw_flip (the flip card's tile).
   Round P9.2 (call 113): tw_quake and tw_quake_calm play the earthquake v1 (the fall, the river, the fire, the five sounds at their
   parts: tw_quake with the tour's sound on, so the developer hears them; tw_quake_calm muted, so they are silent and say why); tw_word
   (a word per version of the line, tapped in the Editor's On the wall row in two versions). */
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
    if(G.gd&&G.gd.cur)gdStop("a tour scene");twTouchAt(P.x,P.y);return gsWait(700)}).then(function(){var t=ph.querySelector('.tapc [data-tapact="guide"]');if(!t)return false;gsTouch(t);return gsWait(2600).then(function(){return true})})}
/* the place's marker box (its touch target) on the phone */
function twMark(){var p=twPlace(),P=worldToScreen(p.pos.x,p.pos.y),r=(parseFloat(themeVar("--ts-touch-target"))||48)/2;return{l:P.x-r,t:P.y-r,r:P.x+r,b:P.y+r}}
AGSCENES.push({id:"tw_start",where:"wall",label:"Tour on the wall · On tap's Tour starts it: the balloon by the place, its string, the mascot on the ledge, the Mini",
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
AGSCENES.push({id:"tw_away",where:"wall",label:"Tour on the wall · the place goes out of view: the string lets go, the Bead docks at the edge with its arrow, the mascot leans there",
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
      var d={stop:ui.stop,on:G.on,i:[i0,G.i],back:!!ph.querySelector(".scr .ts-topbar [data-cw=\"wall\"]")},bb=ph.querySelector('.scr .ts-topbar [data-cw="wall"]');if(bb)gsTouch(bb);
      return gsWait(900).then(function(){d.after=[ui.stop,G.on,G.i,!!ph.querySelector(".wt-ball")];var good=d.stop==="half"&&d.on&&d.i[1]===i0&&d.back&&d.after[0]==="closed"&&d.after[1]&&d.after[2]===i0&&d.after[3];
        return twPut(good?[true,"⤢: the card at Half at the same step; Back to the wall: the balloon again at that step",d]:[false,"the card and back did not keep the step",d])})})})})}});

/* ----- round P9.1: the wall acts (calls 110-111): five scenes more, each pressing what the developer presses ----- */
/* a step of the tour on the wall reached as the tour's own Next would reach it (the console's jump: the step run where it is) */
function twStep(id){var j=D.tour.guideSteps.findIndex(function(s){return s.id===id});if(j<0)return false;stopSpeech();G.paused=false;G.i=j;runStep();return true}
/* wait until cond() holds (polled every 100 ms), at most ms: resolves with whether it held */
function twUntil(cond,ms){var t0=performance.now();return new Promise(function(res){(function w(){var v=false;try{v=!!cond()}catch(e){}if(v)return res(true);if(performance.now()-t0>ms)return res(false);setTimeout(w,100)})()})}
/* the world canvas's alpha at a phone point (0..255) */
/* how much the world layer darkens the wall at a phone point (0-255: its alpha when it paints black, 0 where it paints the wall's own
   picture, as the flow looks do since round P9.3): the composite's brightness against the bare wall's under it */
function twAlpha(x,y){var c=document.getElementById("world");if(!c)return-1;var q=c.width/ph.offsetWidth,d=c.getContext("2d").getImageData(Math.round(x*q),Math.round(y*q),1,1).data,a=d[3]/255;if(a<=0)return 0;
  var im=LIFE.img;if(!im||!im.complete||!im.naturalWidth)return d[3];if(!TWSC.photo){TWSC.photo=document.createElement("canvas");TWSC.photo.width=im.naturalWidth;TWSC.photo.height=im.naturalHeight;TWSC.photo.getContext("2d").drawImage(im,0,0)}
  var w=worldFromScreen(x,y),pl=D.wall.plane,px=Math.max(0,Math.min(im.naturalWidth-1,Math.round(w.x/pl.w*im.naturalWidth))),py=Math.max(0,Math.min(im.naturalHeight-1,Math.round(w.y/pl.h*im.naturalHeight))),b=TWSC.photo.getContext("2d").getImageData(px,py,1,1).data,
    lum=function(v){return v[0]*0.299+v[1]*0.587+v[2]*0.114},L0=Math.max(1,lum(b)),L1=a*lum(d)+(1-a)*L0;return Math.round(Math.max(0,Math.min(1,1-L1/L0))*255)}
/* the motion for a scene: "calm" (the motion level Calm), "reduced" (the visitor's Reduce Motion) or "" (as the phone) */
function twMotion(m){D.app.theme.motion=scopeFull("D.app.theme.motion",m==="calm"?"calm":"follow");P.profile.motion=m==="reduced"?"reduced":"phone";LAB.phone.reduce=m==="reduced";applyTokens();emit("profileChanged","motion")}
function twPutAll(r){var k=TWSC.k91||{};twMotion("");if(k.pol)D.app.effectPolicy.tour=k.pol;if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}if(k.up!=null)D.app.comfort.phoneUp=k.up;if(k.pts!=null)twPlace().world.onWall[1].points=k.pts;LAB.deviceTier=2;TWSC.k91=null;return twPut(r)}
function twKeep(){TWSC.k91={pol:D.app.effectPolicy.tour,aud:P.profile.audience,up:D.app.comfort.phoneUp,pts:twPlace().world.onWall[1].points};D.app.comfort.phoneUp=900;twSetup()}
AGSCENES.push({id:"tw_spot",where:"wall",label:"Tour on the wall · the spotlight and the balloon's fixes: the rest dims, the balloon close and tied, the mascot beside it, the tram keeps off the palace, the dock's name, the phone-up tip",
  q:T("nothing: starts the tour on the wall, looks at the wall, sets As is, turns away and back, then holds the phone up past the longest time","nada: começa a visita na parede, olha para a parede, põe Como está, vira-se e volta, depois segura o telemóvel no ar mais do que o tempo maior"),
  expect:T("Dimmed: the wall and the other places dim around the palace, the loops outside it pause; the balloon sits close beside the palace (its string visible), never on another name; Azu stands on its side. As is: nothing dims, and the tram fades out before the palace and its name. Away: a pill with Azu, “The Ribeira Palace” and an arrow. Past the longest phone-up: a tip only, the tour stays live.","Esbatido: a parede e os outros lugares escurecem à volta do paço, os ciclos fora dele param; o balão fica perto, ao lado do paço (com o fio visível), nunca sobre outro nome; o Azu fica do seu lado. Como está: nada escurece, e o elétrico desvanece antes do paço e do nome. Longe: uma pílula com o Azu, “O Paço da Ribeira” e uma seta. Depois do tempo maior no ar: só uma dica, a visita continua ao vivo."),
  setup:twKeep,act:function(){return twStart().then(function(ok){if(!ok)return twPutAll([false,"On tap's Tour was not there to press"]);return gsWait(800)}).then(function(r){if(Array.isArray(r))return r;
    var p=twPlace(),pb=wtPlaceBox(p),a=worldToScreen(pb.x0,pb.y0),z=worldToScreen(pb.x1,pb.y1),B={l:Math.min(a.x,z.x),t:Math.min(a.y,z.y),r:Math.max(a.x,z.x),b:Math.max(a.y,z.y)},b=twBox(".wt-ball"),az=ui.wt.azu,
      gap=b?Math.max(B.l-b.r,b.l-B.r,B.t-b.b,b.t-B.b,0):999,others=(WORLD.placed||[]).filter(function(q){return q.id!==p.id&&!q.hidden&&!q.off}).map(function(q){return{l:q.x,t:q.y,r:q.x+q.w,b:q.y+q.h}}),
      over=others.filter(function(o){return twHit(o,b)}).length,azb=az?{l:az.x-az.size*0.4,t:az.y-az.size,r:az.x+az.size*0.4,b:az.y}:null,cx=(B.l+B.r)/2,bside=b?((b.l+b.r)/2<cx?"left":"right"):"",
      azNear=!!az&&!!b&&Math.min(Math.abs(az.x-b.l),Math.abs(az.x-b.r),Math.abs(az.x-(b.l+b.r)/2))<=b.r-b.l,ptr=[].map.call(ph.querySelectorAll(".mn-ptr"),function(e){return+getComputedStyle(e).opacity}),
      paused=lifeNow().filter(function(x){return x.paused==="outside the told place"}).length,inA=twAlpha(cx,(B.t+B.b)/2),outA=twAlpha(12,worldBand().y0+12),slen=+ph.querySelector(".wtour").dataset.slen;
    var d={gap:Math.round(gap),over:over,slen:slen,azu:az&&Math.round(az.size),azOnBall:twHit(azb,b),azNear:azNear,side:[ui.wt.side,bside],ptr:ptr,paused:paused,alpha:[inA,outA],spot:ph.classList.contains("wt-spot")};
    var A=d.spot&&paused>=3&&ptr.every(function(o){return o<0.9})&&gap<=Math.max(72,(az?az.size:0)+16)&&over===0&&slen>=16&&!!az&&az.size>=64&&az.size<=96&&!d.azOnBall&&azNear;
    // As is: nothing dims; the tram (Arched gate's, on the riverside road) fades out wherever it would cover the palace or its name
    D.app.effectPolicy.tour="asis";var R=LIFE.run.ag1;if(R)R.next=0;var bad=0,seen=0,hid=0;
    return twUntil(function(){var t=WORLD.told,dr=LIFE.drawn.ag1;if(t&&dr&&dr.at!==TWSC.lastAt){TWSC.lastAt=dr.at;seen++;/* the boxes the frame itself kept off (round P10.9: the told place's label still settling between the draw and this check made a flaky red) */var av=dr.av&&dr.av.length?dr.av:t.box&&t.label?[t.box,t.label]:[t.box];var hit=av.some(function(q){return q&&dr.x0<q.x1&&q.x0<dr.x1&&dr.y0<q.y1&&q.y0<dr.y1});if(hit){hid++;if(dr.a>0.01)bad++}}return false},5000).then(function(){
      // the spot's own share of the canvas: its alpha against As is's, outside the place and inside it
      var inB=twAlpha(cx,(B.t+B.b)/2),outB=twAlpha(12,worldBand().y0+12);d.asis={spot:ph.classList.contains("wt-spot"),alpha:[inB,outB],tram:{frames:seen,inside:hid,shownInside:bad}};
      if(!(outA-outB>=60&&inA-inB<=20))A=false;var Bk=!d.asis.spot&&seen>0&&bad===0;D.app.effectPolicy.tour="dim";
      twDrag(260,0);return gsWait(1600).then(function(){var dk=ph.querySelector(".wt-dock"),nm=dk&&dk.querySelector(".wt-dockn"),ar=dk&&dk.querySelector(".wt-arrow"),db=twBox(".wt-dock");
        d.dock={state:ui.wt.look.state,name:nm?nm.textContent:"",arrow:!!ar,w:db?Math.round(db.r-db.l):0,inside:db?db.l>=0&&db.r<=ph.offsetWidth:false};
        var C=ui.wt.look.state==="away"&&d.dock.name===L(p.name)&&d.dock.arrow&&d.dock.inside&&d.dock.w>=120;
        twDrag(-260,0);return gsWait(900).then(function(){D.app.comfort.phoneUp=1;return gsWait(1300)}).then(function(){twStep("g1");return twUntil(function(){return!!ph.querySelector(".wtour .wt-tip")},3000)}).then(function(tip){
          d.tip={shown:tip,rest:ph.classList.contains("wt-resting"),state:ui.wt.look.state};var Dd=tip&&!d.tip.rest;
          return twPutAll(A&&Bk&&C&&Dd?[true,"the spotlight dims the rest ("+inA+" / "+outA+" alpha), "+paused+" loops paused; the balloon "+d.gap+" px from the palace, its string "+slen+" px, Azu beside it; As is: the tram hidden in "+hid+" frames over the palace; the dock says “"+d.dock.name+"”; the phone-up gives a tip only",d]:[false,"the spotlight or the balloon's fixes are not all there"+(A?"":" (spot, balloon)")+(Bk?"":" (As is, tram)")+(C?"":" (dock)")+(Dd?"":" (tip)"),d])})})})})}});
AGSCENES.push({id:"tw_onwall",where:"wall",label:"Tour on the wall · the step's On the wall row: the ships at the quay as the guide says “river”",
  q:T("nothing: starts the tour on the wall and lets it reach the story's step about the river","nada: começa a visita na parede e deixa-a chegar ao passo da história sobre o rio"),
  expect:T("At the word “river” of the line, a ship rocks at the quay by the palace (one moment, through the director); a use that does not point at the content does not play for Expert.","Na palavra “rio” da frase, um navio balança no cais junto ao paço (um momento, pelo realizador); um uso que não aponta para o conteúdo não toca para o Especialista."),
  setup:function(){twKeep();P.profile.audience="expert";emit("profileChanged","audience")},act:function(){return twStart().then(function(ok){if(!ok)return twPutAll([false,"On tap's Tour was not there to press"]);
    twStep("g4");var t0=performance.now();return twUntil(function(){return G.sowLast&&G.sowLast.step==="g4"&&G.sowLast.at>t0},20000)}).then(function(r){if(Array.isArray(r))return r;
    var last=G.sowLast,run=lifeNow().filter(function(x){return x.id==="rp2"})[0]||{},w=(G.sow&&G.sow.pick&&G.sow.pick.word)||-1,said=(G.words[w]||{}).w||"";
    var d={fired:!!r,last:last,run:run.run,word:said,dr:LIFE.drawn.rp2};
    // the same step with the use marked as decoration: Expert does not see it
    twPlace().world.onWall[1].points=false;twStep("g4");var t1=performance.now();
    return twUntil(function(){return G.sow&&G.sow.log.length&&G.sow.log[0].act==="skip"},20000).then(function(sk){d.decoration=G.sow&&G.sow.log;
      var good=!!r&&/river/.test(last.why)&&run.run>=0&&!!sk;
      return twPutAll(good?[true,"the ship plays "+last.why+" (one moment through the director), and not for Expert once it is decoration",d]:[false,"the step's On the wall row did not play as it should",d])})})}});
/* a scene's run pressed as the visitor presses it: the tour at the 1755 step, the offer awaited, Show me tapped; the clock four times
   as fast (the console's speed, as the ladder's scenes speed theirs) */
function twQuake(motion,o){o=o||{};return function(){twMotion(motion);if(o.aud){P.profile.audience=o.aud;emit("profileChanged","audience")}if(o.tier!=null)LAB.deviceTier=o.tier;if(o.sound)P.guide.mute=false;
  return twStart().then(function(ok){if(!ok)return twPutAll([false,"On tap's Tour was not there to press"]);twStep("g7");
    return twUntil(function(){return G.scene&&G.scene.phase==="offer"&&G.scene.at&&ph.querySelector('[data-ws="show"]')},30000)}).then(function(r){if(Array.isArray(r))return r;
    if(!r)return twPutAll([false,"the scene was not offered",{scene:G.scene&&G.scene.log,last:G.sceneLast}]);
    var offer={chips:ph.querySelectorAll("[data-ws]").length,said:Object.keys(G.scene.said),mood:azMood()};gsTouch(ph.querySelector('[data-ws="show"]'));G.scene.speed=4;var mid={};
    return twUntil(function(){var s=G.scene;if(s&&s.phase==="play"){mid.suspend=LIFE.suspend;mid.mood=azMood();mid.bead=ui.wt.size;mid.top=!!ph.querySelector(".ws-top .ts-recon");if(s.shake&&s.shake.k>0)mid.shook=Math.max(mid.shook||0,Math.abs(s.shake.x))}return!G.scene},60000).then(function(done){
      var L0=G.sceneLast||{},d={offer:offer,mid:mid,done:done,seen:L0.seen,pulses:L0.pulses,said:L0.said,plan:L0.plan&&{form:L0.plan.form,version:L0.plan.version,scope:L0.plan.scope,len:L0.plan.len_s,parts:L0.plan.parts,sounds:L0.plan.sounds},k:L0.k,
        snd:(L0.snd||[]).map(function(x){return{key:x.key,t:x.t,played:x.played,why:x.why,pan:x.pan,vol:x.vol}}),next:G.i,crack:L0.crack||null};
      return twPutAll(o.check(d)?[true,o.ok(d),d]:[false,"the scene did not play as it should",d])})})}}
/* each sound of the plan logged once, at its part's time (within 1.2 s of the clock: the console's clock runs 4 times as fast) */
function twSndAtParts(d){var P0=d.plan&&d.plan.sounds||[];return P0.length>0&&P0.every(function(q){var r=(d.snd||[]).filter(function(x){return x.key===q.key});return r.length===1&&(q.t<0||Math.abs(r[0].t-q.t)<=1.2)})}
/* the cracks part played its asset (round P9.4, H2c: the crack mask revealed to its end, drawn frame by frame) when its record plays for
   visitors; else its code twin's hairlines (1-2 px at the wall's framing) */
function twCracksAsset(d){var c=d.crack||{},r=c.rung||{};if(r.rung==="file")return r.rec==="h2c_cracks"&&!!c.file&&c.file.state==="ready"&&c.file.drawn>10&&c.file.k>=0.99;return!!c.px&&c.px.core<=2&&c.px.edge<=1}
function twCracksLine(d){var c=d.crack||{},r=c.rung||{};return r.rung==="file"?"the asset "+r.rec+", revealed to "+(c.file&&c.file.k):"the code twin, "+(c.px&&c.px.core)+" px ("+r.why+")"}
AGSCENES.push({id:"tw_quake",where:"wall",label:"Tour on the wall · the earthquake v1: offered, Show me, the rumble, the cracks, the palace's fall, the river, the fire, the quiet, then the rebuilding, each with its sound",
  q:T("nothing: plays the tour on the wall to the step of 1 November 1755, then taps Show me","nada: toca a visita na parede até ao passo de 1 de novembro de 1755, depois toca em Mostra-me"),
  expect:T("After the step's line: a gentle notice and the offer with its length, Show me / Just tell me. Show me (the tour's sound on): the wall's own picture shakes a few mm and settles (felt as pulses) under a deep rumble; thin cracks run out from the palace along the tiles' joints and across the glaze with a clink (the crack mask revealed; its code twin hairlines); the palace's roofline drops behind its patch in a cloud of dust, which settles; the river draws back from the quay and rises over it; a slow orange glow over the city; the wall goes ash grey with a distant bell and one line; then a warm chord, the rebuilding line and the colour back. Azu serious, Wall Life still, the Reconstruction label at the top; the music low under it all, every sound low under Azu's words.","Depois da frase do passo: uma nota delicada e a oferta com a duração, Mostra-me / Conta-me só. Mostra-me (com o som da visita): a própria imagem da parede treme alguns mm e acalma (sentido em pulsos) com um ronco fundo; fendas escuras alastram do paço pelos azulejos com um tilintar; o telhado do paço cai atrás do seu remendo numa nuvem de pó, que assenta; o rio recua do cais e sobe por cima dele; um brilho laranja lento sobre a cidade; a parede fica cinzenta com um sino ao longe e uma frase; depois um acorde caloroso, a frase da reconstrução e a cor de volta. O Azu sério, a Vida na parede parada, o rótulo Reconstituição em cima; a música baixa por baixo de tudo, cada som baixo sob as palavras do Azu."),
  setup:twKeep,act:twQuake("",{sound:true,check:function(d){return d.done&&d.offer.chips===2&&d.offer.mood==="serious"&&d.mid.mood==="serious"&&!!d.mid.suspend&&d.mid.top&&d.mid.shook>0&&JSON.stringify(d.seen)===JSON.stringify(["rumble","cracks","fall","river","fire","quiet"])&&d.pulses>0&&d.said.length>=4&&
      ["fall","river","fire"].every(function(k){return(d.k||{})[k]>0})&&twSndAtParts(d)&&d.snd.every(function(x){return x.played})&&twCracksAsset(d)},
    ok:function(d){return"offered ("+d.plan.len+" s), shown: "+d.seen.join(", ")+" (the cracks: "+twCracksLine(d)+"), "+d.pulses+" haptic pulses, the sounds "+d.snd.map(function(x){return x.key+" at "+(x.t<0?"the rebuilding":x.t+" s")}).join(", ")+"; then the rebuilding; Azu serious, Wall Life suspended"}})});
AGSCENES.push({id:"tw_quake_calm",where:"wall",label:"Tour on the wall · the earthquake at the motion level Calm: four stills cross-faded, no shake, no haptics; muted, its sounds silent",
  q:T("nothing: Calm motion, the tour muted, the tour on the wall to the 1755 step, then Show me","nada: movimento Calmo, a visita sem som, a visita na parede até ao passo de 1755, depois Mostra-me"),
  expect:T("The same offer; Show me: four stills one after another, one an act (the wall before, the cracks and the fall, the arcades standing, today's river front), cross-faded, nothing shakes, no haptics; the lines as ever. The tour is muted, so none of its sounds plays (each one's cue says why).","A mesma oferta; Mostra-me: quatro imagens paradas, uma por ato (a parede antes, as fendas e a queda, as arcadas de pé, a frente ribeirinha de hoje), em fundido, nada treme, sem vibração; as frases como sempre. A visita está sem som, por isso nenhum dos seus sons toca (cada um diz porquê)."),
  setup:twKeep,act:twQuake("calm",{check:function(d){return d.done&&d.plan.form==="calm"&&!d.mid.shook&&JSON.stringify(d.seen)===JSON.stringify(["before","cracks","arcades","today"])&&d.pulses===0&&d.said.length>=4&&
      d.snd.length===d.plan.sounds.length&&d.snd.every(function(x){return!x.played&&/muted/.test(x.why)})&&d.plan.sounds.every(function(q){return q.vol<=0.41})},
    ok:function(d){return"Calm: the stills "+d.seen.join(", ")+", no shake, no pulses; the "+d.snd.length+" sounds silent (the tour muted), each at its Calm volume"}})});
/* a word per version (call 113 b): the Editor's On the wall row of the story's river step, a word tapped in Expert · EN and another in
   Fun · EN through the scope bar's audience; each version keeps its own, and a version with none says "not set" */
function twWordRow(){ui.tab="places";ui.level=9;ui.sel.gstep="g4";ui.op.m3=true;ui.op["gs:g4"]=true;renderEditor();var j=(ui.fullSteps||D.tour.guideSteps).findIndex(function(s){return s.id==="g4"});
  return{j:j,root:ui.fullSteps?"ui.fullSteps":"D.tour.guideSteps",st:(ui.fullSteps||D.tour.guideSteps)[j]}}
function twWordTap(re){var r=twWordRow(),f=ed.querySelector('[data-fo="gs:g4"]'),bs=f?[].slice.call(f.querySelectorAll('[data-set^="@'+r.root+"."+r.j+'.onWallWord."]')):[],b=bs.filter(function(x){return re.test(x.textContent)})[0];
  if(b){b.scrollIntoView({block:"center"});gsTouch(b)}return!!b}
function twAud(a){var b=document.querySelector('#pbar [data-pf="audience|'+a+'"]');if(b)gsTouch(b);else{P.profile.audience=a;emit("profileChanged","audience")}renderEditor();return!!b}
AGSCENES.push({id:"tw_word",where:"wall",label:"Tour on the wall · a word per version: the step's On the wall row keeps the word tapped in each version of the line",
  q:T("nothing: opens the river step's On the wall row in Places, taps “castle” in Expert · EN, switches the scope bar to Fun, taps “palace”, then looks at the versions","nada: abre a linha Na parede do passo do rio em Lugares, toca em “castle” em Especialista · EN, muda a barra para Divertido, toca em “palace”, depois vê as versões"),
  expect:T("Each version keeps its own word: Expert · EN “castle”, Fun · EN “palace”, the Portuguese ones as they were; a version with no word says “not set” (it plays at the step's start); the tour on the wall plays the ship at the Fun line's word for a Fun visitor.","Cada versão guarda a sua palavra: Especialista · EN “castle”, Divertido · EN “palace”, as portuguesas como estavam; uma versão sem palavra diz “not set” (toca no início do passo); a visita na parede toca o navio na palavra da frase Divertido para um visitante Divertido."),
  setup:function(){twKeep();TWSC.word={aud:P.profile.audience,w:JSON.parse(JSON.stringify(twPlace()&&D.tour.guideSteps.filter(function(s){return s.id==="g4"})[0].onWallWord||{}))};twAud("expert")},
  act:function(){var d={},st=twWordRow().st,put=function(r){var k=TWSC.word||{};var s0=D.tour.guideSteps.filter(function(s){return s.id==="g4"})[0];if(s0)s0.onWallWord=k.w;if(k.aud)twAud(k.aud);ui.tab="guide";renderEditor();return twPutAll(r)};
    d.tapE=twWordTap(/^castle$/);d.expert=JSON.parse(JSON.stringify(twWordRow().st.onWallWord));d.audB=twAud("fun");d.tapF=twWordTap(/^palace$/);d.fun=JSON.parse(JSON.stringify(twWordRow().st.onWallWord));
    // a version with none: Fun · PT cleared, its line in the row says not set
    var s1=twWordRow().st;delete s1.onWallWord["pt|fun"];renderEditor();var vs=ed.querySelector('[data-fo="gs:g4"] [data-stgvers="onWallWord"]');d.vers=vs?vs.textContent:"";
    s1.onWallWord["pt|fun"]=TWSC.word.w["pt|fun"];
    // the tour on the wall for a Fun visitor: the ship at the word tapped in Fun's line
    return twStart().then(function(ok){if(!ok)return put([false,"On tap's Tour was not there to press",d]);twStep("g4");var t0=performance.now();
      return twUntil(function(){return G.sowLast&&G.sowLast.step==="g4"&&G.sowLast.at>t0},20000).then(function(f){d.fired=f&&G.sowLast.why;
        var good=d.tapE&&d.tapF&&d.audB&&+d.expert["en|expert"]===9&&+d.fun["en|fun"]===18&&+d.fun["en|expert"]===9&&+d.fun["pt|expert"]===+TWSC.word.w["pt|expert"]&&/not set/.test(d.vers)&&/palace/.test(d.fired||"");
        return put(good?[true,"each version keeps its word (Expert · EN “castle”, Fun · EN “palace”), a version with none is “not set”, and the Fun tour plays the ship "+d.fired,d]:[false,"the word per version did not hold",d])})})}});
AGSCENES.push({id:"tw_flip",where:"wall",label:"Tour on the wall · the flip card's tile: a tile of the wall glows, a tap turns it over, the fact on its back",
  q:T("nothing: plays the tour on the wall to the fun fact, turns the phone a little left, then taps the glowing tile","nada: toca a visita na parede até à curiosidade, vira o telemóvel um pouco para a esquerda, depois toca no azulejo que brilha"),
  expect:T("The step asks to tap the tile (not the card); a tile beside the palace glows at its true size; a tap turns it on its hinge and the fact shows on its back, inside the screen.","O passo pede para tocar no azulejo (não no cartão); um azulejo junto ao paço brilha no seu tamanho real; um toque vira-o na dobradiça e a curiosidade aparece no verso, dentro do ecrã."),
  setup:twKeep,act:function(){return twStart().then(function(ok){if(!ok)return twPutAll([false,"On tap's Tour was not there to press"]);twDrag(60,0);return gsWait(400)}).then(function(r){if(Array.isArray(r))return r;twStep("g2");
    return twUntil(function(){var e=ph.querySelector(".wtour .wt-flip");return!!e&&e.offsetWidth>0},6000)}).then(function(r){if(Array.isArray(r))return r;var f=ph.querySelector(".wtour .wt-flip"),fb=twBox(".wtour .wt-flip"),W=ph.offsetWidth;
    var d={stage:ui.wt.stage&&ui.wt.stage.stage,line:stepText(D.tour.guideSteps[G.i]),tile:fb,inside:!!fb&&fb.l>=0&&fb.r<=W};if(!f)return twPutAll([false,"no tile on the wall",d]);gsTouch(f);
    return gsWait(themeMs("--ts-duration-slower")+500).then(function(){var bc=twBox(".wtour .wt-flip .bc");d.on=f.classList.contains("on");d.back=bc;d.backIn=!!bc&&bc.l>=0&&bc.r<=W;d.fact=(f.querySelector(".bc .wt-flipa")||{}).textContent;
      var good=d.stage==="out"&&/tile/.test(d.line)&&d.inside&&d.on&&d.backIn&&!!d.fact;
      return twPutAll(good?[true,"the tile glows by the palace, “"+d.line.slice(0,40)+"…”; tapped, it turns over: “"+d.fact+"”",d]:[false,"the flip tile did not play as it should",d])})})}});
