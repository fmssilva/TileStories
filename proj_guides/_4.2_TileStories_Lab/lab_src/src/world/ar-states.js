/* The AR session's states on the wall screen, and the flat wall (round L3f, "Estados AR, parede plana"; Unity M3c). One hint system over
   the wall: the words in the dock under the search (components/messages.js sysNotice, the one record main.hint), one visual layer (.ars:
   the scan frame's four corners) under the chrome, the markers by the session (shown, ghosted, hidden). Each state (AR_STATES):
   - Finding the wall (Localising): the corners breathe in the middle, no marker yet; the words join after find_words_s.
   - Wall found (the first lock, and every lock after Relocalising or Lost): visual only, the corners open out to the wall and fade, the
     markers fade in.
   - Pointed away (Tracking, the wall off the screen: LookAwayRule Away): "Point your phone at the tiles" and the mini-map, at once.
   - Too dark, Moving fast, Too far (Limited, the device's reason): one line each, at once; the markers stay.
   - Lost (no reason known): the markers stay lost_fade_s, then fade; then "Point your phone at the tiles".
   - Too close: Standing spots' own pill (A step back, safety): no AR words over it.
   - Relocalising (back from a pause, or after Lost): the corners breathe where the wall was, the markers ghosted; words after
     again_words_s.
   - A phone without AR (App › 1.3.4 › A phone without AR: The flat wall): the flat wall, one quiet mark "AR is off".
   - The camera off mid-visit (another app took it, its permission turned off in the phone's settings): the flat wall, the words and
     Turn on. Refused at the camera page goes to Explore (the flow: screen/explore.js), never here.
   Calm: one notice at a time and never while On tap, a card, a tour or a panel covers the wall (mainOn: they keep the screen; the markers
   fade under them as the session says); while words show Azu steps back (the ✦ quieter, still a button) and nothing unprompted starts.
   The flat wall: the wall's one photo, always frontal, panned by a finger and zoomed from the whole wall (its fit) to 3.2x; the screen's
   ground round it; every marker, On tap, card and tour on it.
   Lab only: the Preview strip's AR menu stands in for the device (LAB.ar); the camera feed's darkness, blur and distance are the Lab's
   pictures of them (Browser-only, not judged); the console scene ar_states presses each. Unity: WallArSessionHost (ArSessionRule.Step,
   ARSession.notTrackingReason → the reason), ArStateHintView (the record main.hint), ScanFrameView (four UI Toolkit corners, USS
   translate / scale / opacity transitions: Native; the corner's soft shadow a 9-slice sprite: Import), FlatWallView (the photo on a
   quad before an orthographic camera, DevCameraInput's pan and zoom). */
var AR_RULES={find_words_s:3,lost_fade_s:1,again_words_s:4,lock_ms:700,flat_min:0.45,start_ms:1800};
/* each state: its words (none · after a delay · now · a mark · its owner's), its visual (scan · lock · flat · none), the markers, its
   notice's icon and words, and what Unity reads for it */
