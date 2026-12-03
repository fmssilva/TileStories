/* Explore: the app's list of what there is to see (merge P4.2, call 14; W's Explore sections on B's rows), and the non-AR path
   (.clinerules/30-ui-content.md: every core feature works without the camera). Its sections, each an option of App › Screens ›
   Explore menu (D.app.explore), in the merged order (round P10.7e, study _4.6 S11: My list with Go, then the places by section, then
   Tours, then Games; the same field, rows and chips as Main AR's search, and the filter sheet, world/find.js): Places (every place on the wall, call 55 c, grouped by the wall's sections: a tap opens its card, a place not ready
   carries its Coming soon badge and opens its Coming soon state; on a Lab wall its points with a card) and Tours (the wall's routes
   first, round P10.0: "A tour of the wall", world/wall-route.js; then each place's guided tour, a tap opens its card with the tour playing); Games and Moments come with what they open (Experiences, P4.3), and a wall-only feature (Ask about the view) is hidden without the camera. Each place is
   the one place row (world/places.js placeRow, round P10.7b) with its ♥ of My list. The search field is search's own (world/find.js,
   round P10.7b: the same field, rows and keys as Main AR's): while the visitor types its suggestions take the sections' place; with the
   camera, the Ask row hands a question to Ask about the view. It is reached from the action bar (screen/main.js) and, without the camera,
   it is the app's home.
   The camera: cameraOn() is the phone's camera, on and allowed (Unity: the AR session's availability and the camera permission);
   the preview bar's Camera / No camera switch (LAB.noCamera, Lab-only) stands in for a phone without it. Without the camera the
   wall is never drawn, the card opens at Full and closing it goes back to Explore (screen/router.js's sheetTo). */
LAB.noCamera=false;
D.app.explore={places:true,tours:true,search:true};
/* its sections' order (round L2c, App › 1.3.6 › Explore › Sections): an item list over the screens' section registry (host explore), one
   order per Audience (a declared field: Fun plays first, its games and moments before the tours); the switches (Places, Tours, Stories)
   are each section's own, shared. Unity: ExploreConfig.sections, a ProfileValues cell per audience, SectionRegistry */
var XP_ORDER={expert:["mine","place","stories","tour","games","moments"],fun:["mine","place","stories","games","moments","tour"]};
scopeDeclare("D.app.explore.sections",["audience"]);
D.app.explore.sections=scopeFull("D.app.explore.sections",function(c){return(XP_ORDER[c.audience]||XP_ORDER.expert).map(function(k){return{section:k}})});
/* Explore as actions (the action bar's items): the list, and the list at its tours */
actionDef("explore",{name:"Open Explore",icon:"list",word:"explore_open",scopes:["app"],run:function(){goScreen("explore");renderPhone(false);return true}});
actionDef("tours",{name:"Explore's tours",icon:"tour",word:"main_bar_tours",scopes:["app"],run:function(){goScreen("explore");renderPhone(false);return true}});
/* the camera: the Lab's stand-in (LAB.noCamera), a phone without AR that opens Explore, or the camera not on (round L3g: refused, or
   Continue without camera) while App › 1.3.4 › Without the camera says Explore; by default the wall's photo stands in (the flat wall) */
function camWithout(){return!!(G.gd&&(G.gd.camPerm==="denied"||G.gd.camLater))}
function cameraOn(){return!LAB.noCamera&&!(LAB.noAR&&D.app.main.noAR==="explore")&&!(camWithout()&&D.app.main.noCam==="explore")}
/* a phone without AR (the developer's idea, 2026-12-01: the no-network design serves phones without AR support too, an accessibility
   path): the wall is its flat tiled copy, panned and zoomed by a finger, with every marker, card, tour and story (all on the phone, as
   offline); App › 1.3 › Main AR screen › A phone without AR: The flat wall (the default) or Explore (as with no camera). LAB.noAR is the
   preview bar's No AR stand-in (Unity: ARSession.state Unsupported, the M1 Panorama Dev Wall's flat view as the visitor's wall) */
LAB.noAR=false;
function arOn(){return cameraOn()&&!LAB.noAR&&!(G.gd&&G.gd.camPerm!=="allowed")}
/* the wall's picture is shown: the camera, or without it the rest view of a tour on the wall (round P9.0, call 106 a: world/world-tour.js
   answers wall.picture; the wall's photo at the place's pose stands in for the live camera) */
