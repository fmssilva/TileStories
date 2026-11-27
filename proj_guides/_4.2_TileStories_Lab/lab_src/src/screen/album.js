/* The album (merge P4.3, call 14: on in Playful; SCREENS_MAP decision 13; from the frozen World Lab's 36_kids_flows.js album, celebrate,
   entry; round P10.5, call 118 b, Q6 a; study _4.5 G7): the visitor's one collection of the wall, filled by looking.
   - Two kinds of stamp (world/zone-plan.js stampOf): a place's stamp when its card opens (the router's card action names the place:
     card.opened's second argument; a place Coming soon never); a detail's stamp only when its find is found on the wall (the hunt's hold
     or tap, world/wall-hunt.js: "zone:<id>" of the zone found). P.found holds them, the visitor's own; Forget clears it.
   - The sets are the wall's sections (world/zones.js, automatic): a set's items are its places and its finds, in wall order; a place
     Coming soon shows but never blocks its set. A set completed unlocks "Hear the set's story" (the section's story, a line in place:
     Places › Zones), told by Azu and shown under the set's name.
   - The album screen (the router's screen "album", from You and from Explore's door): a panel per set, its tiles filled as places and
     details are found (the place's or the detail's crop of the wall and a ✓; an empty tile with its category's symbol, or the magnifier
     for a detail, until then), "n of m".
   - The sticker: a new stamp shows a small card at the top of the phone for a moment (Playful: "New sticker!"; the motion service's
     transition kind; under Reduced it simply shows), with the success feedback. Expert has no stickers: You says "Places seen n of m".
   - The card's Collect block (card/blocks.js) is the album's face on the card: the same count, its button opens the album.
   Options (App › 1.3 Screens › Album, D.app.album): On (Playful only, the default / Every style / Off), the sticker; the sets are read
   from the sections. Unity: UI/Screen/Gamification (an AlbumView over the WallSection assets: set → places and zones; a StampRule), the
   success haptic and a short chime. */
/* Round P10.7 (G7, the work plan's badges): the stamps. A route walked to its end gives its stamp ("route:<id>", world/wall-route.js's
   route.completed); the wall's badges (D.wall.badges: the work plan's names and trigger kinds, their rules world/game-plan.js
   badgesEarned) give theirs ("badge:<id>") as soon as they hold: "Explorer" the first route completed. They live in P.found beside the
   places and details, show as the album's first panel (Stamps) and on the sticker; Expert sees them as a plain count in You, no stickers.
   Fun hears its new stamp named once the mascot is quiet. The Lab wall has no maritime category and seven places, so the work plan's
   "Sailors" and its 25 and 50 places counts become "Connoisseur": every place with a card. Unity: BadgeRule over the badges' triggers. */
P.found=[];
D.app.album={on:"playful",sticker:true};
D.wall.badges=[{id:"explorer",name:T("Explorer","Explorador"),icon:"route",rule:{type:"first_route_completed"}},
  {id:"religious",name:T("Religious Lisbon","Lisboa Religiosa"),icon:"church",rule:{type:"first_visit_of_category",category:"category_2"}},
  {id:"royal",name:T("Royal Power","Poder Real"),icon:"landmark",rule:{type:"first_visit_of_category",category:"category_1"}},
  {id:"survivor",name:T("Survivor of 1755","Sobrevivente 1755"),icon:"crack",rule:{type:"first_visit_of_status",steps:["lost"]}},
  {id:"connoisseur",name:T("Connoisseur","Conhecedor"),icon:"sparkle",rule:{type:"poi_count_threshold",count:5}}];