var AR_STATES=[
  {id:"finding",name:"Finding the wall",words:"after",after:"find_words_s",visual:"scan",markers:"hidden",icon:"scan",title:"ar_find",line:"ar_find_line",unity:"Localising"},
  {id:"found",name:"Wall found",words:"none",visual:"lock",markers:"fade in",unity:"the lock (Localising or Relocalising → Tracking)"},
  {id:"away",name:"Pointed away",words:"now",visual:"none",markers:"off the screen",icon:"scan",title:"main_hint",line:"main_hint_line",unity:"Tracking · LookAwayRule Away"},
  {id:"dark",name:"Too dark",words:"now",visual:"none",markers:"shown",icon:"sun",title:"ar_dark",line:"ar_dark_line",unity:"Limited · InsufficientLight"},
  {id:"fast",name:"Moving fast",words:"now",visual:"none",markers:"shown",icon:"wave",title:"ar_fast",line:"ar_fast_line",unity:"Limited · ExcessiveMotion"},
  {id:"far",name:"Too far",words:"now",visual:"none",markers:"hidden",icon:"frame",title:"ar_far",line:"ar_far_line",unity:"Limited · InsufficientFeatures, the wall's plane past its reach"},
  {id:"close",name:"Too close",words:"its owner",visual:"none",markers:"shown",owner:"spot.back",unity:"StandingSpotRule (safety)"},
  {id:"nowall",name:"Lost the wall",words:"after",after:"lost_fade_s",visual:"none",markers:"hidden after 1 s",icon:"scan",title:"main_hint",line:"main_hint_line",unity:"ArSessionState Lost, no reason known"},
  {id:"reloc",name:"Finding it again",words:"after",after:"again_words_s",visual:"scan",markers:"ghosted",icon:"scan",title:"ar_again",line:"ar_again_line",unity:"Relocalising"},
  {id:"flat",name:"A phone without AR",words:"mark",visual:"flat",markers:"shown",icon:"grid",title:"main_flat",unity:"ARSession None / Unsupported"},
  {id:"camoff",name:"The camera off",words:"now",visual:"flat",markers:"shown",icon:"camera",title:"ar_camoff",line:"ar_camoff_line",action:"ar_camoff_on",unity:"CameraUnavailable, permission revoked"},
  /* round L3g: the camera not on yet (Continue without camera, or refused at its panel): the wall's photo, one quiet mark with Turn on the camera */
  {id:"nocam",name:"No camera yet",words:"mark",visual:"flat",markers:"shown",icon:"camera",title:"ar_nocam",action:"ar_nocam_on",unity:"camera permission not granted: the session never started (FlatWallView)"}];
function arState(id){return AR_STATES.filter(function(s){return s.id===id})[0]||null}
/* the Lab's stand-in for the device: what the session reports (tracking · finding · dark · fast · far · nowall: lost, no reason · reloc · camoff), since when,
   and the last lock */
LAB.ar={dev:"tracking",t0:0,lockAt:-1e9};
var AR_DEVS=["tracking","finding","dark","fast","far","nowall","reloc","camoff"];
/* the state now ("" = tracking, the wall in view): the camera's, the device's, then the pose's */
function arNow(){if(!cameraOn())return"";if(G.gd&&G.gd.camPerm!=="allowed")return"nocam";var d=LAB.ar.dev;if(d==="camoff")return"camoff";if(LAB.noAR)return"flat";if(d!=="tracking")return d;
  if(performance.now()-LAB.ar.lockAt<AR_RULES.lock_ms)return"found";if(ui.ss&&ui.ss.back)return"close";return camAway()?"away":""}
/* seconds in the device's state */
function arFor(){return(performance.now()-LAB.ar.t0)/1000}
/* the wall shows as its flat photo: no AR on this phone, or the camera off */
function arFlat(){var s=arState(arNow());return!!s&&s.visual==="flat"}
/* the wall's content (markers, regions, Wall Life) by the session: shown, ghosted (Relocalising), hidden (Finding; Too far: the wall not
   localised; Lost after its fade) */
function arContent(){var id=arNow();return id==="finding"||id==="far"||id==="nowall"&&arFor()>=AR_RULES.lost_fade_s?"hidden":id==="reloc"?"ghost":"shown"}
/* the device reports a state (the Lab's AR menu, the scenes): a lock after Finding, Lost or Relocalising plays Wall found; the words wait
   for their delay (the screen is drawn again then) */
function arSet(dev){if(AR_DEVS.indexOf(dev)<0)throw new Error("AR state "+dev);var was=LAB.ar.dev,now=performance.now();
  if(dev==="tracking"&&/^(finding|nowall|reloc)$/.test(was))LAB.ar.lockAt=now;LAB.ar.dev=dev;LAB.ar.t0=now;clearTimeout(LAB.ar.tm);
  var s=arState(dev),wait=s&&s.after?AR_RULES[s.after]*1000:dev==="tracking"?AR_RULES.lock_ms:0;if(wait)LAB.ar.tm=setTimeout(arRefresh,wait+40);
  emit("ar.state",dev,was);arRefresh()}
function arRefresh(){if(ui.view==="main")mainPaint();arPaint();if(typeof worldKick==="function")worldKick()}

