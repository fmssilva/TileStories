/* The end's keepsakes, tested in the prototype (round P10.10; study _4.5 E6, E7; Lab only): the console's scenes press what the developer
   presses. end_postcard ends A tour of the wall (the show's Not now), takes the photo's offer and the postcard (Azu waving, the frame and
   its credit line) and shares it; end_selfie takes the selfie composite with the stand-in front camera and checks its honesty (the line
   said and shown, the label on the picture); end_card walks a tour with a detour and a stop skipped, and the visit card draws the path as
   walked, Expert's score, then Fun's stamps; end_editor changes App › 1.3 › Capture and share › The frame and the postcard on the phone
   changes in place. The phone's share sheet is the OS's: here a stand-in records what it was handed (the Lab's stand-in, put back). */
var CAPSC={};
/* the scene's setup over the show's (world/time-scenes.js ctsSetup): the visit's offer forgotten, the keepsakes closed; the share sheet's stand-in */
function capsSetup(){ctsSetup();CAPSC.k={off:sgMem().capOffered,share:navigator.share,can:navigator.canShare,aud:P.profile.audience};sgMem().capOffered=false;capClose();ui.cap.kept={};ui.cap.pics={};ui.cap.offer=false;ui.capVisit=null;
  CAPSC.handed=[];navigator.share=function(o){CAPSC.handed.push({files:(o.files||[]).map(function(f){return{name:f.name,type:f.type,size:f.size}}),title:o.title});return Promise.resolve()};navigator.canShare=function(o){return!!(o&&o.files&&o.files.length)}}
function capsPut(r){var k=CAPSC.k||{};navigator.share=k.share;navigator.canShare=k.can;sgMem().capOffered=!!k.off;capClose();ui.cap.offer=false;if(k.aud){P.profile.audience=k.aud;emit("profileChanged","audience")}if(G.on)stopTour();if(ui.wt)wtEnd();return ctsPut(r)}
/* A tour of the wall to its end, the show's offer answered Not now (a real tap): What next? with the photo's offer */
function capsTourEnd(){return ctsTourEnd().then(function(ok){if(!ok)return false;gsTap('[data-ws="tell"]');return twUntil(function(){return ui.wt&&ui.wt.end&&ph.querySelector(".cap-row")},20000)})}
function capsOpened(k){return twUntil(function(){return ui.cap.open===k&&!ui.cap.busy&&ui.cap.pics[k]&&ph.querySelector('.cap-sheet [data-cap-pic="'+k+'"]')},20000)}

AGSCENES.push({id:"end_postcard",where:"wall",label:"The end · a tour's end: the show's Not now, the photo's offer, the postcard (the guide waving, the frame, the credit line), Share",
  q:T("nothing: plays A tour of the wall to its end, presses Not now on the show, then A postcard, then Share","nada: toca Uma volta à parede até ao fim, carrega em Agora não no espetáculo, depois em Um postal e em Partilhar"),
  expect:T("What next? opens with the guide's offer (Before you go, would you like a postcard…) and A postcard · A selfie · Your visit card · Not now. A postcard: a flash, then the wall as the phone saw it, the place in the spotlight, the guide waving on the ledge, a tile frame with the place's and the wall's names and the credit line. Share hands the picture to the phone's share sheet.",
    "O painel O que fazer a seguir? abre com a oferta do guia (Antes de ir, quer um postal…) e Um postal · Uma selfie · O seu cartão da visita · Agora não. Um postal: um clarão, depois a parede como o telemóvel a via, o lugar em destaque, o Azu a acenar na beira, uma moldura de azulejos com os nomes do lugar e da parede e a linha de créditos. Partilhar entrega a imagem à partilha do telemóvel."),
  setup:function(){capsSetup()},
  act:function(){var d={},bad=function(why){return capsPut([false,why,d])};
    return capsTourEnd().then(function(ok){if(!ok)return bad("What next? did not follow the tour's end ("+(ui.cap.offerWhy||"")+")");return twUntil(function(){return ui.cap.said.indexOf("cap_offer")>=0},3000)}).then(function(r){if(Array.isArray(r))return r;d.row=(ph.querySelector(".cap-row")||{}).dataset.capRow;d.said=ui.cap.said.slice();d.chips=[].map.call(ph.querySelectorAll(".cap-row [data-cap]"),function(x){return x.dataset.cap}).join();
      if(d.row!=="offer"||d.said.indexOf("cap_offer")<0||d.chips!=="postcard,selfie,card,notnow")return bad("the photo's offer is not at the top of What next? ("+JSON.stringify(d)+")");
      gsTap('.cap-row [data-cap="postcard"]');return capsOpened("postcard")}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("A postcard did not open the postcard");
      d.pc={azu:ui.cap.azu,frame:ui.cap.frame,spot:ui.cap.spot,kept:Object.keys(ui.cap.kept),flash:ui.cap.flash,said:ui.cap.said.slice(-1)[0]};
      if(!/wav|still/.test(d.pc.azu||"")||!d.pc.frame.credit||!d.pc.spot||!d.pc.spot.place||d.pc.kept.join()!=="photo"||!/^cap_pose_/.test(d.pc.said))return bad("the postcard lacks Azu, the spotlight, the credit line or its pose line ("+JSON.stringify(d.pc)+")");
      gsTap('.cap-sheet [data-cap="share"]');return twUntil(function(){return!!ui.cap.shared},6000)}).then(function(r){if(Array.isArray(r))return r;d.shared=ui.cap.shared;d.handed=CAPSC.handed.slice();
      if(!r||d.shared.how!=="share"||!d.handed.length||d.handed[0].files[0].type!=="image/png"||!(d.handed[0].files[0].size>20000))return bad("Share did not hand the postcard to the share sheet ("+JSON.stringify(d.shared)+")");
      return capsPut([true,"the offer at What next?'s top ("+d.chips+"), the postcard ("+d.pc.azu+", the "+d.pc.frame.kind+" frame, its credit line, "+d.pc.spot.place+" in the spotlight), Share handed a "+Math.round(d.handed[0].files[0].size/1024)+" KB PNG to the share sheet",d])})}});

