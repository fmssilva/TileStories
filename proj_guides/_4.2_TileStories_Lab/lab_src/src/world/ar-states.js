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
  {id:"finding",name:"Finding the wall",words:"after",after:"find_words_s",before:"mark",visual:"scan",markers:"hidden",icon:"scan",title:"ar_find",line:"ar_find_line",unity:"Localising"},
  {id:"found",name:"Wall found",words:"none",visual:"lock",markers:"fade in",unity:"the lock (Localising or Relocalising → Tracking)"},
  {id:"away",name:"Pointed away",words:"now",visual:"none",markers:"off the screen",icon:"scan",title:"main_hint",line:"main_hint_line",unity:"Tracking · LookAwayRule Away"},
  {id:"dark",name:"Too dark",words:"now",visual:"none",markers:"shown",icon:"sun",title:"ar_dark",line:"ar_dark_line",unity:"Limited · InsufficientLight"},
  {id:"fast",name:"Moving fast",words:"now",visual:"none",markers:"shown",icon:"wave",title:"ar_fast",line:"ar_fast_line",unity:"Limited · ExcessiveMotion"},
  {id:"far",name:"Too far",words:"now",visual:"none",markers:"hidden",icon:"frame",title:"ar_far",line:"ar_far_line",unity:"Limited · InsufficientFeatures, the wall's plane past its reach"},
  {id:"close",name:"Too close",words:"its owner",visual:"none",markers:"shown",owner:"spot.back",unity:"StandingSpotRule (safety)"},
  {id:"nowall",name:"Lost the wall",words:"after",after:"lost_fade_s",visual:"none",markers:"hidden after 1 s",icon:"scan",title:"main_hint",line:"main_hint_line",unity:"ArSessionState Lost, no reason known"},
  {id:"reloc",name:"Finding it again",words:"after",after:"again_words_s",before:"mark",visual:"scan",markers:"ghosted",icon:"scan",title:"ar_again",line:"ar_again_line",unity:"Relocalising"},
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
function arNow(){if(!cameraOn())return"";if(G.gd&&G.gd.camPerm!=="allowed")return"nocam";var d=LAB.ar.dev;if(d==="camoff")return"camoff";if(LAB.noAR||P.prefs&&P.prefs.arOff)return"flat";if(d!=="tracking")return d;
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
/* round V1e: the AR notices' actions: the trouble states offer the choice (Visit with the wall photo, no AR · Keep AR on; App › 1.3.4 ›
   Top buttons › AR button › Offer the wall's photo), every AR notice a × (it folds into the AR button; the dot keeps the state) */
var AR_PICK=["finding","dark","fast","far","nowall","reloc"];
function arPick(){return D.app.main.arPanel.photo!==false&&!LAB.noAR&&!(P.prefs&&P.prefs.arOff)?[{label:TXT("ar_use_photo"),attrs:' data-ar="photo"'},{label:TXT("ar_keep"),attrs:' data-ar="keep"'}]:null}
function arCloseP(){return{aria:TXT("ar_close"),attrs:' data-ar="x"'}}
function arHintHtml(){var id=arNow(),s=arState(id);if(!s||s.words==="none"||s.words==="its owner")return["",""];
  if(s.words==="mark"){if(id==="nocam"&&G.gd&&G.gd.pages)return["",""];return[compHtml("message",{form:"system",tone:"info",icon:s.icon,compact:true,text:TXT(s.title),actions:s.action?[{label:TXT(s.action),attrs:' data-ar="cam"'}]:null}),"mn-flat ar-hint ar-hint--"+id]}
  /* round V7h0 (the state always in view): before its delay a state with before "mark" shows its title as the quiet one-line mark */
  if(id!=="camoff"&&!D.app.main.hints.tracking)return["",""];if(s.words==="after"&&arFor()<AR_RULES[s.after])return s.before==="mark"?[compHtml("message",{form:"system",tone:"info",icon:s.icon,compact:true,text:TXT(s.title)}),"mn-flat ar-hint ar-hint--"+id+" ar-hint--mark"]:["",""];
  return[compHtml("message",{form:"system",tone:id==="camoff"?"warn":"info",icon:s.icon,text:TXT(s.title),sub:TXT(s.line),hook:"mn-hintp",actions:s.action?[{label:TXT(s.action),attrs:' data-ar="on"'}]:null,pick:AR_PICK.indexOf(id)>=0?arPick():null,close:arCloseP()}),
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
  arFeed();arPanelFit();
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

/* ----- round V1b: the AR button (the wall's top, after the gear: screen/main.js's top buttons) and its panel. The status always in view:
   the dot says the session's state (round V1e: its colour, shape, mark and motion; the icon stays the AR cube); the state's words come out of the button as a panel (it
   zooms from the button's centre) and fold back into it after AR_RULES.fold_s, but Pointed away, Lost and The camera off, which stay until
   the state goes. A tap opens the panel again (also on a good session: "AR is on", with Use the wall's photo), or folds it. The visitor's
   own AR off (Use the wall's photo, P.prefs.arOff) is the flat wall, one feature with A phone without AR; Back to AR starts the session
   again. Unity: ArStateButtonView (IconButtonView with its status), the panel ArStateHintView placed under it, the zoom a USS transition
   on scale and opacity with its transform-origin on the button (Native) ----- */
AR_RULES.fold_s=5;
/* each state's dot status (round V1e: the icon stays the AR cube; the dot alone says the state by its colour, shape, mark and motion:
   components/buttons.js statusDotHtml): ok found, look looking, limited, gone lost, error the camera refused, off */
var AR_DOT={"":"ok",away:"ok",found:"ok",finding:"look",reloc:"look",dark:"limited",fast:"limited",far:"limited",close:"limited",nowall:"gone",flat:"off",camoff:"error",nocam:"off"};
var AR_STAY=["away","nowall","camoff"];
ui.arPop=null;
/* the camera refused at its panel is the error's too (Continue without camera stays off: the visitor's choice) */
function arStatus(){var id=arNow();if(id==="nocam"&&G.gd&&G.gd.camPerm==="denied")return"error";return AR_DOT[id]||AR_DOT[""]}
function arBtnHtml(){var s=arStatus();return compHtml("iconButton",{icon:"ar",status:s,over:true,aria:TXT("ar_btn")+" · "+TXT("ar_st_"+s),state:ui.arPop&&!ui.arPop.fold?"open":"",attrs:' data-ar="btn"'})}
/* the panel's words: opened by a tap, the AR status panel (round V1c; App › 1.3.4 › Top buttons › AR button › Panel on a tap: The state
   only keeps V1b's); else the state's own (the hint, passive, as V1b built them), else the good session's; its actions: Use the wall's
   photo, Back to AR */
function arPanelWords(){var h=arHintHtml(),id=arNow(),own=P.prefs.arOff&&id==="flat";
  if(ui.arPop&&ui.arPop.asked&&D.app.main.arPanel.form!=="state")return[arStatusPanel(),"ar-hint ar-hint--status mn-flat"];
  if(own)return[compHtml("message",{form:"system",tone:"info",icon:"image",text:TXT("main_flat"),actions:[{label:TXT("ar_back_on"),attrs:' data-ar="live"'}],close:arCloseP()}),"ar-hint ar-hint--flat mn-flat"];
  if(h[0])return h;
  if(!ui.arPop||!ui.arPop.asked||arFlat())return h;
  return[compHtml("message",{form:"system",tone:"ok",icon:"ar",text:TXT("ar_ok"),sub:TXT("ar_ok_line"),pick:arPick(),close:arCloseP()}),"ar-hint ar-hint--ok mn-flat"]}
/* the panel now, its entrance or its fold (drawn again at each redraw: the animation's delay keeps its time) */
/* ----- round V1c: the AR status panel ("Estado da RA"), out of the AR button and folded back into it: the state (its dot, one plain
   line) and what to do; the camera (on, or refused: the phone's settings); the tracking; the connection and the wall's packs on the phone
   (services/network.js netNow, P.packs: read, never copied); Use the wall's photo ‖ Back to AR; Find the wall again; Settings › AR. One
   line a row; it scrolls inside the room above the bar. D.app.main.arPanel: its form (status | state), the connection row, Find the wall
   again. Unity: ArStatusPanelView (UI Toolkit: the header, ListRowViews, a ScrollView capped to the room), NetworkService and the
   Addressables' download state read ----- */
D.app.main.arPanel={form:"status",net:true,again:true,photo:true};
/* what to do in each state (its own line; the good session's: tap a place) */
var AR_DO={"":"ar_ok_line",away:"main_hint_line",found:"ar_ok_line",finding:"ar_find_line",reloc:"ar_again_line",dark:"ar_dark_line",fast:"ar_fast_line",far:"ar_far_line",
  close:"ar_do_close",nowall:"main_hint_line",flat:"ar_do_flat",camoff:"ar_camoff_line",nocam:"ar_do_flat"};
/* the tracking's quality by the dot's status */
var AR_Q={ok:"ar_q_good",look:"ar_q_look",limited:"ar_q_limited",gone:"ar_q_lost",off:"ar_q_off",error:"ar_q_off"};
/* the camera now: on, off (not yet: Continue without camera) or refused (at its panel, or turned off mid-visit) */
function arCam(){var id=arNow();return G.gd&&G.gd.camPerm==="denied"||id==="camoff"?"refused":id==="nocam"||!cameraOn()?"off":"on"}
function arStatusPanel(){var id=arNow(),s=arStatus(),M=D.app.main.arPanel,cam=arCam(),n=netNow(),own=P.prefs.arOff&&id==="flat",st=TXT("ar_st_"+s),
    head='<div class="ar-panel__head"><span class="ar-panel__st">'+uiIcon("ar")+statusDotHtml(s)+'</span><span class="ar-panel__words"><small>'+TXH("ar_panel_title")+'</small><b>'+esc(st.charAt(0).toUpperCase()+st.slice(1))+'</b><span>'+TXH(AR_DO[id]||"ar_ok_line")+'</span></span>'+
      compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("ar_close"),attrs:' data-ar="x"',hook:"ar-panel__x"})+'</div>',
    rows=[{lead:{icon:"camera"},title:TXT("ar_row_cam"),trail:cam==="on"?{meta:TXT("ar_cam_on")}:{sw:compHtml("button",{label:TXT(cam==="refused"?"ar_cam_open":"ar_nocam_on"),kind:"text",size:"s",attrs:' data-ar="phoneset"'})}},
      {lead:{icon:"frame"},title:TXT("ar_row_track"),trail:{meta:TXT(AR_Q[s])}}],acts=[];
  if(M.net!==false)rows.push({lead:{icon:"cloud"},title:TXT("ar_row_net"),trail:{meta:TXT(n==="offline"?"ar_net_off":n==="slow"?"ar_net_slow":"ar_net_on")+" · "+TXT(P.packs.full==="done"?"ar_pack_full":"ar_pack_basic")}});
  if(own)acts.push({button:true,lead:{icon:"ar"},title:TXT("ar_back_on"),attrs:' data-ar="live"'});else if(!arFlat()&&!LAB.noAR)acts.push({button:true,lead:{icon:"image"},title:TXT("ar_use_photo"),attrs:' data-ar="photo"'});
  if(M.again!==false&&!arFlat()&&cam==="on")acts.push({button:true,lead:{icon:"again"},title:TXT("ar_find_again"),attrs:' data-ar="again"'});
  if(D.app.settings.wall!==false)acts.push({button:true,lead:{icon:"gear"},title:TXT("ar_settings_link"),trail:{chev:true},attrs:' data-ar="settings"'});
  return'<div class="ar-panel ts-mat-glass ts-mat-glass--raised ts-mat-glass--read" role="dialog" aria-label="'+TXH("ar_panel_title")+'">'+head+compHtml("list",{rows:rows,hook:"ar-panel__rows"})+(acts.length?compHtml("list",{rows:acts,hook:"ar-panel__acts"}):"")+'</div>'}
/* the panel hangs from the AR button (its trailing edge on the button's) and keeps to the room between its top and the bar below it (a
   rail at the side: the screen's foot); a phone held sideways scrolls it */
function arPanelFit(){arPopOrigin();var pn=ph.querySelector(".ar-pop .ar-panel");if(!pn)return;var pop=pn.closest(".ar-pop"),btn=ph.querySelector('[data-ar="btn"]'),m=parseFloat(themeVar("--ts-space-2"))||8;
  if(pop&&btn){pop.style.marginLeft="";var pr=phRect(pop),br=phRect(btn),ml=br.l+br.w-(pr.l+pr.w);if(ml>0)pop.style.marginLeft=Math.round(ml)+"px"}
  var r=phRect(pn),bar=ph.querySelector(".mn-bar .ts-navbar"),bb=bar&&bar.getClientRects().length?phRect(bar):null,b=bb&&bb.w>bb.h?bb.t:ph.offsetHeight-(parseFloat(themeVar("--ts-safe-bottom"))||0);
  pn.style.maxHeight=Math.max(160,Math.floor(b-r.t-m))+"px"}
/* (round V7h0: a state's mark and its notice after the delay are two panels: the notice comes out of the button anew, with its own time) */
/* round V7h1 (the developer, 06 Dec): every AR panel and notice comes out of the AR button and folds back into it by the style's "A panel
   enters" preset (services/fx-library.js, enter_panel: Glass Grow, Balloons Bounce from its anchor) at the button's centre, the fold
   the same preset played in reverse; the button shows open meanwhile (screen/main.js draws the panel first). Unity: the role's DOTween
   on scale and opacity, its pivot the button's centre (worldBound), Rewind on the fold */
function arPopFx(){var m=fxPreset("motion",fxResolve("enter_panel"));return{cls:m&&m.cls?m.cls:"grow",ms:themeMs(m&&m.durationToken||"--ts-duration-slow")||350}}
function arPanelHtml(){var w=arPanelWords(),id=arNow()+(/ar-hint--mark/.test(w[1]||"")?":mark":""),now=performance.now(),P0=ui.arPop;
  if(!w[0]){if(P0&&!P0.asked)ui.arPop=null;if(!P0||!P0.asked)return""}
  if(!P0||P0.id!==id&&!P0.asked){P0=ui.arPop={id:id,t0:now};if(AR_STAY.indexOf(id)<0){clearTimeout(LAB.ar.fold);LAB.ar.fold=setTimeout(arFold,AR_RULES.fold_s*1000)}}
  if(!w[0])return"";var fx=arPopFx(),out=P0.fold?now-P0.fold:-1,dur=fx.ms;if(out>=dur)return"";
  var k=out>=0?"out":"in",t=out>=0?out:now-P0.t0;
  return'<div class="ar-pop ar-pop--'+k+" ts-enter ts-enter--"+fx.cls+" "+w[1].replace("ts-sysdock__item--wide","")+'" role="status" style="animation-delay:-'+Math.round(Math.min(t,dur))+'ms">'+w[0]+'</div>'}
function arFold(){var P0=ui.arPop;if(!P0||P0.fold)return;P0.fold=performance.now();arRefresh();setTimeout(function(){if(ui.arPop===P0){ui.arPop={id:P0.id,t0:P0.t0,fold:P0.fold,gone:true};arRefresh()}},arPopFx().ms+40)}
/* the AR button as an action (screen/main.js's top buttons): its panel opened or folded */
actionDef("arstatus",{name:"The AR status (its panel)",icon:"ar",word:"ar_btn",face:"the AR cube with its status dot (V7b: the icon is its state, never picked)",scopes:["app"],run:function(){arTap();return true}});
/* round V1c: a tap while a state's own words show opens the status panel in their place (with The state's words only: it folds them) */
function arTap(){var P0=ui.arPop;feedback("tap");if(P0&&!P0.fold&&!P0.gone&&(P0.asked||D.app.main.arPanel.form==="state")){arFold();return}clearTimeout(LAB.ar.fold);ui.arPop={id:arNow(),t0:performance.now(),asked:true};
  if(AR_STAY.indexOf(arNow())<0)LAB.ar.fold=setTimeout(arFold,AR_RULES.fold_s*2000);arRefresh()}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="btn"],[data-ar="photo"],[data-ar="live"]');if(!b)return;e.stopPropagation();var k=b.dataset.ar;
  if(k==="btn"){arTap();return}feedback("tap");ui.arPop=null;P.prefs.arOff=k==="photo";emit("profileChanged","prefs");if(k==="live")arStartSession();renderAll(false)},true);
