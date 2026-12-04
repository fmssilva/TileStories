/* The screen router (Unity: the UI Toolkit screen stack, one UIDocument per screen and a stack of panels over it): every change
   of what the phone shows goes through here. It is the only writer of ui.view (the screen), ui.stop (the card sheet's stop),
   ui.history (the screens to go back to) and ui.overlays (the overlays open, bottom first); check_structure.js counts the writes
   anywhere else (0). Each change emits screenChanged once, through core/ext.js: {kind: "screen" | "stop" | "open" | "close",
   from, to, stop, was, id}.
   - Screens, registered by their module (screenDef): main (the Main AR screen: the wall, its chrome, with the card sheet over it), story, gallery, kpage (a
     block's own page), viewer (the picture viewer), term (a term's page), explore (the points without the camera), and the Lab's
     demo and democard. `over: "main"` draws the page in the main screen's frame (the page's own layers hidden, card/pages.js).
   - The card sheet is the wall screen's base overlay: open while ui.stop is not "closed" (sheetTo moves it). Without the
     camera (cameraOn(), screen/explore.js) the card has no closed stop: closing it goes back to the screen it came from.
   - The app's own screens (merge P4.3): start (Start, screen/start.js), you (You, screen/you.js), album (the album, screen/album.js).
   - Overlays over a screen, in the order they opened (overlayDef): settings (the visitor's Settings), contents (the Contents
     sheet), menu (the guide's ✦ menu), ask (Ask about the view), try (Things to try).
   - back(): the top overlay first, then the sheet, then the screen before; goScreen(id) to a screen already in the history returns
     to it (the screens above it leave the history), so the history never loops.
   - Action views by key (actionDef / doAction): what a tap on a point can open, by On tap's keys (card, tour, ask; P4 and P5
     add model_screen, pano, then_now...). */
var SCREEN={},OVERLAY={},ACTION={},SECTION={};
ui.stop="closed";ui.history=[];ui.overlays=[];
function screenDef(id,spec){SCREEN[id]=spec}
function overlayDef(id,spec){OVERLAY[id]=spec}
/* the app's one action registry (Unity: ActionRegistry, Services.Ui; _6.13 kit's ActionDef), domains register into it: spec {name, run(id,
   why, place, from), scopes (the lists it may be picked in: place (On tap), app (the action bar, the quick icons), guide (a guidance item's
   button); one declaring none fits every list), and for a button that offers it: icon, word (its default look and words), offers(p) (the
   place offers it), stays (On tap stays open), face (it draws its own face, never a line icon: the ✦)}. Every item list (editor/kit.js itemList) picks from it by scope (App › 1.3.1 lists them) */
function actionDef(key,spec){ACTION[key]=spec}
/* the screens' sections (round L2c; Unity: SectionRegistry, Services.Ui): a host screen's parts its author orders in an item list (editor/kit.js
   itemList, registry "section"): onboarding (Choose's questions), settings (its areas), explore (its sections); a domain registers its own.
   spec {name (the Editor's), word (its heading's words, edited at its owner), draw(ctx) the html, offers(ctx) (shown now; none = always),
   rows() (its options, drawn inside its item in the Editor), on (the path of its own On / Off, when it has one), at ([label, path, node,
   foldout]: its On is switched in another element), fixed (never off: why)} */
function sectionDef(host,key,spec){(SECTION[host]=SECTION[host]||{})[key]=spec}
// The sections a list shows now, in its order: on, registered for the host, offered; a fixed section the list lacks still shows, last
// (F12: never dropped; the Editor's list cannot remove it)
function sectionsOf(host,list,ctx){var R=SECTION[host]||{},L=(list||[]).filter(function(it){return it&&R[it.section]});
  Object.keys(R).forEach(function(k){if(R[k].fixed&&!L.some(function(it){return it.section===k}))L=L.concat([{section:k}])});
  return L.filter(function(it){var s=R[it.section];return(it.on!==false||s.fixed)&&(!s.on||getPath(s.on)!==false)&&(!s.offers||s.offers(ctx))}).map(function(it){return it.section})}
// The html of a host's sections, in its list's order
function sectionsHtml(host,list,ctx){var R=SECTION[host]||{};return sectionsOf(host,list,ctx).map(function(k){return R[k].draw(ctx)||""}).join("")}
function screenHtml(){return SCREEN[ui.view].draw()}
function screenChanged(d){emit("screenChanged",d)}
/* go to a screen; o.stop: the card sheet's stop with it (one change); o.reset: a new history (the app's home); o.draw: redraw now */
function goScreen(id,o){o=o||{};if(!SCREEN[id])throw new Error("No screen "+id+" (screenDef)");var from=ui.view,was=ui.stop;
  if(from!==id){var i=ui.history.indexOf(id);if(i>=0)ui.history.length=i;else if(from&&SCREEN[from])ui.history.push(from);ui.view=id}
  if(o.reset)ui.history=[];
  if(o.stop!==undefined&&o.stop!==null)ui.stop=stopFor(o.stop);
  if(from!==id||was!==ui.stop)screenChanged({kind:from!==id?"screen":"stop",from:from,to:id,stop:ui.stop,was:was});
  if(o.draw)renderPhone(false)}
