/* Explore: the app's list of what there is to see (merge P4.2, call 14; W's Explore sections on B's rows), and the non-AR path
   (.clinerules/30-ui-content.md: every core feature works without the camera). Its sections, each an option of App › Screens ›
   Explore menu (D.app.explore): Places (every place on the wall, call 55 c, in the wall's order: a tap opens its card, a place not ready
   carries its Coming soon badge and opens its Coming soon state; on a Lab wall its points with a card) and Tours (the wall's routes
   first, round P10.0: "A tour of the wall", world/wall-route.js; then each place's guided tour, a tap opens its card with the tour playing); Games and Moments come with what they open (Experiences, P4.3), and a wall-only feature (Ask about the view) is hidden without the camera. One search field filters the places and tours;
   with the camera, a question no place answers goes to Ask about the view. It is reached from the action bar (screen/main.js) and,
   without the camera, it is the app's home.
   The camera: cameraOn() is the phone's camera, on and allowed (Unity: the AR session's availability and the camera permission);
   the preview bar's Camera / No camera switch (LAB.noCamera, Lab-only) stands in for a phone without it. Without the camera the
   wall is never drawn, the card opens at Full and closing it goes back to Explore (screen/router.js's sheetTo). */
LAB.noCamera=false;
D.app.explore={places:true,tours:true,search:true};
ui.xpQ="";
function cameraOn(){return!LAB.noCamera}
/* the wall's picture is shown: the camera, or without it the rest view of a tour on the wall (round P9.0, call 106 a: world/world-tour.js
   answers wall.picture; the wall's photo at the place's pose stands in for the live camera) */
function wallPictureOn(){return cameraOn()||firstAnswer("wall.picture")===true}
/* the rows of a section that match the search's words */
function xpMatch(name){var q=ui.xpQ.trim().toLowerCase();return!q||name.toLowerCase().indexOf(q)>=0}
/* the title, the search field, the sections (each a list of rows: a picture, the name, its eyebrow, a chevron) */
/* the wall's places, each a row: its picture, its name, its category, Coming soon's badge when it is not ready */
function xpPlaceRows(){return D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p,i){var nm=L(p.name);if(!xpMatch(nm))return null;
  return{lead:{crop:tapPicture(p)},title:fmtNum(i+1)+". "+nm,line:L(wallCat(p).name),lineIcon:wallCat(p).symbol,trail:{badge:p.soon?compHtml("badge",{text:TXT("tap_soon")}):"",chev:1},attrs:' data-xpplace="'+p.id+'" tabindex="0"'}}).filter(Boolean)}