ui.sticker=null;ui.alStory=null;
/* the album shows for the visitor's style (On: Playful only, Every style, Off) */
function albumOn(){var o=D.app.album.on;return o==="all"||o==="playful"&&profileNow().style==="playful"}
function albumFound(id){return P.found.indexOf(id)>=0}
/* a find found: any of its zones stamped */
function albumFindGot(f){return f.zones.some(function(z){return albumFound("zone:"+z)})}
/* the album's sets, from the wall's sections: [{s: {id, name, story}, set (zone-plan.js's), items: [{kind: "place", p} | {kind: "find", f}]}] */
function albumSets(){var ss=wallSections(),fs=wallFinds();return zoneSetsOf(ss,zonePlaces(),fs).map(function(st,k){
  var items=st.places.map(function(id){return{kind:"place",p:placeById(id),x:placeById(id).pos.x}}).concat(st.finds.map(function(id){var f=fs.filter(function(x){return x.id===id})[0];return{kind:"find",f:f,x:zoneMid(f.home).x}}))
    .sort(function(a,b){return a.x-b.x});return{s:ss[k].z,set:st,items:items}}).filter(function(x){return x.items.length})}
function albumItemGot(it){return it.kind==="place"?albumFound(it.p.id):it.kind==="find"?albumFindGot(it.f):albumFound(it.entry)}
function albumItemName(it){return it.kind==="route"?fmt(TXT("stamp_route"),L(it.r.name)):it.kind==="badge"?L(it.b.name):L(it.kind==="place"?it.p.name:it.f.home.name)}
/* an item's stamp (components/lists.js Stamp): its tile of the wall once found (a place's shapes, a detail's box), else the empty slot
   with its category's symbol (2.1), or the magnifier for a detail; a route's or a badge's stamp: its symbol, in the accent once held */
function albumStamp(it,size){var got=albumItemGot(it),mark=it.kind==="route"||it.kind==="badge";
  return compHtml("stamp",{style:got&&!mark?(it.kind==="place"?tapPicture(it.p):tapPicture(null,it.f.home.box)):"",got:got,glyph:mark?(it.kind==="route"?"flag":it.b.icon):"",symbol:it.kind==="place"?wallCat(it.p).symbol:it.kind==="route"?"flag":it.kind==="badge"?it.b.icon:"search",size:size,label:got?albumItemName(it):TXT("album_not_yet")})}
/* the stamps: each route's (a route walked to its end), then each badge's */
function albumStamps(){return D.wall.routes.map(function(r){return{kind:"route",r:r,entry:"route:"+r.id}}).concat((D.wall.badges||[]).map(function(b){return{kind:"badge",b:b,entry:"badge:"+b.id}}))}
function albumStampCount(){var s=albumStamps();return{got:s.filter(albumItemGot).length,all:s.length}}
/* the badges that hold now and are not stamped yet: given (from the places seen and the routes completed) */
function albumBadgesCheck(){var seen=P.found.map(function(id){return placeById(id)}).filter(Boolean).map(function(p){return{id:p.id,category:p.category,status:p.status}}),
    routes=P.found.filter(function(e){return/^route:/.test(e)});
  badgesEarned(D.wall.badges,{seen:seen,routes:routes}).forEach(function(id){var b=(D.wall.badges||[]).filter(function(x){return x.id===id})[0];if(b&&!albumFound("badge:"+id))albumStampAdd("badge:"+id,{kind:"badge",b:b,entry:"badge:"+id})})}
on("album.found",function(entry){if(!/^badge:/.test(entry||""))albumBadgesCheck()});
on("route.completed",function(id){var r=rtRoute(id);if(r)albumStampAdd("route:"+id,{kind:"route",r:r,entry:"route:"+id})});
/* Fun hears a new route or badge stamp named, once the mascot is quiet (never over a line; Expert: no stickers, no line) */
on("album.found",function(entry){if(!/^(route|badge):/.test(entry||"")||audienceNow()==="expert")return;var it=albumStamps().filter(function(x){return x.entry===entry})[0];if(!it)return;var t0=Date.now();
  (function w(){if(Date.now()-t0>12000)return;if(G.utter||G.recAudio||G.timer||G.on&&!G.paused&&ui.route){setTimeout(w,400);return}say(nameIn(TXT("stamp_new"),"{0}",albumItemName(it)),function(){},function(){})})()});
