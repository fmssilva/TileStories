/* You (merge P4.3, call 14's screens line, call 55 a; from the frozen World Lab's 34_profiles.js youScreen): the visitor's own screen, the
   action bar's You. Its parts, each on the shared components: the head (who and how: the audience, the visit length and the style as
   chips, a tap opens Settings), three stats (places found, in My list, the album's), the progress over the wall's places, My list (round
   P10.7b, call 141 a: today's Saved renamed, the one list the visitor keeps: every ♥ in the app lands here, On tap's Save, search's rows,
   Explore's places; a row turns the phone to that place and opens its tap; no Go yet, P10.7d), Your collection (the album's row, when
   the album is on: screen/album.js) and Settings (the overlay, phone/settings.js). Close goes back.
   State: P.favourites (My list: ids of D.wall.pois, in the order added; the key kept), read here and written only by favToggle (every ♥:
   favHeart, On tap's Save); Forget clears it (phone/settings.js). App › 1.3 Screens › Settings and You holds its rows (editor/app-screens.js).
   Unity: UI/Screen/Gamification (new: a ProfileView), VisitorList in VisitorProfile (PROPOSED), the rows PlaceRowView's. */
P.favourites=[];
D.app.you={stats:true,saved:true};
function favOn(id){return P.favourites.indexOf(id)>=0}
/* a place in or out of My list (every ♥: favHeart, On tap's Save, world/on-tap.js), the visitor's own (P), never an Undo step */
function favToggle(id){var i=P.favourites.indexOf(id);if(i>=0)P.favourites.splice(i,1);else P.favourites.push(id);feedback(i>=0?"tap":"done");emit("favourites.changed",id,i<0)}
/* Save as an action (the one registry, screen/router.js): the place in or out of My list; On tap stays open, its heart filled */
actionDef("save",{name:"Save to My list",icon:"heart",word:"tap_save",scopes:["place"],stays:true,run:function(id,why,place){favToggle(place);return true}});
/* You as an action (App › 1.3.4's action bar, an item list over the registry) */
actionDef("you",{name:"Open You",icon:"user",word:"main_bar_you",scopes:["app"],run:function(){goScreen("you");renderPhone(false);return true}});
/* the ♥ of My list on a place (round P10.7b: one heart, the same everywhere: search's rows, Explore's places, My list's rows; On tap's Save
   is its button in On tap's row): pressed when the place is in the list, labelled "Add the Ribeira Palace to my list". cell: its id as the
   second cell of a search row (the grid combobox: the field's aria-activedescendant names it) */
function favHeart(p,cell){var on=favOn(p.id);return compHtml("iconButton",{icon:"heart",size:"s",kind:"plain",fill:on,aria:nameIn(TXT("fav_add"),"{0}",L(p.name)),hook:"fav"+(on?" fav--on":""),
  attrs:' data-fav="'+esc(p.id)+'" aria-pressed="'+on+'"'+(cell?' role="gridcell" id="'+esc(cell)+'" tabindex="-1"':"")})}
