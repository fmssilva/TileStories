/* Start (merge P4.3, call 14's screens line; from the frozen World Lab's 32_design.js startScreen): the app's first screen, every launch
   ("Start the app", Guide › 7.6 Test): the wall's picture under a shade, "Lisbon · before 1755", the app's name, its line, the tiles
   loader and a loading line (App › 1.3 Screens › Start › Loading lines). Round L3g: a title moment, never a page to read or press (what
   the app waits for at launch is under a second once the engine is up: the wall's data, its fonts and pictures are in the app, the AR
   session starts at the camera's Allow). It holds at least D.app.start.hold seconds and until the launch is ready (the Lab: the fonts and
   the wall's picture decoded; Unity: the first scene, the wall's records, the theme), then hands over by itself: on a first run to the
   consent and the first pages (the picture stays: the next page stands on it), on a later launch to the wall. ui.startT keeps its times.
   The picture stays large and drifts slowly; the words sit on a band at the foot in the mode's own ground (round L2f): Premium a soft ramp
   of the page's ground (light: paper under dark words; dark: the dark ground under light words), Playful two layered hills (the accent
   behind, the panel in front, outlined). A landscape screen puts the words left and the loader and Start right.
   Unity: UI/Screen/Onboarding (its first UIDocument), the tiles loader LookKit's TileRow. */
D.app.start={on:true,lines:true,hold:1.2};
ui.startNext=null;ui.startFirst=true;var startTimer=null;
/* Start shows, then next() runs when it hands over (the launch's next step: a first run's consent and pages, or the wall). It hands over
   by itself once its hold has passed and the launch is ready (whichever is later) */
function startShow(next,first){ui.startNext=next||null;ui.startFirst=first!==false;clearTimeout(startTimer);closeOverlays();goScreen("start",{stop:"closed",reset:true});renderPhone(false);emit("start.shown",ui.startFirst);
  var t0=performance.now(),T=ui.startT={t0:t0,ready:null,held:false,ms:null};startTimer=setTimeout(function(){T.held=true;startMaybe(T)},D.app.start.hold*1000);
  startReady().then(function(){T.ready=Math.round(performance.now()-t0);startMaybe(T)})}
/* the launch is ready (the Lab: the fonts and the wall's picture decoded; Unity: the first scene, the wall's records and the theme loaded) */
function startReady(){var img=new Image(),pic=new Promise(function(r){img.onload=img.onerror=function(){r()};img.src=startPicUrl()}).then(function(){return img.decode?img.decode().catch(function(){}):null});
  return Promise.all([document.fonts&&document.fonts.ready?document.fonts.ready:null,pic])}
function startMaybe(T){if(T!==ui.startT||!T.held||T.ready==null||ui.view!=="start")return;T.ms=Math.round(performance.now()-T.t0);startGo()}
function startOn(){return D.app.start.on!==false}
function startGo(){clearTimeout(startTimer);var n=ui.startNext;ui.startNext=null;var st=ph.querySelector(".st");if(st)entryGhost(st);
  if(typeof gdLog==="function"&&ui.startT&&ui.startT.ms!=null)gdLog("event","Start handed over after "+ui.startT.ms+" ms (ready at "+ui.startT.ready+" ms, its hold "+D.app.start.hold+" s)");
  goScreen(cameraOn()?"main":"explore",{stop:"closed",reset:true});renderPhone(false);emit("start.done");if(n)n()}
/* the wall's picture Start and the first pages stand on (one picture across the entry) */
function startPicUrl(){var w=WALLS.lisbon;return(w.tileImg||w.img).call(w)}
/* round L3g: the language chip at the top of every entry page (the consent, the look, the visit, Azu's welcome): one tap, the app's
   language at once (the visitor's Settings › Language). Unity: EntryPageView's top strip, a two-button group */
function entryLangHtml(){var ls=langCodes();if(ls.length<2)return"";return'<div class="gdpg-lang ent-lang">'+compHtml("segmented",{items:ls.map(function(l){return l.toUpperCase()}),cur:ls.indexOf(langNow().lang),label:TXT("gd_pg_lang"),attrs:ls.map(function(l){return' data-entlang="'+l+'"'})})+'</div>'}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-entlang]");if(!b)return;e.stopPropagation();var l=b.dataset.entlang;if(langNow().lang===l)return;feedback("tap");setProfile("lang",l,"settings");
  if(typeof gdLog==="function")gdLog("event","the language: "+l.toUpperCase()+" (the entry's chip)");renderAll(true);emit("entry.lang",l)},true);
/* one journey (round L3g): the screen that leaves stays a moment over the next and fades (its picture is the next one's: only its words
   go). tween: the old view's opacity, then it is removed (Unity: the leaving VisualElement kept on top, its opacity transition; Native);
   cut under Reduce Motion */
function entryGhost(el){if(motionOf("transition")!=="play"||!el||!el.cloneNode)return;var g=el.cloneNode(true);g.classList.add("ent-ghost");g.removeAttribute("role");g.removeAttribute("aria-modal");g.setAttribute("aria-hidden","true");
  g.querySelectorAll("[id]").forEach(function(x){x.removeAttribute("id")});ph.appendChild(g);var a=g.animate?g.animate([{opacity:1},{opacity:0}],{duration:motionMs("slow"),easing:motionEase("out"),fill:"forwards"}):null;setTimeout(function(){g.remove()},motionMs("slow")+40)}
/* the entry's backdrop (round L2f): every entry page (the first pages, the consent, Who's exploring) stands on the wall's picture, drifting
   slowly, under a veil of the page's ground: clear at the top, the ground at 90 % from the band down (the words' 4.5:1 kept). Playful's
   Hello and camera page: two hills instead of the veil. Unity: one EntryBackdrop element (an Image, a ramp sprite, two hill sprites) */
function entryBgHtml(){return'<span class="ent-pic" style="background-image:url('+startPicUrl()+')"></span><span class="ent-hill ent-hill--back ts-hill ts-hill--back"></span><span class="ent-hill ent-hill--front ts-hill ts-hill--front"></span><span class="ent-veil"></span>'}
function startHtml(){var St=D.app.start;
  return'<div class="st"><span class="st-pic" style="background-image:url('+startPicUrl()+')"></span><div class="st-in"><span class="st-hill st-hill--back ts-hill ts-hill--back"></span><span class="st-hill st-hill--front ts-hill ts-hill--front"></span><div class="st-col">'+
    '<div class="st-words"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("start_eyebrow")+'</small><b class="st-t '+compCls("type",["display-xl"])+'">'+TXH("start_title")+'</b><p class="st-line">'+TXH("start_line")+'</p></div>'+
    '<div class="st-act"><div class="st-load">'+compHtml("states",{form:"loading",look:"tiles"})+(St.lines?'<p class="st-ld '+compCls("type",["caption"])+'">'+TXH("start_loading")+'</p>':"")+'</div></div></div></div></div>'}
screenDef("start",{name:"Start",draw:startHtml});
/* Settings › Help and about › See the welcome again: the first pages again, as on a first run (the camera allowed stays allowed) */
function onbAgain(){P.profile.asked=false;gdLog("event","See the welcome again (Settings): the first pages");gdPagesStart(gdPagesRun())}
on("renderPhone.after",function(){ph.classList.toggle("on-start",ui.view==="start")});
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.start/))return;var un=viewAs("start"),f=ui.startFirst;try{ui.startFirst=true;cx.start=startHtml();ui.startFirst=false;cx.start+=startHtml()+"hold:"+D.app.start.hold}finally{ui.startFirst=f;un()}});on("modelSig.sig",function(s,cx){return s+(cx.start||"")});