/* the count over every set: soon places left out (they never block) */
function albumCount(){var all=0,got=0,fs=wallFinds();albumSets().forEach(function(x){var c=zoneSetState(x.set,P.found,fs);all+=c.all;got+=c.got});return{got:got,all:all}}
function albumSetOf(pred){return albumSets().filter(function(x){return x.items.some(pred)})[0]||null}
/* a stamp given (stampOf's entry): kept once, its sticker, and a set it completes said */
function albumStampAdd(entry,it){if(!entry||albumFound(entry))return false;var set=albumSetOf(function(q){return q===it||q.kind===it.kind&&(q.p&&it.p?q.p.id===it.p.id:q.f&&it.f?q.f.id===it.f.id:false)}),
    was=set?zoneSetState(set.set,P.found,wallFinds()).done:false;P.found.push(entry);emit("album.found",entry);
  if(albumOn()&&D.app.album.sticker&&audienceNow()!=="expert"){ui.sticker={it:it,at:Date.now()};stickerPaint();feedback("done")}
  if(set&&!was&&zoneSetState(set.set,P.found,wallFinds()).done)emit("album.setDone",set.s.id);return true}
/* a place's stamp: once, when its card opens (never its Coming soon state) */
function albumFind(id){var p=id&&placeById(id);if(!p)return false;return albumStampAdd(stampOf({kind:"card",place:id,soon:!!p.soon}),{kind:"place",p:p})}
on("card.opened",function(why,place){if(place)albumFind(place)});
/* a detail's stamp: only when it is found on the wall (the hunt's hold or tap names the zone) */
function albumLook(zoneId){var f=zoneFindOf(wallFinds(),zoneId);if(!f)return false;return albumStampAdd(stampOf({kind:"look",zone:zoneId}),{kind:"find",f:f})}
/* the sticker: the item's tile, the words, the set's count; it leaves after 2.6 s (W's: back to the wall) */
function stickerHtml(it){var set=albumSetOf(function(q){return q.kind===it.kind&&(q.p&&it.p?q.p.id===it.p.id:q.f&&it.f?q.f.id===it.f.id:false)}),play=profileNow().style==="playful",c=set?zoneSetState(set.set,P.found,wallFinds()):null;
  // round P10.7: a route's or a badge's stamp says "New stamp!" and its name
  var mark=it.kind==="route"||it.kind==="badge";
  return'<div class="al-cel" role="status" aria-live="polite">'+compHtml("panel",{kind:"solid",html:albumStamp(it,"s")+'<span class="al-cel-tx"><small class="'+compCls("type",["eyebrow"])+'">'+TXH(mark?"stamp_eye":play?"album_new_fun":"album_new")+'</small><b>'+esc(mark?albumItemName(it):nameIn(TXT("album_found"),"{0}",albumItemName(it)))+'</b>'+
    (set?'<small>'+esc(fmt(TXT("album_in_set"),L(set.s.name),fmtNum(c.got),fmtNum(c.all)))+'</small>':"")+'</span>'})+'</div>'}
function stickerPaint(){var o=ph.querySelector(".al-cel");if(o)o.remove();var s=ui.sticker;if(!s||Date.now()-s.at>2600){ui.sticker=null;return}
  ph.insertAdjacentHTML("beforeend",stickerHtml(s.it));var el=ph.querySelector(".al-cel");if(motionOf("transition")==="play"&&el.animate)el.animate([{opacity:0,translate:"0 -12px"},{opacity:1,translate:"0 0"}],{duration:motionMs("fade"),easing:motionEase("out")});
  clearTimeout(ui.stickerT);ui.stickerT=setTimeout(function(){ui.sticker=null;var o2=ph.querySelector(".al-cel");if(o2)o2.remove()},2600-(Date.now()-s.at))}