function wallPictureOn(){return cameraOn()||firstAnswer("wall.picture")===true}
/* the title, the search field with its microphone and Filters, the chips, then the sections in the merged order (round P10.7e, study _4.6
   S11, §5.2): My list (its places in the route's order, Go), the places by section (the wall's sections left to right, each place the one
   place row with its ♥, through the filter: world/find.js findCatOk, the one facetFilter), the Tours, then the Games (explore.secs); round
   80 % Stories: the Stories (world/story-shelf.js) after the places (explore.afterPlaces) or last (explore.secs), by App › 1.3 › Explore
   menu › Stories › Where it sits */
/* one section's frame and a list of rows (every section of Explore draws in them) */
function xpSec(on,word,kind,body){if(!on||!body)return"";return'<section class="xp-sec" data-xpsec="'+kind+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+'</b>'+body+'</section>'}
function xpList(rows){return rows.length?compHtml("list",{rows:rows}):""}
/* My list (on the authored wall): its places in the route's order, Go (the planner's order, Azu leads; without the camera on the rest view) */
sectionDef("explore","mine",{name:"My list",line:"the visitor's places, with Go (shown when the list has one)",draw:function(){var E=D.app.explore,sec=xpSec,list=xpList;
  if(!(LAB.wall==="lisbon"&&E.places&&typeof minePlan==="function"))return"";var mo=minePlan().order.filter(function(id){return!!placeById(id)});
  return mo.length?sec(true,"you_saved_t","mine",list(mo.map(function(id){return placeRow(placeById(id),{heart:true,chev:true,attrs:' data-xpplace="'+id+'" tabindex="0"'})}))+
      compHtml("button",{label:TXT("mine_go"),icon:"route",kind:"main",width:"full",attrs:' data-xpgo="1"'})):""}});
/* the places by section: every place shown to this visitor and let through by the filter, under its section's name */
sectionDef("explore","place",{name:"Places",line:"every place, by the wall's sections; a tap opens its card",on:"D.app.explore.places",draw:function(){var ps=poiList(),B=parseFloat(themeVar("--ts-thumb-size"))||64,E=D.app.explore,lis=LAB.wall==="lisbon",sec=xpSec,list=xpList;
  var places="";if(E.places&&lis){var shown=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}),idx={};shown.forEach(function(p,i){idx[p.id]=i});
    var ok=shown.filter(function(p){return findCatOk(p)}),zs=wallSections(),body=zs.map(function(z){var inz=ok.filter(function(p){return findSecOf(p)===z.id}).sort(function(a,b){return a.pos.x-b.pos.x});
        return inz.length?'<div class="xp-zone" data-xpzone="'+esc(z.id)+'"><small class="xp-zone__t '+compCls("type",["caption"])+'">'+esc(L(z.z.name))+'</small>'+list(inz.map(function(p){return placeRow(p,{num:idx[p.id]+1,heart:true,chev:true,attrs:' data-xpplace="'+p.id+'" tabindex="0"'})}))+'</div>':""}).join("");
    places=sec(true,"explore_places","place",body||findAzu("find_none_filter",TXT("find_none_filter")))}
  else if(E.places)places=sec(true,"explore_places","place",list(ps.map(function(p,i){var h=pointOf(p.id).hero||{};return{lead:{crop:teThumb(p.id,B)},title:fmtNum(i+1)+". "+L(h.title||p.name),line:L(h.eyebrow||""),trail:{chev:1},attrs:' data-xpopen="'+p.id+'" tabindex="0"'}})));
  return places}});
/* Tours: the wall's routes first (explore.tourRows: world/wall-route.js, "A tour of the wall"), then each place's own tour */
sectionDef("explore","tour",{name:"Tours",line:"the wall's routes, then each place's guided tour",on:"D.app.explore.tours",draw:function(){var ps=poiList();
  return xpSec(true,"explore_tours","tour",xpList(pipe("explore.tourRows",ps.map(function(p){var h=pointOf(p.id).hero||{},nm=L(h.title||p.name);
    return{lead:{icon:"tour"},title:nameIn(TXT("explore_tour"),"{0}",nm),line:TXT("explore_tour_line"),trail:{chev:1},attrs:' data-xptour="'+p.id+'" tabindex="0"'}}))))}});
/* the title, the search field with its microphone and Filters, the chips, then the sections in the order of the visitor's audience */
/* the camera was refused (round L3d, kit finding F15): Explore is the home, and its first row offers the camera again, at every launch
   until it is allowed: the camera's page (its demo), then the phone's request. Unity: ExploreView's first row while the permission is denied */
