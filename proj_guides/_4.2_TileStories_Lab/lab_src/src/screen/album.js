/* The album (merge P4.3, call 14: on in Playful, a place found when its card opens; SCREENS_MAP decision 13; from the frozen World Lab's
   36_kids_flows.js KF.SETS, album, celebrate, entry): the visitor's one collection of the wall's places, in sets (W's areas of the wall).
   - A place counts as found when its card opens (the router's card action names the place: card.opened's second argument); a place whose
     story is not written yet (Coming soon) is not found by its soon state. P.found holds the ids, the visitor's own; Forget clears it.
   - The album screen (the router's screen "album", from You and from Explore's door): a panel per set, its tiles filled as places are found
     (the place's picture and a ✓; an empty tile with its category until then), "n of m".
   - The sticker: a new find shows a small card at the top of the phone for a moment (Playful: "New sticker!"; the motion service's
     transition kind; under Reduced it simply shows), with the success feedback.
   - The card's Collect block (card/blocks.js) is the album's face on the card: the same count, its button opens the album.
   Options (App › 1.3 Screens › Album, D.app.album): On (Playful only, the default / Every style / Off), the sticker, the sets (the table).
   Unity: UI/Screen/Gamification (an AlbumView over a ScriptableObject list, set → places), the success haptic and a short chime. */
P.found=[];
D.app.album={on:"playful",sticker:true,sets:[
  {id:"hill",name:T("Up on the hill","No alto da colina"),where:T("The castle, its gate and the convent","O castelo, a porta e o convento"),items:["castle_hill","arched_gate","hilltop_convent"]},
  {id:"bells",name:T("Bells and domes","Sinos e cúpulas"),where:T("The churches above the river","As igrejas sobre o rio"),items:["twin_tower_church","domed_church"]},
  {id:"river",name:T("By the river","Junto ao rio"),where:T("The palace and the houses on the Tagus","O palácio e as casas sobre o Tejo"),items:["ribeira_palace","arcaded_house"]}]};
ui.sticker=null;
/* the album shows for the visitor's style (On: Playful only, Every style, Off) */
function albumOn(){var o=D.app.album.on;return o==="all"||o==="playful"&&profileNow().style==="playful"}
function albumFound(id){return P.found.indexOf(id)>=0}
/* the album's places that exist on this wall, set by set */
function albumSets(){return D.app.album.sets.map(function(s){return{s:s,items:s.items.map(function(id){return byId(D.wall.pois,id)}).filter(Boolean)}}).filter(function(x){return x.items.length})}
/* a place's stamp (components/lists.js Stamp): its tile of the wall once found, else the empty slot with its category's symbol (2.1) */
function albumStamp(p,size){var got=albumFound(p.id);return compHtml("stamp",{style:got?tapPicture(p):"",got:got,symbol:wallCat(p).symbol,size:size,label:got?L(p.name):TXT("album_not_yet")})}
function albumCount(){var all=0,got=0;albumSets().forEach(function(x){x.items.forEach(function(p){all++;if(albumFound(p.id))got++})});return{got:got,all:all}}
/* a place found: once, when its card opens (never its Coming soon state); the sticker for a new find while the album shows */
function albumFind(id){var p=id&&byId(D.wall.pois,id);if(!p||p.soon||albumFound(id))return false;P.found.push(id);emit("album.found",id);
  if(albumOn()&&D.app.album.sticker){ui.sticker={id:id,at:Date.now()};stickerPaint();feedback("done")}return true}
on("card.opened",function(why,place){if(place)albumFind(place)});
/* the sticker: the place's tile, the words, the set's count; it leaves after 2.6 s (W's: back to the wall) */
function stickerHtml(id){var p=byId(D.wall.pois,id),set=albumSets().filter(function(x){return x.items.indexOf(p)>=0})[0],play=profileNow().style==="playful",n=set?set.items.filter(function(q){return albumFound(q.id)}).length:0;
  return'<div class="al-cel" role="status" aria-live="polite">'+compHtml("panel",{kind:"solid",html:albumStamp(p,"s")+'<span class="al-cel-tx"><small class="'+compCls("type",["eyebrow"])+'">'+TXH(play?"album_new_fun":"album_new")+'</small><b>'+esc(nameIn(TXT("album_found"),"{0}",L(p.name)))+'</b>'+
    (set?'<small>'+esc(fmt(TXT("album_in_set"),L(set.s.name),fmtNum(n),fmtNum(set.items.length)))+'</small>':"")+'</span>'})+'</div>'}
function stickerPaint(){var o=ph.querySelector(".al-cel");if(o)o.remove();var s=ui.sticker;if(!s||Date.now()-s.at>2600){ui.sticker=null;return}
  ph.insertAdjacentHTML("beforeend",stickerHtml(s.id));var el=ph.querySelector(".al-cel");if(motionOf("transition")==="play"&&el.animate)el.animate([{opacity:0,translate:"0 -12px"},{opacity:1,translate:"0 0"}],{duration:motionMs("fade"),easing:motionEase("out")});
  clearTimeout(ui.stickerT);ui.stickerT=setTimeout(function(){ui.sticker=null;var o2=ph.querySelector(".al-cel");if(o2)o2.remove()},2600-(Date.now()-s.at))}
on("renderPhone.after",function(){if(ui.sticker)stickerPaint()});
/* the album screen: a panel per set, its tiles */
function albumHtml(){var play=profileNow().style==="playful",c=albumCount();
  var tile=function(p){var got=albumFound(p.id);return'<div class="al-tile'+(got?" got":"")+'">'+albumStamp(p,"m")+'<small>'+esc(got?L(p.name):L(wallCat(p).name))+'</small></div>'};
  return'<div class="you al"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("album_title")+'</b><small class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT(play?"album_count_fun":"album_count"),fmtNum(c.got),fmtNum(c.all)))+'</small></div>'+compHtml("iconButton",{icon:"close",aria:TXT("close"),attrs:' data-album="close"'})+'</div>'+
    '<p class="al-intro">'+TXH("album_intro")+'</p>'+albumSets().map(function(x){var n=x.items.filter(function(p){return albumFound(p.id)}).length;
      return compHtml("panel",{kind:"solid",attrs:' data-alset="'+x.s.id+'"',html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+esc(L(x.s.name))+'</b><small class="'+compCls("type",["caption"])+'">'+esc(L(x.s.where))+'</small></div>'+compHtml("badge",{text:fmt(TXT("album_n_of"),fmtNum(n),fmtNum(x.items.length))})+'</div><div class="al-grid">'+x.items.map(tile).join("")+'</div>'})}).join("")+'</div>'}
screenDef("album",{name:"The album",draw:albumHtml});
on("renderPhone.after",function(){ph.classList.toggle("on-album",ui.view==="album")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-album]');if(!b)return;e.stopPropagation();feedback("tap");if(b.dataset.album==="close")back();else{goScreen("album");renderPhone(false)}},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.album/))return;var un=viewAs("album"),keep=P.found;P.found=["castle_hill"];try{cx.album=albumHtml()+"#on:"+albumOn()+"#c:"+JSON.stringify(albumCount())}finally{P.found=keep;un()}});on("modelSig.sig",function(s,cx){return s+(cx.album||"")});