AGSCENES.push({id:"end_selfie",where:"wall",label:"The end · the selfie composite: the stand-in front camera, the guide beside, the panel behind, said honestly",
  q:T("nothing: plays A tour of the wall to its end, presses Not now on the show, then A selfie with Azu","nada: toca Uma volta à parede até ao fim, carrega em Agora não no espetáculo, depois em Uma selfie com o Azu"),
  expect:T("The selfie: the panel's crop behind, the front camera's picture (the Lab's stand-in) in front with the guide beside, the label “Composite · the panel added” on the picture, and the guide says the front camera can't see the wall, so this is a composite.",
    "A selfie: o recorte do painel atrás, a imagem da câmara da frente (a substituta do Lab) à frente com o guia ao lado, a etiqueta “Montagem · o painel acrescentado” na imagem, e o Azu diz que a câmara da frente não vê a parede, por isso é uma montagem."),
  setup:function(){capsSetup()},
  act:function(){var d={},bad=function(why){return capsPut([false,why,d])};
    return capsTourEnd().then(function(ok){if(!ok)return bad("What next? did not follow the tour's end");gsTap('.cap-row [data-cap="selfie"]');return capsOpened("selfie")}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("A selfie did not open the selfie");
      d.label=ui.cap.label;d.said=ui.cap.said.slice(-1)[0];d.honest=(ph.querySelector(".cap-sheet .cap-honest")||{}).textContent||"";d.azu=ui.cap.azu;d.kept=ui.cap.kept.photo&&ui.cap.kept.photo.kind;
      if(d.label!==TXT("cap_composite")||d.said!=="cap_selfie_honest"||d.honest!==TXT("cap_selfie_honest")||!d.azu||d.kept!=="selfie")return bad("the selfie is not said honestly ("+JSON.stringify(d)+")");
      return capsPut([true,"the selfie composite: “"+d.label+"” on the picture, Azu ("+d.azu+") beside the stand-in, the honesty line said and shown: “"+d.honest+"”",d])})}});

