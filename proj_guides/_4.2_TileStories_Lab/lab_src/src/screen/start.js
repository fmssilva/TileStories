/* Start (merge P4.3, call 14's screens line; from the frozen World Lab's 32_design.js startScreen): the app's first screen, every launch
   ("Start the app", Guide › 7.6 Test): the wall's picture under a shade, "Lisbon · before 1755", the app's name, its line, the tiles
   loader and a loading line (App › 1.3 Screens › Start › Loading lines). On a first run it shows its Start button, whose tap hands over to
   the first pages (the guidance's sequence, Hello › Choose › the camera); on a later launch (call 57 a) it is a loading screen with no
   button that hands over to the main screen by itself after its hold (A later launch holds, 1-4 s).
   Over the picture its words are the on-scrim role in every style and mode (W: always dark by rule, _4.1.7 §5).
   Unity: UI/Screen/Onboarding (its first UIDocument), the tiles loader LookKit's TileRow. */
D.app.start={on:true,lines:true,hold:2};
ui.startNext=null;ui.startFirst=true;var startTimer=null;
/* Start shows, then next() runs when it hands over (the launch's next step). first: a first run, its Start button; else a later launch,
   the loading screen with no button that hands over by itself after D.app.start.hold seconds */
function startShow(next,first){ui.startNext=next||null;ui.startFirst=first!==false;clearTimeout(startTimer);closeOverlays();goScreen("start",{stop:"closed",reset:true});renderPhone(false);emit("start.shown",ui.startFirst);
  if(!ui.startFirst)startTimer=setTimeout(function(){if(ui.view==="start")startGo()},D.app.start.hold*1000)}
function startOn(){return D.app.start.on!==false}
function startGo(){clearTimeout(startTimer);var n=ui.startNext;ui.startNext=null;goScreen(cameraOn()?"main":"explore",{stop:"closed",reset:true});renderPhone(false);emit("start.done");if(n)n()}
function startHtml(){var St=D.app.start;
  return'<div class="st"><span class="st-pic" style="background-image:url('+WALLS.lisbon.img()+')"></span><span class="st-shade"></span><div class="st-in">'+
    '<small class="'+compCls("type",["eyebrow"])+'">'+TXH("start_eyebrow")+'</small><b class="st-t '+compCls("type",["display-xl"])+'">'+TXH("start_title")+'</b><p class="st-line">'+TXH("start_line")+'</p>'+
    compHtml("states",{form:"loading",look:"tiles"})+(St.lines?'<p class="st-ld '+compCls("type",["caption"])+'">'+TXH("start_loading")+'</p>':"")+
    (ui.startFirst?'<div class="st-go">'+compHtml("button",{label:TXT("start_go"),kind:"main",size:"l",over:true,width:"full",attrs:' data-start="go"'})+'</div>':"")+'</div></div>'}
screenDef("start",{name:"Start",draw:startHtml});
/* Settings › Help and about › See the welcome again: the first pages again, as on a first run (the camera allowed stays allowed) */
function onbAgain(){P.profile.asked=false;gdLog("event","See the welcome again (Settings): the first pages");gdPagesStart(gdPagesRun())}
on("renderPhone.after",function(){ph.classList.toggle("on-start",ui.view==="start")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-start]");if(!b||ui.view!=="start")return;e.stopPropagation();feedback("tap");startGo()},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.start/))return;var un=viewAs("start"),f=ui.startFirst;try{ui.startFirst=true;cx.start=startHtml();ui.startFirst=false;cx.start+=startHtml()+"hold:"+D.app.start.hold}finally{ui.startFirst=f;un()}});on("modelSig.sig",function(s,cx){return s+(cx.start||"")});
