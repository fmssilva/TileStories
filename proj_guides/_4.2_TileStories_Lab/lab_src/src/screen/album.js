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
P.found=[];
D.app.album={on:"playful",sticker:true};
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
function albumItemGot(it){return it.kind==="place"?albumFound(it.p.id):albumFindGot(it.f)}
function albumItemName(it){return L(it.kind==="place"?it.p.name:it.f.home.name)}
/* an item's stamp (components/lists.js Stamp): its tile of the wall once found (a place's shapes, a detail's box), else the empty slot
   with its category's symbol (2.1), or the magnifier for a detail */
function albumStamp(it,size){var got=albumItemGot(it);return compHtml("stamp",{style:got?(it.kind==="place"?tapPicture(it.p):tapPicture(null,it.f.home.box)):"",got:got,symbol:it.kind==="place"?wallCat(it.p).symbol:"search",size:size,label:got?albumItemName(it):TXT("album_not_yet")})}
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
  return'<div class="al-cel" role="status" aria-live="polite">'+compHtml("panel",{kind:"solid",html:albumStamp(it,"s")+'<span class="al-cel-tx"><small class="'+compCls("type",["eyebrow"])+'">'+TXH(play?"album_new_fun":"album_new")+'</small><b>'+esc(nameIn(TXT("album_found"),"{0}",albumItemName(it)))+'</b>'+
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
    '<p class="al-intro">'+TXH("album_intro")+'</p>'+albumSets().map(function(x){var st=zoneSetState(x.set,P.found,fs),story=st.done?albumStory(x.s):"",told=story&&ui.alStory===x.s.id;
      return compHtml("panel",{kind:"solid",attrs:' data-alset="'+x.s.id+'"'+(st.done?' data-aldone="1"':""),html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+esc(L(x.s.name))+'</b>'+
        (told?'<p class="al-story">'+esc(story)+'</p>':"")+'</div>'+compHtml("badge",{text:st.done?TXT("al_set_done"):fmt(TXT("album_n_of"),fmtNum(st.got),fmtNum(st.all))})+'</div>'+
        (story&&!told?compHtml("button",{label:TXT("al_story"),kind:"tonal",size:"s",icon:"play",attrs:' data-alstory="'+x.s.id+'"'}):"")+
        '<div class="al-grid">'+x.items.map(tile).join("")+'</div>'})}).join("")+'</div>'}
/* Hear the set's story: Azu tells it, and it stays written under the set's name */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-alstory]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var z=zoneById(b.dataset.alstory),t=albumStory(z);if(!t)return;
  ui.alStory=z.id;emit("album.story",z.id);stopSpeech();say(t,function(){},function(){});renderPhone(false)},true);
screenDef("album",{name:"The album",draw:albumHtml});
on("renderPhone.after",function(){ph.classList.toggle("on-album",ui.view==="album")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-album]');if(!b)return;e.stopPropagation();feedback("tap");if(b.dataset.album==="close")back();else{goScreen("album");renderPhone(false)}},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.album/))return;var un=viewAs("album"),keep=P.found;P.found=["castle_hill"];try{cx.album=albumHtml()+"#on:"+albumOn()+"#c:"+JSON.stringify(albumCount())}finally{P.found=keep;un()}});on("modelSig.sig",function(s,cx){return s+(cx.album||"")});