function exploreScreen(){var ps=poiList(),B=parseFloat(themeVar("--ts-thumb-size"))||64,E=D.app.explore,rows=function(kind){if(kind==="place"&&LAB.wall==="lisbon")return xpPlaceRows();var out=ps.map(function(p,i){var h=pointOf(p.id).hero||{},nm=L(h.title||p.name);if(!xpMatch(nm))return null;
    return kind==="tour"?{lead:{icon:"tour"},title:nameIn(TXT("explore_tour"),"{0}",nm),line:TXT("explore_tour_line"),trail:{chev:1},attrs:' data-xptour="'+p.id+'" tabindex="0"'}:
      {lead:{crop:teThumb(p.id,B)},title:fmtNum(i+1)+". "+nm,line:L(h.eyebrow||""),trail:{chev:1},attrs:' data-xpopen="'+p.id+'" tabindex="0"'}}).filter(Boolean);
    /* Tours: the wall's routes first (explore.tourRows: world/wall-route.js, "A tour of the wall"), then each place's own tour */
    return kind==="tour"?pipe("explore.tourRows",out,xpMatch):out},
    sec=function(on,word,kind){if(!on)return"";var r=rows(kind);return r.length?'<section class="xp-sec" data-xpsec="'+kind+'"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(word)+'</b>'+compHtml("list",{rows:r})+'</section>':""},
    q=ui.xpQ.trim(),ask=q&&cameraOn()?'<section class="xp-sec" data-xpsec="ask">'+compHtml("list",{rows:[{lead:{icon:"spark"},title:nameIn(TXT("main_ask_q"),"{0}",q),line:TXT("main_ask_line"),attrs:' data-xpask="1" tabindex="0"'}]})+'</section>':"";
  return'<div class="xp"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("explore_title")+'</b><small class="'+compCls("type",["caption"])+'">'+TXH("explore_line")+'</small></div>'+
   (cameraOn()?compHtml("iconButton",{icon:"close",aria:TXT("explore_wall"),attrs:' data-xpwall="1" title="'+TXH("explore_wall")+'"'}):"")+'</div>'+
   (E.search?compHtml("panel",{kind:"glass",bare:true,hook:"xp-search",html:uiIcon("search")+'<input data-visitor class="xp-q" type="search" autocomplete="off" aria-label="'+TXH("explore_search")+'" placeholder="'+TXH("explore_search")+'" value="'+esc(ui.xpQ)+'">'}):"")+
   '<div class="xp-list">'+sec(E.places,"explore_places","place")+sec(E.tours,"explore_tours","tour")+pipe("explore.secs","",xpMatch)+ask+'</div></div>'}
screenDef("explore",{name:"Explore",draw:exploreScreen});
/* the wall's way in is the action bar's Explore (screen/main.js) */
on("renderPhone.after",function(){ph.classList.toggle("on-explore",ui.view==="explore")});
/* the preview bar's Camera / No camera: without the camera Explore is home; with it, the wall */
on("ptool.html",function(h){return h+'<button type="button" data-pt="camera" aria-pressed="'+LAB.noCamera+'" title="'+TXH("pbar_tip_camera")+'">'+TXH(LAB.noCamera?"pbar_nocamera":"pbar_camera")+'</button>'});
function cameraSet(on){if(G.on)stopTour();LAB.noCamera=!on;closeOverlays();goScreen(on?"main":"explore",{stop:"closed",reset:true});renderPhone(false)}
document.addEventListener("click",function(e){var t=e.target;if(!t.closest)return;
  if(t.closest('[data-pt="camera"]')){e.stopPropagation();e.preventDefault();cameraSet(LAB.noCamera);return}
  if(!ph.contains(t))return;
  if(t.closest("[data-xpwall]")){e.stopPropagation();goScreen("main",{stop:"closed"});renderPhone(false);return}
  if(t.closest("[data-xpask]")){e.stopPropagation();var q=ui.xpQ.trim();ui.xpQ="";goScreen("main",{stop:"closed"});renderPhone(false);camAsk(q);return}
  var tr=t.closest("[data-xptour]");if(tr){e.stopPropagation();ui.xpQ="";doAction("tour",tr.dataset.xptour);return}
  var r=t.closest("[data-xpopen]");if(r){e.stopPropagation();ui.xpQ="";doAction("card",r.dataset.xpopen,"explore");return}
  var pl=t.closest("[data-xpplace]");if(pl){e.stopPropagation();ui.xpQ="";var p=byId(D.wall.pois,pl.dataset.xpplace);if(!p)return;if(p.soon||!p.card)soonOpen(p.id);else doAction("card",p.card,"explore",p.id)}},true);
/* the search field filters the sections as the visitor types (the field keeps its focus: only the list is drawn again) */
ph.addEventListener("input",function(e){var t=e.target;if(!t.classList||!t.classList.contains("xp-q"))return;ui.xpQ=t.value;var d=document.createElement("div");d.innerHTML=exploreScreen();var nl=d.querySelector(".xp-list"),ol=ph.querySelector(".xp .xp-list");if(nl&&ol)ol.innerHTML=nl.innerHTML},true);
/* the signature: Explore reaches the phone (the self-test's words) */
on("modelSig.before",function(cx){var un=viewAs("explore");cx.explore=exploreScreen();un()});on("modelSig.sig",function(s,cx){return s+cx.explore});
COMP.s9explore=["Screens","Explore"];
