/* Explore: the app's list of what there is to see (merge P4.2, call 14; W's Explore sections on B's rows), and the non-AR path
   (.clinerules/30-ui-content.md: every core feature works without the camera). Its sections, each an option of App › Screens ›
   Explore menu (D.app.explore): Places (every place on the wall, call 55 c, in the wall's order: a tap opens its card, a place not ready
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
function cameraOn(){return!LAB.noCamera}
/* the wall's picture is shown: the camera, or without it the rest view of a tour on the wall (round P9.0, call 106 a: world/world-tour.js
   answers wall.picture; the wall's photo at the place's pose stands in for the live camera) */
function wallPictureOn(){return cameraOn()||firstAnswer("wall.picture")===true}
/* the title, the search field, the sections (each a list of rows: a picture, the name, its eyebrow, a chevron); the wall's places each the
   one place row, in the wall's order, with its ♥ */
function exploreScreen(){var ps=poiList(),B=parseFloat(themeVar("--ts-thumb-size"))||64,E=D.app.explore,rows=function(kind){if(kind==="place"&&LAB.wall==="lisbon")return D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p,i){return placeRow(p,{num:i+1,heart:true,chev:true,attrs:' data-xpplace="'+p.id+'" tabindex="0"'})});
    var out=ps.map(function(p,i){var h=pointOf(p.id).hero||{},nm=L(h.title||p.name);
    return kind==="tour"?{lead:{icon:"tour"},title:nameIn(TXT("explore_tour"),"{0}",nm),line:TXT("explore_tour_line"),trail:{chev:1},attrs:' data-xptour="'+p.id+'" tabindex="0"'}:
      {lead:{crop:teThumb(p.id,B)},title:fmtNum(i+1)+". "+nm,line:L(h.eyebrow||""),trail:{chev:1},attrs:' data-xpopen="'+p.id+'" tabindex="0"'}}).filter(Boolean);
    /* Tours: the wall's routes first (explore.tourRows: world/wall-route.js, "A tour of the wall"), then each place's own tour */
    return kind==="tour"?pipe("explore.tourRows",out):out},
    sec=function(on,word,kind){if(!on)return"";var r=rows(kind);return r.length?'<section class="xp-sec" data-xpsec="'+kind+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+'</b>'+compHtml("list",{rows:r})+'</section>':""};
  return'<div class="xp'+(E.search&&findTyping("explore")&&ui.find.open?" xp--finding":"")+'"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("explore_title")+'</b><small class="'+compCls("type",["caption"])+'">'+TXH("explore_line")+'</small></div>'+
   (cameraOn()?compHtml("iconButton",{icon:"close",aria:TXT("explore_wall"),attrs:' data-xpwall="1" title="'+TXH("explore_wall")+'"'}):"")+'</div>'+
   (E.search?findFieldHtml("explore",TXT("explore_search")):"")+
   '<div class="xp-list">'+sec(E.places,"explore_places","place")+sec(E.tours,"explore_tours","tour")+pipe("explore.secs","")+'</div></div>'}
screenDef("explore",{name:"Explore",draw:exploreScreen});
/* the wall's way in is the action bar's Explore (screen/main.js) */
on("renderPhone.after",function(){ph.classList.toggle("on-explore",ui.view==="explore")});
/* the preview bar's Camera / No camera: without the camera Explore is home; with it, the wall */
on("ptool.html",function(h){return h+'<button type="button" data-pt="camera" aria-pressed="'+LAB.noCamera+'" title="'+TXH("pbar_tip_camera")+'">'+TXH(LAB.noCamera?"pbar_nocamera":"pbar_camera")+'</button>'});
function cameraSet(on){if(G.on)stopTour();LAB.noCamera=!on;closeOverlays();goScreen(on?"main":"explore",{stop:"closed",reset:true});renderPhone(false)}
document.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest('[data-pt="camera"]')){e.stopPropagation();e.preventDefault();cameraSet(LAB.noCamera);return}
  if(!ph.contains(t))return;
  /* a ♥ in a row is My list's (screen/you.js), never the row's */
  if(t.closest("[data-fav]"))return;
  if(t.closest("[data-xpwall]")){e.stopPropagation();goScreen("main",{stop:"closed"});renderPhone(false);return}
  var tr=t.closest("[data-xptour]");if(tr){e.stopPropagation();findReset();doAction("tour",tr.dataset.xptour);return}
  var r=t.closest("[data-xpopen]");if(r){e.stopPropagation();findReset();doAction("card",r.dataset.xpopen,"explore");return}
  var pl=t.closest("[data-xpplace]");if(pl){e.stopPropagation();findReset();var p=byId(D.wall.pois,pl.dataset.xpplace);if(!p)return;if(p.soon||!p.card)soonOpen(p.id);else doAction("card",p.card,"explore",p.id)}},true);
/* the signature: Explore reaches the phone (the self-test's words) */
on("modelSig.before",function(cx){var un=viewAs("explore");cx.explore=exploreScreen();un()});on("modelSig.sig",function(s,cx){return s+cx.explore});
COMP.s9explore=["Screens","Explore"];