/* round V1c: the status panel's taps: the phone's settings (the Lab: the camera's way back), Find the wall again (the session again:
   Relocalising, then the lock), Settings › AR (Settings opened at its group); a tap outside folds it back into the button */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="phoneset"],[data-ar="again"],[data-ar="settings"]');
  if(!b)return;e.stopPropagation();feedback("tap");var k=b.dataset.ar;ui.arPop=null;
  if(k==="phoneset"){if(arNow()==="camoff")arSet("reloc");else gdCamAgain("the AR panel: the camera");return}
  if(k==="again"){arSet("reloc");clearTimeout(LAB.ar.st);LAB.ar.st=setTimeout(function(){if(LAB.ar.dev==="reloc")arSet("tracking")},AR_RULES.start_ms);return}
  setOverlay("settings",true);renderPhone(true);var v=ph.querySelector(".vset"),g=v&&v.querySelector(".var");if(g){var hd=v.querySelector("[class*='ts-sheet__head']"),vr=v.getBoundingClientRect(),q=vr.height/v.offsetHeight||1;v.scrollTop=Math.max(0,v.scrollTop+(g.getBoundingClientRect().top-vr.top)/q-(hd?hd.offsetHeight:0)-(parseFloat(themeVar("--ts-space-6"))||32));g.classList.remove("pfocus");void g.offsetWidth;g.classList.add("pfocus");setTimeout(function(){g.classList.remove("pfocus")},1800)}},true);