/* ----- the words: the hint (main.hint's notice; screen/main.js docks it while the chrome shows) ----- */
function arHintHtml(){var id=arNow(),s=arState(id);if(!s||s.words==="none"||s.words==="its owner")return["",""];
  if(s.words==="mark"){if(id==="nocam"&&G.gd&&G.gd.pages)return["",""];return[compHtml("message",{form:"system",tone:"info",icon:s.icon,compact:true,text:TXT(s.title),actions:s.action?[{label:TXT(s.action),attrs:' data-ar="cam"'}]:null}),"mn-flat ar-hint ar-hint--"+id]}
  if(id!=="camoff"&&!D.app.main.hints.tracking)return["",""];if(s.words==="after"&&arFor()<AR_RULES[s.after])return["",""];
  return[compHtml("message",{form:"system",tone:id==="camoff"?"warn":"info",icon:s.icon,text:TXT(s.title),sub:TXT(s.line),hook:"mn-hintp",actions:s.action?[{label:TXT(s.action),attrs:' data-ar="on"'}]:null}),
    "mn-hint ar-hint ar-hint--"+id+" ts-sysdock__item--wide"]}
/* words show over the wall now (Azu steps back, nothing unprompted starts; the mark is not words) */
function arHinting(){var h=ph.querySelector(".ar-hint:not(.mn-flat)");return!!h}

/* ----- the visual layer: the scan frame's corners and the wall's content ----- */
/* the frame's box (px): the middle of the screen between the search and the bar, a wall's shape (a wall fills the camera once found:
   the frame says where to hold it, never where it was) */
function arFrameBox(){var W=ph.offsetWidth,H=ph.offsetHeight,top=H*0.24,bot=H*0.2,w=Math.min(W*0.78,(H-top-bot)*1.7),h=Math.min(w*0.62,H-top-bot);
  return{x:(W-w)/2,y:top+(H-top-bot-h)/2,w:w,h:h}}
/* the frame: a light shade over the camera (Finding, Relocalising: the corners stand out on any wall) and the four corners */
function arFrameHtml(id){var b=arFrameBox(),k=id==="found"?"lock":id==="reloc"?"again":"scan";
  return'<div class="ars-wrap ars-wrap--'+k+'" aria-hidden="true"><i class="ars-dim"></i><div class="ars ars--'+k+'" style="left:'+b.x.toFixed(1)+'px;top:'+b.y.toFixed(1)+'px;width:'+b.w.toFixed(1)+'px;height:'+b.h.toFixed(1)+'px">'+
    ["tl","tr","bl","br"].map(function(c){return'<i class="ars-c ars-c--'+c+'"></i>'}).join("")+'</div></div>'}
/* Lab only: the camera feed's states pictured on the stand-in picture (the device's own feed in the app: nothing to draw) */
var AR_FEED={dark:{filter:"brightness(.22) saturate(.5)"},fast:{filter:"blur(6px)"},far:{scale:".42",bg:"var(--ts-scrim)"}};
function arFeed(){var c=document.getElementById("camera");if(!c)return;var f=ui.view==="main"&&!arFlat()&&AR_FEED[LAB.ar.dev]||{};c.style.filter=f.filter||"";c.style.scale=f.scale||"";c.style.backgroundColor=f.bg||""}
/* the layer and the phone's classes: the content's, the flat wall's, Azu's step back while words show */
function arPaint(){var id=ui.view==="main"?arNow():"",s=arState(id),old=ph.querySelector(".ars-wrap");if(old)old.remove();
  var free=ui.view==="main"&&ui.stop==="closed"&&!ui.tap&&!G.on&&LAB.screen!=="scene",c=ui.view==="main"?arContent():"shown";
  ph.classList.toggle("ar-nowall",c==="hidden");ph.classList.toggle("ar-ghost",c==="ghost");ph.classList.toggle("flatwall",ui.view==="main"&&arFlat());
  arFeed();
  ph.classList.toggle("ar-hinting",free&&arHinting());
  if(s&&free&&(s.visual==="scan"||s.visual==="lock")){var d=document.createElement("div");d.innerHTML=arFrameHtml(id);var w=document.getElementById("world");ph.insertBefore(d.firstChild,w?w.nextSibling:null)}}