/* the card sheet to a stop (closed, peek, half, full); without the camera, closing the card goes back to where it came from */
/* a landscape's side sheet is open or closed: opening at Peek opens it (round V1); Peek is the Mini once the card is open (round V1b) */
function stopFor(st){return st==="peek"&&devLand()&&ui.stop==="closed"?"half":st}
function sheetTo(st){st=stopFor(st);if(st===ui.stop)return;
  if(st==="closed"&&ui.view==="main"&&!wallPictureOn()){goScreen(ui.history.length?ui.history[ui.history.length-1]:"explore",{stop:"closed"});return}
  var was=ui.stop;ui.stop=st;screenChanged({kind:"stop",from:ui.view,to:ui.view,stop:st,was:was})}
function overlayOn(id){return ui.overlays.indexOf(id)>=0}
function topOverlay(){return ui.overlays.length?ui.overlays[ui.overlays.length-1]:ui.view==="main"&&ui.stop!=="closed"?"sheet":null}
/* overlayOn(id): the overlay is open (the Editor's own isOpen is its foldouts'); an overlay opened or closed; setOverlay returns its state, so a chained assignment keeps its value */
function setOverlay(id,on){on=!!on;if(!OVERLAY[id])throw new Error("No overlay "+id+" (overlayDef)");var i=ui.overlays.indexOf(id);if(on===(i>=0))return on;
  if(on)ui.overlays.push(id);else ui.overlays.splice(i,1);screenChanged({kind:on?"open":"close",id:id,from:ui.view,to:ui.view,stop:ui.stop});return on}
function openOverlay(id){return setOverlay(id,true)}
function closeOverlay(id){return setOverlay(id,false)}
function closeOverlays(){ui.overlays.slice().reverse().forEach(closeOverlay)}
/* the drawing of another screen's frame without a change (a page over the card's frame, a signature drawn off screen): ui.view is
   that screen until the returned function puts it back; no event, no history */
function viewAs(id){if(!SCREEN[id])throw new Error("No screen "+id+" (screenDef)");var keep=ui.view;ui.view=id;return function(){ui.view=keep}}
/* back: the top overlay, else the sheet, else the screen before; returns what it closed or left (null: nothing to go back to) */
function back(){var t=ui.overlays[ui.overlays.length-1];
  if(t){closeOverlay(t);renderPhone(true);return t}
  if(ui.view==="main"&&ui.stop!=="closed"){sheetTo("closed");renderPhone(false);return "sheet"}
  if(!ui.history.length)return null;var from=ui.view,to=ui.history.pop();ui.view=to;screenChanged({kind:"screen",from:from,to:to,stop:ui.stop,was:ui.stop,back:true});renderPhone(false);return from}
/* place: the wall's place the visitor opened it from (On tap, Explore, You), so its card opening counts it found (screen/album.js) */
/* from (the tour action only): a step to start at, {id} (a route's stop resumed at its step: world/wall-route.js, round P10.1) */
function doAction(key,id,why,place,from){var a=ACTION[key];if(!a)throw new Error("No action view "+key+" (actionDef)");return a.run(id,why,place,from)}

overlayDef("settings",{name:"Settings"});
overlayDef("contents",{name:"Contents"});
overlayDef("menu",{name:"The guide's ✦ menu"});
overlayDef("ask",{name:"Ask about the view"});
overlayDef("try",{name:"Things to try"});
overlayDef("howknow",{name:"How we know (a reconstruction's evidence)"});
overlayDef("credits",{name:"Credits (Settings › About)"});
/* On tap's actions this Lab has (W's keys, data/ACTIONS): the card at its opening stop (from Explore, without the camera: Full) */
actionDef("card",{name:"Open the card",icon:"lines",word:"tap_story",scopes:["place","guide"],run:function(id,why,place){if(id&&!pointOpen(id))return false;if(firstAnswer("card.where",id,why,place)===true)return true;
  goScreen("main",{stop:cameraOn()?D.card.cardCfg.openAt:"full"});feedback("open");uiEnterArm("card");renderPhone(false);emit("card.opened",why||"marker",place||null);return true}});
/* the tour's stage (call 106 a, G3): On the wall (world/world-tour.js answers tour.stage with the wall's place it can play on, without
   the camera on the rest view of the wall's photo) starts it in the world, the card closed; else in the card, as before */
actionDef("tour",{name:"Start a tour here",icon:"tour",word:"tap_guide",scopes:["place","guide"],run:function(id,why,place,from){if(id&&!pointOpen(id))return false;if(place)albumFind(place);
  var wp=firstAnswer("tour.stage",place,id);if(wp){emit("tour.toWall",wp);if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderPhone(false);startTour(from);return true}
  if(ui.view!=="main"||ui.stop==="closed")goScreen("main",{stop:cameraOn()?"half":"full"});renderPhone(false);startTour(from);return true}});
/* the guide on a place (On tap's Guide, round M2: Tour and Ask in one): its tour when it has a card, else Ask about the view */
actionDef("guide",{name:"The guide on this place (its tour, else Ask)",icon:"spark",word:"tap_guide",scopes:["place"],run:function(id,why,place,from){return doAction(id?"tour":"ask",id,why,place,from)}});
actionDef("ask",{name:"Ask the guide",icon:"chat",word:"tap_guide",scopes:["place","guide","app"],run:function(id,why){if(ui.view!=="main")goScreen("main",{stop:"closed"});openOverlay("ask");renderPhone(true);emit("view.opened",why||"an action");return true}});