on("ar.state",function(){requestAnimationFrame(arPanelFit)});on("main.drawn",arPanelFit);
/* the pop's origin: the AR button's centre in the pop's own box */
/* (layout offsets, never the drawn rects: a pop caught mid-entrance is scaled) */
function arPopOrigin(){var pop=ph.querySelector(".ar-pop"),btn=ph.querySelector('[data-ar="btn"]');if(!pop||!btn)return;var o=function(e){var x=0,y=0;for(;e;e=e.offsetParent){x+=e.offsetLeft;y+=e.offsetTop}return{x:x,y:y}},a=o(btn),m=o(pop);
  pop.style.setProperty("--ox",Math.round(a.x+btn.offsetWidth/2-m.x)+"px");pop.style.setProperty("--oy",Math.round(a.y+btn.offsetHeight/2-m.y)+"px")}
/* round V1e: Keep AR on and the × fold the notice (or the panel) back into the AR button; it stays folded while the state lasts */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="keep"],[data-ar="x"]');if(!b)return;e.stopPropagation();feedback("tap");arFold()},true);
/* a touch anywhere off the panel and its button folds it (pointerdown: the wall's own taps stop their clicks) */
ph.addEventListener("pointerdown",function(e){var P0=ui.arPop;if(P0&&P0.asked&&!P0.fold&&!P0.gone&&e.target.closest&&!e.target.closest(".ar-pop,[data-ar]"))arFold()},true);
/* Settings › On the wall › AR: the visitor's own (P.prefs.arOff), the panel's Use the wall's photo ‖ Back to AR as a setting; shown while
   the phone has AR and the camera is on */
