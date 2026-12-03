/* Start (merge P4.3, call 14's screens line; from the frozen World Lab's 32_design.js startScreen): the app's first screen, every launch
   ("Start the app", Guide › 7.6 Test): the wall's picture under a shade, "Lisbon · before 1755", the app's name, its line, the tiles
   loader and a loading line (App › 1.3 Screens › Start › Loading lines). On a first run it shows its Start button, whose tap hands over to
   the first pages (the guidance's sequence, Hello › Choose › the camera); on a later launch (call 57 a) it is a loading screen with no
   button that hands over to the main screen by itself after its hold (A later launch holds, 1-4 s).
   The picture stays large and drifts slowly; the words sit on a band at the foot in the mode's own ground (round L2f): Premium a soft ramp
   of the page's ground (light: paper under dark words; dark: the dark ground under light words), Playful two layered hills (the accent
   behind, the panel in front, outlined). A landscape screen puts the words left and the loader and Start right.
   Unity: UI/Screen/Onboarding (its first UIDocument), the tiles loader LookKit's TileRow. */
D.app.start={on:true,lines:true,hold:2};
ui.startNext=null;ui.startFirst=true;var startTimer=null;
/* Start shows, then next() runs when it hands over (the launch's next step). first: a first run, its Start button; else a later launch,
   the loading screen with no button that hands over by itself after D.app.start.hold seconds */
function startShow(next,first){ui.startNext=next||null;ui.startFirst=first!==false;clearTimeout(startTimer);closeOverlays();goScreen("start",{stop:"closed",reset:true});renderPhone(false);emit("start.shown",ui.startFirst);
  if(!ui.startFirst)startTimer=setTimeout(function(){if(ui.view==="start")startGo()},D.app.start.hold*1000)}
function startOn(){return D.app.start.on!==false}
function startGo(){clearTimeout(startTimer);var n=ui.startNext;ui.startNext=null;goScreen(cameraOn()?"main":"explore",{stop:"closed",reset:true});renderPhone(false);emit("start.done");if(n)n()}
/* the wall's picture Start and the first pages stand on (one picture across the entry) */
function startPicUrl(){return WALLS.lisbon.img()}
/* the entry's backdrop (round L2f): every entry page (the first pages, the consent, Who's exploring) stands on the wall's picture, drifting
   slowly, under a veil of the page's ground: clear at the top, the ground at 90 % from the band down (the words' 4.5:1 kept). Playful's
   Hello and camera page: two hills instead of the veil. Unity: one EntryBackdrop element (an Image, a ramp sprite, two hill sprites) */
function entryBgHtml(){return'<span class="ent-pic" style="background-image:url('+startPicUrl()+')"></span><span class="ent-hill ent-hill--back"></span><span class="ent-hill ent-hill--front"></span><span class="ent-veil"></span>'}
function startHtml(){var St=D.app.start;
  return'<div class="st"><span class="st-pic" style="background-image:url('+startPicUrl()+')"></span><div class="st-in"><span class="st-hill st-hill--back"></span><span class="st-hill st-hill--front"></span><div class="st-col">'+
    '<div class="st-words"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("start_eyebrow")+'</small><b class="st-t '+compCls("type",["display-xl"])+'">'+TXH("start_title")+'</b><p class="st-line">'+TXH("start_line")+'</p></div>'+
    '<div class="st-act"><div class="st-load">'+compHtml("states",{form:"loading",look:"tiles"})+(St.lines?'<p class="st-ld '+compCls("type",["caption"])+'">'+TXH("start_loading")+'</p>':"")+'</div>'+
    (ui.startFirst?'<div class="st-go">'+compHtml("button",{label:TXT("start_go"),kind:"main",size:"l",width:"full",attrs:' data-start="go"'})+'</div>':"")+'</div></div></div></div>'}
screenDef("start",{name:"Start",draw:startHtml});
/* Settings › Help and about › See the welcome again: the first pages again, as on a first run (the camera allowed stays allowed) */
function onbAgain(){P.profile.asked=false;gdLog("event","See the welcome again (Settings): the first pages");gdPagesStart(gdPagesRun())}
on("renderPhone.after",function(){ph.classList.toggle("on-start",ui.view==="start")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-start]");if(!b||ui.view!=="start")return;e.stopPropagation();feedback("tap");startGo()},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.start/))return;var un=viewAs("start"),f=ui.startFirst;try{ui.startFirst=true;cx.start=startHtml();ui.startFirst=false;cx.start+=startHtml()+"hold:"+D.app.start.hold}finally{ui.startFirst=f;un()}});on("modelSig.sig",function(s,cx){return s+(cx.start||"")});