on("renderPhone.after",function(){if(ui.sticker)stickerPaint()});
/* a set's story: its words for the visitor (empty: no story) */
function albumStory(z){return z&&z.story?String(L(z.story)||"").trim():""}
/* the album screen: a panel per set, its tiles; a completed set with a story offers Hear the set's story (a line in place once heard) */
function albumHtml(){var play=profileNow().style==="playful",c=albumCount(),fs=wallFinds();
  var tile=function(it){var got=albumItemGot(it);return'<div class="al-tile'+(got?" got":"")+(it.kind==="find"?" al-tile--find":"")+'">'+albumStamp(it,"m")+'<small>'+esc(got||it.kind==="find"?albumItemName(it):L(wallCat(it.p).name))+'</small></div>'};
  return'<div class="you al"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("album_title")+'</b><small class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT(play?"album_count_fun":"album_count"),fmtNum(c.got),fmtNum(c.all)))+'</small></div>'+compHtml("iconButton",{icon:"close",aria:TXT("close"),attrs:' data-album="close"'})+'</div>'+
    '<p class="al-intro">'+TXH("album_intro")+'</p>'+albumStampsPanel()+albumSets().map(function(x){var st=zoneSetState(x.set,P.found,fs),story=st.done?albumStory(x.s):"",told=story&&ui.alStory===x.s.id;
      return compHtml("panel",{kind:"solid",attrs:' data-alset="'+x.s.id+'"'+(st.done?' data-aldone="1"':""),html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+esc(L(x.s.name))+'</b>'+
        (told?'<p class="al-story">'+esc(story)+'</p>':"")+'</div>'+compHtml("badge",{text:st.done?TXT("al_set_done"):fmt(TXT("album_n_of"),fmtNum(st.got),fmtNum(st.all))})+'</div>'+
        (story&&!told?compHtml("button",{label:TXT("al_story"),kind:"tonal",size:"s",icon:"play",attrs:' data-alstory="'+x.s.id+'"'}):"")+
        '<div class="al-grid">'+x.items.map(tile).join("")+'</div>'})}).join("")+'</div>'}
/* the album's first panel: the stamps (each route's, each badge's), "n of m" */
function albumStampsPanel(){var s=albumStamps(),c=albumStampCount();if(!s.length)return"";
  return compHtml("panel",{kind:"solid",attrs:' data-alset="stamps"',html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+TXH("stamps_title")+'</b></div>'+compHtml("badge",{text:fmt(TXT("album_n_of"),fmtNum(c.got),fmtNum(c.all))})+'</div>'+
    '<div class="al-grid">'+s.map(function(it){var got=albumItemGot(it);return'<div class="al-tile al-tile--stamp'+(got?" got":"")+'" data-alstamp="'+esc(it.entry)+'">'+albumStamp(it,"m")+'<small>'+esc(albumItemName(it))+'</small></div>'}).join("")+'</div>'})}
/* Hear the set's story: Azu tells it, and it stays written under the set's name */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-alstory]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var z=zoneById(b.dataset.alstory),t=albumStory(z);if(!t)return;
  ui.alStory=z.id;emit("album.story",z.id);stopSpeech();say(t,function(){},function(){});renderPhone(false)},true);
/* the voice registry (round P10.7): Fun's line naming each new route or badge stamp (Expert: no stickers, no line) */
on("voice.lines",function(V){V.auds(function(a){if(a!=="fun")return;albumStamps().forEach(function(it){V.add("screen/album","The album · a new stamp: "+wordIn(it.kind==="route"?it.r.name:it.b.name,"en")+" (Fun)",nameIn(TXT("stamp_new"),"{0}",albumItemName(it)))})})});
screenDef("album",{name:"The album",draw:albumHtml});
on("renderPhone.after",function(){ph.classList.toggle("on-album",ui.view==="album")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-album]');if(!b)return;e.stopPropagation();feedback("tap");if(b.dataset.album==="close")back();else{goScreen("album");renderPhone(false)}},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.album/))return;var un=viewAs("album"),keep=P.found;P.found=["castle_hill"];try{cx.album=albumHtml()+"#on:"+albumOn()+"#c:"+JSON.stringify(albumCount())}finally{P.found=keep;un()}});on("modelSig.sig",function(s,cx){return s+(cx.album||"")});