on("settingsSlot.wall",function(h){if(LAB.noAR||arCam()!=="on")return h;return h+'<div class="var">'+settingsSeg(TXT("settings_ar"),"varsel","vpref","arOff",[["false",TXT("settings_ar_live")],["true",TXT("settings_ar_photo")]],String(!!P.prefs.arOff))+'</div>'});
/* the Editor: the AR button's rows, inside its item on App › 1.3.4 › Top buttons (screen/main.js's list; editor/app-main.js nests them) */
function arBtnRows(){var M="D.app.main.arPanel";
  return row("Panel on a tap",pseg(M+".form",["status","state"],["AR status (every row)","The state's words only"]),"What a tap on the AR button opens. AR status (the default): the panel “AR status”: the state (its dot, one plain line) and what to do, the camera (on, or refused with the phone's settings), the tracking, the connection with the wall's packs, Use the wall's photo or Back to AR, Find the wall again, and Settings › AR; one line a row. The state's words only: the state's notice as it shows by itself (V1b). The panels that come out by themselves on a new state stay the state's words either way.")+
    row("Connection row",pseg(M+".net",["true","false"],["On","Off"]),"The AR status panel's Connection: online, slow or offline, and whether the visit pack is on the phone (read from the network and the packs, never copied).",true)+
    row("Find the wall again",pseg(M+".again",["true","false"],["On","Off"]),"The AR status panel's Find the wall again: the session looks for the wall again (Relocalising), then locks on it. Shown while the camera is on and the wall is live.",true)+
    row("Offer the wall's photo",pseg(M+".photo",["true","false"],["On","Off"]),"The AR notices of a session in trouble (finding the wall, too dark, moving fast, too far, lost, finding it again) and the panel of a good session offer a choice: Visit with the wall photo, no AR (grey, it turns AR off: the flat wall) or Keep AR on (it folds the notice). Off: only the notice's ×; the AR status panel keeps its own row. Every AR notice has its × either way.",true)}