AGSCENES.push({id:"end_card",where:"wall",label:"The end · the visit card: a tour with a detour and a stop skipped; the path as walked; Expert's score, then Fun's stamps",
  q:T("nothing: starts A tour of the wall, taps the Arcaded house mid-stop (a detour) and Continue, skips the next stop (Seen it), walks on to the end, then opens Your visit card at Expert and at Fun",
    "nada: começa Uma volta à parede, toca na Casa com arcadas a meio de uma paragem (um desvio) e Continuar, salta a paragem seguinte (Já vi), segue até ao fim, depois abre O seu cartão da visita em Especialista e em Diversão"),
  expect:T("The visit card's strip numbers the places in the order walked: the Arcaded house dashed (a detour), the skipped stop not drawn. Expert: the quiz's score. Fun: the stamps (the route's among them).",
    "A faixa do cartão numera os lugares pela ordem em que foram percorridos: a Casa com arcadas a tracejado (um desvio), a paragem saltada não aparece. Especialista: a pontuação do quiz. Diversão: os carimbos (o da volta entre eles)."),
  setup:function(){capsSetup();P.profile.audience="expert";emit("profileChanged","audience")},
  act:function(){var d={},bad=function(why){return capsPut([false,why,d])},R0=function(){return ui.route};
    rtStart("wall_tour",{why:"the scene",from:"start",pose:true});
    return twUntil(function(){return R0()&&R0().phase==="stop"&&G.on},15000).then(function(ok){if(!ok)return bad("the tour did not start");d.first=R0().stops[R0().i].place;
      // a detour: a tap on a place with no stop (the Arcaded house's story is to come), its On tap closed, then Continue
      firstAnswer("world.tap",placeById("arcaded_house"));return twUntil(function(){return!ui.route&&ui.routeHeld},4000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("the tap did not hold the route (a detour)");
      tapClose();goScreen("main",{stop:"closed"});renderPhone(false);return twUntil(function(){return!!ph.querySelector('.rt-offer [data-rtoff="cont"]')},15000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("no Continue after the detour");
      gsTap('.rt-offer [data-rtoff="cont"]');return twUntil(function(){return R0()&&R0().phase==="stop"&&G.on},12000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("Continue did not resume the tour");
      // the stop's end: Skip the next stop (Seen it): never walked to
      rtsEnd();return twUntil(function(){return!!ph.querySelector('.rt-choices [data-rtc="skip"]')},20000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok){var R=R0();return bad("the stop's end offered no Skip ("+JSON.stringify({phase:R&&R.phase,choose:R&&R.choose&&R.choose.kind,rtc:[].map.call(ph.querySelectorAll("[data-rtc]"),function(x){return x.dataset.rtc}),atStop:pv("D.wall.routeRules.atStop"),i:R&&R.i,place:R&&R.stops[R.i].place,walked:R&&R.state.walked})+")")}
      d.skip=R0().stops[R0().next!=null?R0().next:R0().i].place;gsTap('.rt-choices [data-rtc="skip"]');return twUntil(function(){return!!ph.querySelector('.rt-choices [data-rtc="seen"]')},3000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("Skip did not ask");
      d.skip=(R0().choose||{}).id||d.skip;gsTap('.rt-choices [data-rtc="seen"]');return twUntil(function(){return R0()&&R0().phase==="link"},4000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("Seen it brought no link");
      rtsTurn();return twUntil(function(){return R0()&&R0().phase==="stop"&&G.on},12000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("the next stop did not begin");
      var R=R0(),cur=R.stops[R.i].place;d.last=cur;R.stops.forEach(function(s){if(s.place!==cur&&R.state.done.indexOf(s.place)<0)R.state=routeReduce(R.state,{type:"skip",id:s.place,how:"seen"},rtCtx(R,rtHere()))});
      // the quiz along the tour, as its rally reports its end (Expert's score reads the visit's quizzes)
      emit("rally.done",2,3);rtsEnd();return twUntil(function(){return G.scene&&G.scene.sc.kind==="show"&&G.scene.phase==="offer"},20000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("the tour's end offered no show");
      gsTap('[data-ws="tell"]');return twUntil(function(){return ui.wt&&ui.wt.end&&ph.querySelector('.cap-row [data-cap="card"]')},20000)}).then(function(ok){if(Array.isArray(ok))return ok;if(!ok)return bad("What next? has no visit card");
      gsTap('.cap-row [data-cap="card"]');return capsOpened("card")}).then(function(r){if(Array.isArray(r))return r;if(!r)return bad("Your visit card did not open");
      d.walked=ui.capVisit.walked.map(function(w){return w.id+":"+w.how});d.expert={rows:vcLast.rows.slice(),dots:vcLast.strip?vcLast.strip.dots:[]};var ids=d.expert.dots.map(function(x){return x.id}),det=d.expert.dots.filter(function(x){return x.how==="detour"}).map(function(x){return x.id});
      if(ids.indexOf(d.skip)>=0)return bad("the skipped stop is drawn ("+JSON.stringify(d.expert.dots)+")");if(det.join()!=="arcaded_house")return bad("the detour is not drawn as one ("+JSON.stringify(d.expert.dots)+")");
      if(ids[0]!==d.first||ids[ids.length-1]!==d.last)return bad("the path is not in the order walked ("+ids.join(" → ")+")");if(d.expert.rows.indexOf("score")<0||d.expert.rows.indexOf("stamps")>=0)return bad("Expert's card has no score, or stamps ("+d.expert.rows+")");
      P.profile.audience="fun";emit("profileChanged","audience");return capOpen("card","the scene").then(function(){return capsOpened("card")})}).then(function(r){if(Array.isArray(r))return r;d.fun={rows:vcLast.rows.slice()};
      if(d.fun.rows.indexOf("stamps")<0||d.fun.rows.indexOf("score")>=0)return bad("Fun's card has no stamps, or a score ("+d.fun.rows+")");
      return capsPut([true,"walked "+d.expert.dots.map(function(x){return x.n+" "+x.id+(x.how!=="stop"?" ("+x.how+")":"")}).join(" → ")+"; "+d.skip+" skipped, not drawn; Expert: "+d.expert.rows.join(", ")+"; Fun: "+d.fun.rows.join(", "),d])})}});

AGSCENES.push({id:"end_editor",where:"wall",label:"The end · the Editor: App › 1.3 › Capture and share › The frame: the sticker frame, and the postcard on the phone changes in place",
  q:T("nothing: opens the postcard, then in App › Screens › Capture and share picks The sticker frame, then A clean tile frame","nada: abre o postal, depois em App › Ecrãs › Captar e partilhar escolhe A moldura de autocolantes, depois A moldura limpa de azulejos"),
  expect:T("The postcard on the phone redraws with the sticker frame (its tiles in the accent, round corners, stickers), then back to the clean tile frame; one Undo step each.",
    "O postal no telemóvel volta a desenhar-se com a moldura de autocolantes (azulejos na cor de destaque, cantos redondos, autocolantes), depois volta à moldura limpa; um passo de Desfazer cada."),
  setup:function(){capsSetup();CAPSC.tab=ui.tab;CAPSC.frame=JSON.stringify(D.app.capture.frame)},
  act:function(){var d={},bad=function(why){D.app.capture.frame=JSON.parse(CAPSC.frame);ui.tab=CAPSC.tab;renderEditor();return capsPut([false,why,d])},cell=function(){return pv("D.app.capture.frame")};
    capOpen("postcard","the scene");return capsOpened("postcard").then(function(ok){if(!ok)return bad("the postcard did not open");d.k0=ui.cap.frame.kind;d.u0=ui.cap.pics.postcard.url.length;
      ui.tab="app";ui.op["n:1.3"]=true;ui.op["ap:capture"]=true;renderEditor();var b=ed.querySelector('[data-set="@D.app.capture.frame"][data-v="stickers"]');if(!b)return bad("App › 1.3 › Capture and share has no The frame row");d.undo0=undoCan().undo;b.click();
      return twUntil(function(){return ui.cap.frame&&ui.cap.frame.kind==="stickers"&&!ui.cap.busy&&ph.querySelector('.cap-sheet [data-cap-pic="postcard"]')},15000)}).then(function(r){if(Array.isArray(r))return r;d.k1=ui.cap.frame.kind;d.cell=cell();d.undo1=undoCan().undo;
      if(!r||d.k1!=="stickers"||d.undo1!==d.undo0+1)return bad("the sticker frame did not show on the postcard in place ("+JSON.stringify(d)+")");var b=ed.querySelector('[data-set="@D.app.capture.frame"][data-v="tiles"]');if(b)b.click();
      return twUntil(function(){return ui.cap.frame&&ui.cap.frame.kind==="tiles"&&!ui.cap.busy},15000)}).then(function(r){if(Array.isArray(r))return r;d.k2=ui.cap.frame&&ui.cap.frame.kind;D.app.capture.frame=JSON.parse(CAPSC.frame);ui.tab=CAPSC.tab;renderEditor();
      if(!r)return bad("the clean tile frame did not come back");return capsPut([true,"The frame: "+d.k0+" → "+d.k1+" (the postcard redrawn in place, one Undo step) → "+d.k2,d])})}});