/* the wall's places a visitor can find (the authored wall's, a Lab wall's points) */
function youPlaces(){return LAB.wall==="lisbon"?D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}):[]}
function youHtml(){var r=profileNow(),Y=D.app.you,ps=youPlaces(),N=ps.length,found=ps.filter(function(p){return albumFound(p.id)}).length,favs=ps.filter(function(p){return favOn(p.id)}),play=r.style==="playful",
    alb=albumOn(),A=alb?albumCount():null,
    /* round P10.5 (G7): Expert has no stickers; its count is the album's, places and details seen on the wall */
    ex=audienceNow()==="expert",seen=ex?albumCount():null;
  var chip=function(icon,t){return compHtml("chip",{label:t,icon:icon,kind:"suggestion",attrs:' data-you="settings"'})};
  var head='<div class="you-head">'+compHtml("panel",{kind:"solid",html:'<div class="you-top"><span class="you-av">'+(play&&gbAzu()?mascotStill():uiIcon("user"))+'</span><div><b class="'+compCls("type",["title"])+'">'+TXH(play?"you_title_fun":"you_title")+'</b><small class="'+compCls("type",["caption"])+'">'+TXH("you_line")+'</small></div></div>'+
    compHtml("chipRow",{layout:"wrap",chips:[chip("people",TXT("aud_"+r.audience)),chip("clock",TXT("length_"+r.length)),chip("sparkle",TXT("style_"+r.style)),compHtml("chip",{label:TXT("you_change"),kind:"suggestion",attrs:' data-you="settings"'})]})+
    /* round P10.7 (G7): Expert's stamps (routes completed, medals) as a plain count, no stickers */
    (Y.stats?'<div class="you-stats">'+(ex?youStat("pin",seen.got,seen.all,TXT("you_seen")):youStat("pin",found,N,TXT("you_found")))+youStat("heart",favs.length,null,TXT(play?"you_hearts":"you_saved"))+(alb?youStat("grid",A.got,A.all,TXT(play?"you_stickers":"you_album")):"")+
      (ex?youStat("flag",albumStampCount().got,albumStampCount().all,TXT("you_stamps")):"")+'</div>'+
      (ex?compHtml("progress",{form:"bar",v:seen.all?seen.got/seen.all:0,n:seen.got,m:seen.all,label:TXT("you_seen")}):compHtml("progress",{form:"bar",v:N?found/N:0,n:found,m:N,label:TXT("you_found")})):"")})+'</div>';
  /* My list: round P10.7d, its places in the route's order with Go (world/route-mine.js: the same body as its sheet over Main AR); a place
     with no story yet (Coming soon) stays a plain row under it */
  var mine=P.favourites.map(function(id){return ps.filter(function(p){return p.id===id})[0]}).filter(Boolean),rest=mine.filter(function(p){return!mineWalkable(p.id)}),
    saved=Y.saved?'<section class="you-sec" data-yousec="saved"><b class="'+compCls("type",["eyebrow"])+'">'+TXH(play?"you_saved_fun":"you_saved_t")+'</b>'+(mine.length?(mine.length>rest.length?pipe("you.mineHtml",""):"")+
    (rest.length?compHtml("list",{rows:rest.map(function(p){return placeRow(p,{heart:true,chev:true,attrs:' data-youplace="'+p.id+'" tabindex="0"'})})}):""):
    compHtml("states",{form:"empty",icon:"heart",title:TXT("you_empty_t"),text:TXT("you_empty")}))+'</section>':"";
  var coll=alb?'<section class="you-sec" data-yousec="album"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("you_coll")+'</b>'+compHtml("list",{rows:[{lead:{icon:"grid"},title:TXT("album_title"),line:fmt(TXT(play?"album_count_fun":"album_count"),fmtNum(A.got),fmtNum(A.all)),trail:{chev:1},attrs:' data-you="album" tabindex="0"'}]})+'</section>':"";
  var set='<section class="you-sec" data-yousec="settings"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("settings_title")+'</b>'+compHtml("list",{rows:[{lead:{icon:"gear"},title:TXT("settings_title"),line:TXT("you_set_line"),trail:{chev:1},attrs:' data-you="settings" tabindex="0"'}]})+'</section>';
  return'<div class="you"><div class="xp-h"><b class="'+compCls("type",["display"])+'">'+TXH(play?"you_h_fun":"you_h")+'</b>'+compHtml("iconButton",{icon:"close",aria:TXT("close"),attrs:' data-you="close"'})+'</div>'+head+saved+coll+set+'</div>'}
/* one stat tile: its icon, the number (of all), the word */
function youStat(icon,n,of,t){return'<div class="you-stat"><span class="you-si">'+uiIcon(icon)+'</span><b>'+esc(fmtNum(n))+(of!=null?'<small> / '+esc(fmtNum(of))+'</small>':"")+'</b><small>'+esc(t)+'</small></div>'}
screenDef("you",{name:"You",draw:youHtml});
/* the empty list's line: Azu says it the first time it shows in a visit (world/find.js findSayOnce) */
on("renderPhone.after",function(){ph.classList.toggle("on-you",ui.view==="you");if(ui.view==="you"&&D.app.you.saved&&!youPlaces().some(function(p){return favOn(p.id)}))findSayOnce("you_empty")});
/* a saved place: the phone turns to it on the wall and its On tap opens (without the camera: its card) */
function youOpenPlace(id){var p=byId(D.wall.pois,id);if(!p)return;if(!cameraOn()){if(p.soon)soonOpen(p.id);else doAction("card",p.card,"you",p.id);return}goScreen("main",{stop:"closed"});mainGoPlace(id)}
/* a ♥ anywhere on the phone: the place in or out of My list; the open search keeps its field (its popup alone is drawn again), else the
   phone is drawn again */
ph.addEventListener("click",function(e){var h=e.target.closest&&e.target.closest("[data-fav]");if(!h||!ph.contains(h))return;e.stopImmediatePropagation();e.preventDefault();favToggle(h.dataset.fav);
  if(!findRepaint())renderPhone(false)},true);
ph.addEventListener("click",function(e){var t=e.target;if(!t.closest||!t.closest(".you"))return;var pl=t.closest("[data-youplace]");if(pl){e.stopPropagation();feedback("tap");youOpenPlace(pl.dataset.youplace);return}
  var b=t.closest("[data-you]");if(!b)return;e.stopPropagation();var k=b.dataset.you;feedback("tap");
  if(k==="close"){back();return}if(k==="settings"){openOverlay("settings");renderPhone(true);return}if(k==="album"){goScreen("album");renderPhone(false)}},true);
/* the self-test's signature: You as drawn for the bar's options */
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.(you|album)/))return;var un=viewAs("you");try{cx.you=youHtml()}finally{un()}});on("modelSig.sig",function(s,cx){return s+(cx.you||"")});
/* without a network (services/offline.js, round L2c): My list and the album are the visitor's own, on the phone */
offlineFormDef("you",{name:"My list, the album, Settings",owner:"screen/you.js",screens:["you","album","settings"],forms:{}});