on("renderPhone.after",arPaint);on("camPaint.after",function(){if(ui.view==="main"&&arNow()==="reloc")arPaint()});
on("tap.opened",arPaint);on("tap.closed",arPaint);
/* nothing unprompted starts while the AR words show (the pointed-away hint excepted: the visitor is only looking round) */
on("unprompted.busy",function(){var id=arNow();if(id&&id!=="away"&&id!=="flat"&&arHinting())return"the AR session's hint shows ("+arState(id).name+")"});

/* ----- the flat wall: frontal, zoomed out to the whole wall (never under AR_RULES.flat_min of the screen's height: a long wall on a
   phone held upright would be a thin strip), centred while smaller than the screen ----- */
function arFitZoom(){var wl=curWall(),W=ph.offsetWidth,H=ph.offsetHeight,c=Math.max(W/wl.w,H/wl.h);return Math.max(Math.min(W/wl.w,H/wl.h)/c,AR_RULES.flat_min*H/(wl.h*c))}
on("cam.zoomRange",function(){if(ui.view==="main"&&arFlat())return[Math.min(1,arFitZoom()),3.2]});
on("renderPhone.before",function(){if(!arFlat())return;ui.camYaw=ui.camPitch=ui.camRoll=0});
on("camPaint.after",function(){if(ui.view!=="main"||!arFlat())return;var g=camGeom();if(g.dw<=g.W+0.5)ui.camX=0.5;if(g.dh<=g.H+0.5)ui.camY=0.5});

/* Turn on (the camera off): the phone's own permission screen in the app; the Lab: the camera back, the wall found again */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="on"]');if(!b)return;e.stopPropagation();feedback("tap");arSet("reloc")},true);
/* Turn on the camera (round L3g, the camera not on yet): the camera's panel again over the wall (guidance/service.js gdCamAgain) */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="cam"]');if(!b)return;e.stopPropagation();feedback("tap");gdCamAgain("the wall's mark: Turn on the camera")},true);
/* the session starts at the camera's Allow (round L3g): Finding the wall, then the lock (Wall found) once it is localised. The Lab stands
   in for the device: AR_RULES.start_ms of finding (Unity: ARSession enabled after the permission, ArSessionRule.Step from its states) */
function arStartSession(){if(LAB.noAR)return;arSet("finding");clearTimeout(LAB.ar.st);LAB.ar.st=setTimeout(function(){if(LAB.ar.dev==="finding")arSet("tracking")},AR_RULES.start_ms)}

/* ----- Lab only: the Preview strip's AR button (the device's stand-in): each press the next state, Tracking after The camera off ----- */
on("ptool.html",function(h){var s=arState(LAB.ar.dev);return h+'<button type="button" data-pt="arstate" aria-pressed="'+(LAB.ar.dev!=="tracking")+'" title="'+TXH("pbar_tip_arstate")+'">AR · '+esc(s?s.name:"Tracking")+'</button>'});
document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-pt="arstate"]');if(!t)return;e.stopPropagation();e.preventDefault();
  if(ui.view!=="main"&&cameraOn())goScreen("main",{stop:"closed"});arSet(AR_DEVS[(AR_DEVS.indexOf(LAB.ar.dev)+1)%AR_DEVS.length]);renderAll(false)},true);

/* the self-test's signature: the hint for each state (its words and visual), the flat wall's zoom */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.main\.hints/))return;var keep=LAB.ar.dev,t=LAB.ar.t0;
  try{cx.ars=AR_DEVS.map(function(d){LAB.ar.dev=d;LAB.ar.t0=-1e9;return d+":"+arHintHtml().join("")}).join("|")}finally{LAB.ar.dev=keep;LAB.ar.t0=t}});
on("modelSig.sig",function(s,cx){return s+(cx.ars||"")});

/* Ask the guide's console: the AR states by the Preview strip's own AR button, as the developer presses it (round L3f): each state's
   notice (words, a mark, none) and visual (the scan frame, the markers) as AR_STATES says; On tap open: no words over it */