/* each row's demo: the wall, the AR status panel opened by a tap on the AR button */
rowDemos(function(key){if(key==="D.app.main.arPanel.photo")return{wall:true,wait:0,act:function(){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();goScreen("main",{stop:"closed"});P.prefs.arOff=false;ui.arPop=null;arSet("dark");renderPhone(false)},ring:".ar-pop|.mn-tbtns"};
  if(/^D\.app\.main\.arPanel\./.test(key))return{wall:true,wait:0,act:function(){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.tap)tapClose();goScreen("main",{stop:"closed"});LAB.ar.dev="tracking";ui.arPop=null;renderPhone(false);var b=ph.querySelector('[data-ar="btn"]');if(b)b.click()},ring:".ar-pop|.mn-tbtns"}});
on("modelSig.sig",function(h){if(!sigWant(/^@D\.app\.main\.arPanel/))return h;var k=ui.arPop;ui.arPop={id:arNow(),t0:0,asked:true};var x="#arpanel:"+arPanelWords().join("");ui.arPop=k;var dv=LAB.ar.dev,t0=LAB.ar.t0;try{LAB.ar.dev="dark";LAB.ar.t0=-1e9;x+="#dark:"+arHintHtml().join("")}finally{LAB.ar.dev=dv;LAB.ar.t0=t0}return h+x});
/* a new state: its panel comes out of the button (the last one's taken back) */
on("ar.state",function(dev,was){if(ui.arPop&&ui.arPop.asked)return;ui.arPop=null});

/* Turn on (the camera off): the phone's own permission screen in the app; the Lab: the camera back, the wall found again */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="on"]');if(!b)return;e.stopPropagation();feedback("tap");arSet("reloc")},true);
/* Turn on the camera (round L3g, the camera not on yet): the camera's panel again over the wall (guidance/service.js gdCamAgain) */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-ar="cam"]');if(!b)return;e.stopPropagation();feedback("tap");gdCamAgain("the wall's mark: Turn on the camera")},true);
/* the session starts at the camera's Allow (round L3g): Finding the wall, then the lock (Wall found) once it is localised. The Lab stands
   in for the device: AR_RULES.start_ms of finding (Unity: ARSession enabled after the permission, ArSessionRule.Step from its states) */
function arStartSession(){if(LAB.noAR||P.prefs.arOff)return;arSet("finding");clearTimeout(LAB.ar.st);LAB.ar.st=setTimeout(function(){if(LAB.ar.dev==="finding")arSet("tracking")},AR_RULES.start_ms)}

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