function exploreCamRefused(){return camWithout()}
function exploreCamRow(){if(!exploreCamRefused())return"";
  return'<div class="xp-cam">'+compHtml("list",{rows:[{lead:{icon:"camera"},title:TXT("explore_cam"),line:TXT("explore_cam_line"),trail:{chev:1},button:true,attrs:' data-xpcam="1"'}]})+'</div>'}
function exploreCamOn(){return gdCamAgain("Explore: Turn on the camera")}
function exploreScreen(){var E=D.app.explore,lis=LAB.wall==="lisbon";
  return'<div class="xp'+(E.search&&findTyping("explore")&&ui.find.open?" xp--finding":"")+'"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("explore_title")+'</b><small class="'+compCls("type",["caption"])+'">'+TXH("explore_line")+'</small></div>'+
   (cameraOn()?compHtml("iconButton",{icon:"close",aria:TXT("explore_wall"),attrs:' data-xpwall="1" title="'+TXH("explore_wall")+'"'}):"")+'</div>'+
   exploreCamRow()+(E.search?findFieldHtml("explore",TXT("explore_search"),findFieldTools("explore")):"")+(lis&&E.places?'<div class="xp-chips">'+findChipsHtml("explore")+'</div>':"")+
   '<div class="xp-list">'+sectionsHtml("explore",pv("D.app.explore.sections"),{})+'</div></div>'}
/* the self-test's signature: Explore as drawn for the bar's options (its sections, in the audience's order) */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.explore\./))return;cx.xp=sectionsOf("explore",pv("D.app.explore.sections"),{}).join()});
on("modelSig.sig",function(s,cx){return s+(cx.xp||"")});
screenDef("explore",{name:"Explore",draw:exploreScreen});
/* the wall's way in is the action bar's Explore (screen/main.js) */
on("renderPhone.after",function(){ph.classList.toggle("on-explore",ui.view==="explore")});
/* the preview bar's Camera / No camera: without the camera Explore is home; with it, the wall */
on("ptool.html",function(h){return h+'<button type="button" data-pt="camera" aria-pressed="'+LAB.noCamera+'" title="'+TXH("pbar_tip_camera")+'">'+TXH(LAB.noCamera?"pbar_nocamera":"pbar_camera")+'</button>'});
on("ptool.html",function(h){return h+'<button type="button" data-pt="noar" aria-pressed="'+LAB.noAR+'" title="'+TXH("pbar_tip_noar")+'">'+TXH(LAB.noAR?"pbar_noar":"pbar_ar")+'</button>'});
document.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest('[data-pt="noar"]');if(!t)return;e.stopPropagation();e.preventDefault();
  if(G.on)stopTour();LAB.noAR=!LAB.noAR;closeOverlays();goScreen(cameraOn()?"main":"explore",{stop:"closed",reset:true});renderPhone(false)},true);
function cameraSet(on){if(G.on)stopTour();LAB.noCamera=!on;closeOverlays();goScreen(on?"main":"explore",{stop:"closed",reset:true});renderPhone(false)}
document.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest('[data-pt="camera"]')){e.stopPropagation();e.preventDefault();cameraSet(LAB.noCamera);return}
  if(!ph.contains(t))return;
  /* a ♥ in a row is My list's (screen/you.js), never the row's */
  if(t.closest("[data-fav]"))return;
  if(t.closest("[data-xpcam]")){e.stopPropagation();feedback("tap");exploreCamOn();return}
  if(t.closest("[data-xpwall]")){e.stopPropagation();goScreen("main",{stop:"closed"});renderPhone(false);return}
  if(t.closest("[data-xpgo]")){e.stopPropagation();findReset();feedback("tap");mineGoList();return}
  var tr=t.closest("[data-xptour]");if(tr){e.stopPropagation();findReset();doAction("tour",tr.dataset.xptour);return}
  var r=t.closest("[data-xpopen]");if(r){e.stopPropagation();findReset();doAction("card",r.dataset.xpopen,"explore");return}
  var pl=t.closest("[data-xpplace]");if(pl){e.stopPropagation();findReset();var p=byId(D.wall.pois,pl.dataset.xpplace);if(!p)return;if(p.soon||!p.card)soonOpen(p.id);else doAction("card",p.card,"explore",p.id)}},true);
/* the signature: Explore reaches the phone (the self-test's words) */
on("modelSig.before",function(cx){var un=viewAs("explore");cx.explore=exploreScreen();un()});on("modelSig.sig",function(s,cx){return s+cx.explore});
COMP.s9explore=["Screens","Explore"];