AGSCENES.push({id:"ar_states",where:"wall",label:"AR states · finding the wall, found, too dark, moving fast, too far, lost, finding it again, the camera off, no AR: one hint under the search",
  q:T("nothing: presses the AR button through every state, its words given their time","nada: carrega no botão RA por cada estado, dando tempo às palavras"),
  expect:T("Finding: the corners in the middle, no marker, words after 3 s; Found: the corners open out, no words; Too dark, Moving fast, Too far: one line each; Lost: words after 1 s, the markers gone; Finding it again: the corners, the markers faint; The camera off: the flat wall, its words and Turn on; No AR: the quiet mark; with On tap open no words.","À procura: os cantos ao meio, sem marcadores, palavras após 3 s; Encontrada: os cantos abrem-se, sem palavras; Escuro, Rápido, Longe: uma linha cada; Perdida: palavras após 1 s, sem marcadores; A reencontrar: os cantos, marcadores ténues; Câmara desligada: a parede plana, as palavras e Ligar; Sem RA: a marca discreta; com o On tap aberto, sem palavras."),
  setup:function(){if(G.on)stopTour();if(ui.tap)tapClose(true);LAB.noAR=false;LAB.previewBar=true;goScreen("main",{stop:"closed"});LAB.ar.dev="camoff";arSet("tracking");camTurn(0,0,0);renderAll(false)},
  act:function(){var d={rows:[]},i=0,end=function(r){LAB.noAR=false;arSet("tracking");renderPhone(false);return r},
    look=function(){var h=ph.querySelector(".ar-hint"),tx=h&&h.querySelector(".ts-message__text"),t=tx&&tx.firstChild?tx.firstChild.textContent:"";return{id:arNow(),words:h&&!h.classList.contains("mn-flat")?t:"",mark:!!ph.querySelector(".ar-hint.mn-flat"),frame:(ph.querySelector(".ars")||{className:""}).className.replace("ars ",""),
      content:ph.classList.contains("ar-nowall")?"hidden":ph.classList.contains("ar-ghost")?"ghost":"shown",flat:ph.classList.contains("flatwall")}},
    press=function(){var b=document.querySelector('#ptool [data-pt="arstate"]');if(!b)return false;b.click();return true},
    want={finding:["",".--scan","hidden"],tracking:["",'',"shown"],dark:["ar_dark","","shown"],fast:["ar_fast","","shown"],far:["ar_far","","hidden"],nowall:["main_hint","","hidden"],reloc:["ar_again","--again","ghost"],camoff:["ar_camoff","","shown"]},
    step=function(){var dev=AR_DEVS[(AR_DEVS.indexOf(LAB.ar.dev)+1)%AR_DEVS.length];if(!press())return Promise.resolve(end([false,"no AR button on the Preview strip",d]));
      var s=arState(dev),wait=s&&s.after?AR_RULES[s.after]*1000+300:300,early=null;
      return gsWait(150).then(function(){early=look();return gsWait(wait-150)}).then(function(){var L=look(),w=want[dev];d.rows.push(dev+": "+JSON.stringify(L));
        if(dev!=="tracking"&&LAB.ar.dev!==dev)return end([false,dev+": the button did not set it",d]);
        if(s&&s.words==="after"&&early.words)return end([false,dev+": words before their delay",d]);
        if(dev==="tracking"&&L.words)return end([false,"tracking: words over a found wall",d]);
        if(w[0]&&L.words!==TXT(w[0]))return end([false,dev+": its words are "+JSON.stringify(L.words),d]);
        if(w[1]&&L.frame.indexOf(w[1].replace(".",""))<0)return end([false,dev+": no scan frame ("+L.frame+")",d]);
        if(L.content!==w[2])return end([false,dev+": the markers "+L.content+", want "+w[2],d]);
        if(dev==="camoff"&&(!L.flat||!ph.querySelector('[data-ar="on"]')))return end([false,"the camera off: no flat wall or no Turn on",d]);
        if(++i<AR_DEVS.length)return step();
        LAB.noAR=true;renderPhone(false);var m=look();if(!m.mark||m.words)return end([false,"no AR: no quiet mark",d]);LAB.noAR=false;
        arSet("dark");appTapDemo(0);renderPhone(false);return gsWait(300).then(function(){if(ph.querySelector(".ar-hint:not(.mn-flat)"))return end([false,"words over the open On tap",d]);tapClose(true);
          return end([true,"every state by the AR button: its words or none, its frame, its markers; the flat wall for the camera off and no AR; nothing over On tap",d])})})};
    return step()}});
