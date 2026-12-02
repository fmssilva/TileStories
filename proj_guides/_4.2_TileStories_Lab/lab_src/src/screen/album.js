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
/* Round P10.7 (G7): the stamps. A route walked to its end gives its stamp ("route:<id>", world/wall-route.js's route.completed); the
   wall's medals (D.wall.medals, round P10.7f: each one rule over the places' facets, world/game-plan.js medalsEarned) give theirs
   ("medal:<id>") as soon as they hold, and each of the album's sets completed gives its section medal ("medal:set:<section>"). They live in
   P.found beside the places and details, show as the album's first panel (Stamps: a locked medal shows its hint) and on the sticker;
   Expert sees them as a plain count in You, no stickers. Fun hears its new stamp named once the mascot is quiet. Unity: MedalRule over
   the wall's MedalEntry list (PROPOSED). */
P.found=[];
D.app.album={on:"playful",sticker:true};
/* the album as an action (the action bar's items) */
actionDef("album",{name:"Open the album",icon:"grid",word:"album_title",scopes:["app"],run:function(){goScreen("album");renderPhone(false);return true}});
/* round P10.7f (call 145 b, 147 Q4; study _4.7 §6.8): the badges became the wall's medals, each one rule "a facet, a value and a count"
   (world/game-plan.js medalsEarned) over the facets the suggestions and the filters read (world/suggest.js placeFacetVals): the eleven of
   the Lab, every kind of rule once (a route, all, a category, the 1755 fate both ways, today, a person, a style, an interest, the finds);
   the old "Survivor of 1755" (given by a lost place) is renamed Lost in 1755, and Survivor of 1755 is the intact place's. The album's sets
   are the four section medals (albumStamps). A locked medal shows its hint. Edited in Experiences › 6.2 › Medals. Unity: MedalEntry {key,
   name, icon, of, facet, value, count, hint} in the wall's config (PROPOSED) */
D.wall.medals=[{id:"explorer",name:T("Explorer","Explorador"),icon:"route",of:"routes",count:1,hint:T("Walk a tour to its end","Faz uma visita até ao fim")},
  {id:"connoisseur",name:T("Connoisseur","Conhecedor"),icon:"sparkle",of:"places",count:"all",hint:T("See every place with a story","Vê todos os lugares com história")},
  {id:"religious",name:T("Religious Lisbon","Lisboa Religiosa"),icon:"church",of:"places",facet:"category",value:"category_2",count:1,hint:T("See a church or a convent","Vê uma igreja ou um convento")},
  {id:"royal",name:T("Royal Power","Poder Real"),icon:"crown",of:"places",facet:"category",value:"category_1",count:1,hint:T("See a place of the king","Vê um lugar do rei")},
  {id:"lost1755",name:T("Lost in 1755","Perdido em 1755"),icon:"gone",of:"places",facet:"fate",value:"fate_lost",count:2,hint:T("See 2 places the earthquake took","Vê 2 lugares que o terramoto levou")},
  {id:"survivor",name:T("Survivor of 1755","Sobrevivente de 1755"),icon:"check",of:"places",facet:"fate",value:"fate_survived",count:1,hint:T("See a place that came through 1755 untouched","Vê um lugar que atravessou 1755 sem danos")},
  {id:"standing",name:T("Still standing","Ainda de pé"),icon:"tower",of:"places",facet:"today",value:"standing",count:2,hint:T("See 2 places you can still visit today","Vê 2 lugares que ainda hoje podes visitar")},
  {id:"terzi",name:T("Terzi's Lisbon","A Lisboa de Terzi"),icon:"star",of:"places",facet:"people",value:"pe_terzi",count:2,hint:T("See 2 places by the same architect","Vê 2 lugares do mesmo arquiteto")},
  {id:"manueline",name:T("Manueline eye","Olhar manuelino"),icon:"eye",of:"places",facet:"style",value:"st_manueline",count:2,hint:T("See 2 places in the Manueline style","Vê 2 lugares em estilo manuelino")},
  {id:"architecture",name:T("Architecture lover","Amante de arquitetura"),icon:"landmark",of:"places",facet:"interest",value:"architecture",count:3,hint:T("See 3 places with a story of their building","Vê 3 lugares com uma história da sua construção")},
  {id:"sharp_eyes",name:T("Sharp eyes","Olhos de lince"),icon:"search",of:"finds",count:5,hint:T("Find 5 details on the wall","Encontra 5 pormenores na parede")}];
["D.wall.medals.*.name","D.wall.medals.*.hint"].forEach(function(k){scopeDeclare(k,"words")});
/* the medals' item in Experiences › 6.2's list (not a game: the album's prizes, edited beside the games that give them) */
var GAME_MEDALS={id:"medals",kind:"medals",name:T("Medals","Medalhas")};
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
function albumItemName(it){return it.kind==="route"?fmt(TXT("stamp_route"),L(it.r.name)):it.kind==="medal"?L(it.m.name):it.kind==="set"?L(it.s.name):L(it.kind==="place"?it.p.name:it.f.home.name)}
/* a route's, a medal's or a set's stamp (not a place's or a detail's) */
function albumIsMark(it){return it.kind==="route"||it.kind==="medal"||it.kind==="set"}
function albumMarkGlyph(it){return it.kind==="route"?"flag":it.kind==="medal"?it.m.icon:"star"}
/* (round Time, part 3) a medal's own art, by its art key (a medal's home registers it: world/time-loupe.js the Time detective's), drawn
   once the medal is held; a medal without art shows its glyph. Unity: MedalEntry.Art, a VectorImage */
var MEDAL_ART={};
function albumMarkArt(it){return it.kind==="medal"&&it.m.art&&MEDAL_ART[it.m.art]||""}
/* an item's stamp (components/lists.js Stamp): its tile of the wall once found (a place's shapes, a detail's box), else the empty slot
   with its category's symbol (2.1), or the magnifier for a detail; a route's, a medal's or a set's stamp: its symbol, in the accent once
   held, a silhouette until then */
function albumStamp(it,size){var got=albumItemGot(it),mark=albumIsMark(it);
  return compHtml("stamp",{style:got&&!mark?(it.kind==="place"?tapPicture(it.p):tapPicture(null,it.f.home.box)):"",got:got,glyph:mark?albumMarkGlyph(it):"",art:albumMarkArt(it),symbol:it.kind==="place"?wallCat(it.p).symbol:mark?albumMarkGlyph(it):"search",size:size,label:got?albumItemName(it):it.kind==="medal"?L(it.m.hint):TXT("album_not_yet")})}
/* the stamps: each route's (a route walked to its end), each medal's, then each set's section medal */
function albumStamps(){return D.wall.routes.map(function(r){return{kind:"route",r:r,entry:"route:"+r.id}}).concat((D.wall.medals||[]).map(function(m){return{kind:"medal",m:m,entry:"medal:"+m.id}}),
  albumSets().map(function(x){return{kind:"set",s:x.s,entry:"medal:set:"+x.s.id}}))}
function albumStampCount(){var s=albumStamps();return{got:s.filter(albumItemGot).length,all:s.length}}
/* what the visitor has found, as the medals count it: the places seen (a card opened), the finds found, the routes completed */
function albumGot(){return{places:P.found.filter(function(id){return!!placeById(id)}),finds:wallFinds().filter(albumFindGot).map(function(f){return f.id}),
  routes:P.found.filter(function(e){return/^route:/.test(e)}).map(function(e){return e.slice(6)})}}
/* the medals that hold now and are not stamped yet: given, each with its sticker */
function albumMedalsCheck(){medalsEarned(D.wall.medals,albumGot(),sgPlaces()).forEach(function(id){var m=(D.wall.medals||[]).filter(function(x){return x.id===id})[0];if(m&&!albumFound("medal:"+id))albumStampAdd("medal:"+id,{kind:"medal",m:m,entry:"medal:"+id})})}
on("album.found",function(entry){if(!/^medal:/.test(entry||""))albumMedalsCheck()});
/* a set completed gives its section medal (beside Hear the set's story) */
on("album.setDone",function(id){var x=albumSets().filter(function(y){return y.s.id===id})[0];if(x)albumStampAdd("medal:set:"+id,{kind:"set",s:x.s,entry:"medal:set:"+id})});
on("route.completed",function(id){var r=rtRoute(id);if(r)albumStampAdd("route:"+id,{kind:"route",r:r,entry:"route:"+id})});
/* Fun hears a new route stamp or medal named, once the mascot is quiet (never over a line; Expert: no stickers, no line) */
function albumStampLine(it){return nameIn(TXT(it.kind==="route"?"stamp_new":"medal_new"),"{0}",albumItemName(it))}
on("album.found",function(entry){if(!/^(route|medal):/.test(entry||"")||audienceNow()==="expert")return;var it=albumStamps().filter(function(x){return x.entry===entry})[0];if(!it)return;var t0=Date.now();
  (function w(){if(Date.now()-t0>12000)return;if(G.utter||G.recAudio||G.timer||G.on&&!G.paused&&ui.route){setTimeout(w,400);return}say(albumStampLine(it),function(){},function(){})})()});
/* the count over every set: soon places left out (they never block) */
function albumCount(){var all=0,got=0,fs=wallFinds();albumSets().forEach(function(x){var c=zoneSetState(x.set,P.found,fs);all+=c.all;got+=c.got});return{got:got,all:all}}
function albumSetOf(pred){return albumSets().filter(function(x){return x.items.some(pred)})[0]||null}
/* a stamp given (stampOf's entry): kept once, its sticker, and a set it completes said */
function albumStampAdd(entry,it){if(!entry||albumFound(entry))return false;var set=albumSetOf(function(q){return q===it||q.kind===it.kind&&(q.p&&it.p?q.p.id===it.p.id:q.f&&it.f?q.f.id===it.f.id:false)}),
    was=set?zoneSetState(set.set,P.found,wallFinds()).done:false;P.found.push(entry);
  /* round P10.7f: the stamp's sticker first, then album.found (a medal it completes queues its own sticker after it) */
  if(albumOn()&&D.app.album.sticker&&audienceNow()!=="expert")albumSticker(it);emit("album.found",entry);
  if(set&&!was&&zoneSetState(set.set,P.found,wallFinds()).done)emit("album.setDone",set.s.id);return true}
/* a place's stamp: once, when its card opens (never its Coming soon state) */
function albumFind(id){var p=id&&placeById(id);if(!p)return false;return albumStampAdd(stampOf({kind:"card",place:id,soon:!!p.soon}),{kind:"place",p:p})}
on("card.opened",function(why,place){if(place)albumFind(place)});
/* a detail's stamp: only when it is found on the wall (the hunt's hold or tap names the zone) */
function albumLook(zoneId){var f=zoneFindOf(wallFinds(),zoneId);if(!f)return false;return albumStampAdd(stampOf({kind:"look",zone:zoneId}),{kind:"find",f:f})}
/* the sticker: the item's tile, the words, the set's count; it leaves after 2.6 s (W's: back to the wall) */
function stickerHtml(it){var set=albumSetOf(function(q){return q.kind===it.kind&&(q.p&&it.p?q.p.id===it.p.id:q.f&&it.f?q.f.id===it.f.id:false)}),play=profileNow().style==="playful",c=set?zoneSetState(set.set,P.found,wallFinds()):null;
  // round P10.7: a route's stamp says "New stamp!" and its name; round P10.7f: a medal's "New medal!"
  var mark=albumIsMark(it);
  return'<div class="al-cel" role="status" aria-live="polite"'+(mark?' data-alcel="'+esc(it.entry)+'"':"")+'>'+compHtml("panel",{kind:"solid",html:albumStamp(it,"s")+'<span class="al-cel-tx"><small class="'+compCls("type",["eyebrow"])+'">'+TXH(mark?(it.kind==="route"?"stamp_eye":"medal_eye"):play?"album_new_fun":"album_new")+'</small><b>'+esc(mark?albumItemName(it):nameIn(TXT("album_found"),"{0}",albumItemName(it)))+'</b>'+
    (set?'<small>'+esc(fmt(TXT("album_in_set"),L(set.s.name),fmtNum(c.got),fmtNum(c.all)))+'</small>':"")+'</span>'})+'</div>'}
/* a sticker shown, or queued while another shows (a place, then the medals it completes: each its own 2.6 s) */
ui.stickerQ=[];
function albumSticker(it){if(ui.sticker&&Date.now()-ui.sticker.at<=2600){ui.stickerQ.push(it);return}ui.sticker={it:it,at:Date.now()};stickerPaint();feedback("collect")}
function stickerNext(){ui.sticker=null;var o2=ph.querySelector(".al-cel");if(o2)o2.remove();var nx=ui.stickerQ.shift();if(nx)albumSticker(nx)}
function stickerPaint(){var o=ph.querySelector(".al-cel");if(o)o.remove();var s=ui.sticker;if(!s||Date.now()-s.at>2600){stickerNext();return}
  ph.insertAdjacentHTML("beforeend",stickerHtml(s.it));var el=ph.querySelector(".al-cel");if(motionOf("transition")==="play"&&el.animate)el.animate([{opacity:0,translate:"0 -12px"},{opacity:1,translate:"0 0"}],{duration:motionMs("fade"),easing:motionEase("out")});
  clearTimeout(ui.stickerT);ui.stickerT=setTimeout(stickerNext,2600-(Date.now()-s.at))}
on("renderPhone.after",function(){if(ui.sticker)stickerPaint()});
/* a set's story: its words for the visitor (empty: no story) */
function albumStory(z){return z&&z.story?String(L(z.story)||"").trim():""}
/* the album screen: a panel per set, its tiles; a completed set with a story offers Hear the set's story (a line in place once heard) */
function albumHtml(){var play=profileNow().style==="playful",c=albumCount(),fs=wallFinds();
  var tile=function(it){var got=albumItemGot(it);return'<div class="al-tile'+(got?" got":"")+(it.kind==="find"?" al-tile--find":"")+'">'+albumStamp(it,"m")+'<small>'+esc(got||it.kind==="find"?albumItemName(it):L(wallCat(it.p).name))+'</small></div>'};
  return'<div class="you al"><div class="xp-h"><div><b class="'+compCls("type",["display"])+'">'+TXH("album_title")+'</b><small class="'+compCls("type",["caption"])+'">'+esc(fmt(TXT(play?"album_count_fun":"album_count"),fmtNum(c.got),fmtNum(c.all)))+'</small></div>'+compHtml("iconButton",{icon:"close",aria:TXT("close"),attrs:' data-album="close"'})+'</div>'+
    '<p class="al-intro">'+TXH("album_intro")+'</p>'+pipe("album.top","")+albumStampsPanel()+albumSets().map(function(x){var st=zoneSetState(x.set,P.found,fs),story=st.done?albumStory(x.s):"",told=story&&ui.alStory===x.s.id;
      return compHtml("panel",{kind:"solid",attrs:' data-alset="'+x.s.id+'"'+(st.done?' data-aldone="1"':""),html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+esc(L(x.s.name))+'</b>'+
        (told?'<p class="al-story">'+esc(story)+'</p>':"")+'</div>'+compHtml("badge",{text:st.done?TXT("al_set_done"):fmt(TXT("album_n_of"),fmtNum(st.got),fmtNum(st.all))})+'</div>'+
        (story&&!told?compHtml("button",{label:TXT("al_story"),kind:"tonal",size:"s",icon:"play",attrs:' data-alstory="'+x.s.id+'"'}):"")+
        '<div class="al-grid">'+x.items.map(tile).join("")+'</div>'})}).join("")+'</div>'}
/* the album's first panel: the stamps (each route's, each medal's, each set's), "n of m"; a locked medal's tile says its hint */
function albumStampsPanel(){var s=albumStamps(),c=albumStampCount();if(!s.length)return"";
  return compHtml("panel",{kind:"solid",attrs:' data-alset="stamps"',html:'<div class="al-head"><div><b class="'+compCls("type",["title"])+'">'+TXH("stamps_title")+'</b></div>'+compHtml("badge",{text:fmt(TXT("album_n_of"),fmtNum(c.got),fmtNum(c.all))})+'</div>'+
    '<div class="al-grid">'+s.map(function(it){var got=albumItemGot(it);return'<div class="al-tile al-tile--stamp'+(got?" got":"")+'" data-alstamp="'+esc(it.entry)+'">'+albumStamp(it,"m")+'<small>'+esc(got||it.kind!=="medal"?albumItemName(it):L(it.m.hint))+'</small></div>'}).join("")+'</div>'})}
/* Hear the set's story: Azu tells it, and it stays written under the set's name */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-alstory]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var z=zoneById(b.dataset.alstory),t=albumStory(z);if(!t)return;
  ui.alStory=z.id;emit("album.story",z.id);stopSpeech();say(t,function(){},function(){});renderPhone(false)},true);
/* the voice registry (round P10.7): Fun's line naming each new route stamp or medal (Expert: no stickers, no line) */
on("voice.lines",function(V){V.auds(function(a){if(a!=="fun")return;albumStamps().forEach(function(it){V.add("screen/album","The album · a new "+(it.kind==="route"?"stamp":"medal")+": "+wordIn(it.kind==="route"?it.r.name:it.kind==="medal"?it.m.name:it.s.name,"en")+" (Fun)",albumStampLine(it))})})});
screenDef("album",{name:"The album",draw:albumHtml});
on("renderPhone.after",function(){ph.classList.toggle("on-album",ui.view==="album")});
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest('[data-album]');if(!b)return;e.stopPropagation();feedback("tap");if(b.dataset.album==="close")back();else{goScreen("album");renderPhone(false)}},true);
on("modelSig.before",function(cx){if(!sigWant(/^@D\.app\.album/))return;var un=viewAs("album"),keep=P.found;P.found=["castle_hill"];try{cx.album=albumHtml()+"#on:"+albumOn()+"#c:"+JSON.stringify(albumCount())}finally{P.found=keep;un()}});on("modelSig.sig",function(s,cx){return s+(cx.album||"")});
/* ----- the Editor: Experiences › 6.2 Games › Medals (round P10.7f, study _4.7 §6.8: an accordion edited in place) ----- */
/* the facets a medal may count, each with its values (the same lists the places pick from) */
var MEDAL_FACETS=[["category","Category"],["fate","1755 fate"],["today","Today"],["people","Person"],["style","Style"],["era","Era"],["fn","Function"],["interest","Interest"],["motif","Motif"]];
function medalFacetValues(f){var t=function(k){return termsOf(k).map(function(x){return[x.id,L(x.name)]})};
  return f==="category"?D.wall.cats.map(function(c){return[c.key,L(c.name)]}):f==="fate"?FATES.map(function(k){return[k,TXT("find_"+k)]}):f==="today"?[["standing","Still standing"]]:
    f==="people"?t("person"):f==="style"?t("style"):f==="era"?t("era"):f==="fn"?t("function"):f==="interest"?wallInterests().map(function(x){return[x.id,L(x.name)]}):f==="motif"?t("motif"):[]}
/* a medal's rule in words ("See 2 places · 1755 fate: Lost") */
function medalRuleWords(m){if(m.of==="routes")return"Complete "+m.count+(+m.count===1?" route":" routes");if(m.of==="finds")return"Find "+m.count+" details on the wall";
  var v=(medalFacetValues(m.facet).filter(function(x){return x[0]===m.value})[0]||[])[1]||m.value,fn=(MEDAL_FACETS.filter(function(x){return x[0]===m.facet})[0]||[])[1];
  return"See "+(m.count==="all"?"every place":m.count+(+m.count===1?" place":" places"))+(m.facet?" · "+fn+": "+v:" with a story")}
/* the passive checks (§6.8): an easy medal, an unearnable one, one too far for a visit */
function medalChecks(m,places){if(m.of!=="places")return[];var av=medalAvail(m,places).length,need=medalNeed(m,places),out=[];
  if(!av)out.push("no place with a card gives it: it can never be earned");else if(need>av)out.push("its count ("+need+") is more than its places ("+av+")");
  else if(av===1)out.push("earned by one place only: an easy medal");if(m.count==="all"&&av>10)out.push("All needs "+av+" places: too far for one visit? Try a count");return out}
function medalsLine(){var n=(D.wall.medals||[]).length;return{sub:n+" medals · each a facet, a value and a count · and the album's "+albumSets().length+" sets",count:n+(n===1?" medal":" medals")}}
function medalsRows(){var places=sgPlaces(),icons=["route","sparkle","church","crown","gone","check","tower","star","eye","landmark","search","flag","heart","compass","anchor","crack"];
  var h=rowRo("Kind","The album's medals (not a game: the prizes the games and the visit give)","Each medal is one rule over the places' facts (Places › 3.3.1), the finds or the routes: a facet, a value and a count. Earned once, kept on the phone; Playful's album shows them on its first panel, a locked one as a silhouette with its hint; Expert sees a plain count in You. Unity: MedalEntry, MedalRule (PROPOSED).");
  (D.wall.medals||[]).forEach(function(m,i){var P0="D.wall.medals."+i,av=medalAvail(m,places),chk=medalChecks(m,places);
    h+=fo("md:"+m.id,'<b>'+esc(L(m.name))+'</b> <span class="sub">· '+esc(medalRuleWords(m))+(m.of==="places"?' · earnable: '+medalNeed(m,places)+' of '+av.length+(av.length===1?' place':' places'):"")+'</span>'+(chk.length?' <span class="tagchip">check</span>':""),null,function(){
      return row("Its name",kWords(m.name,function(c){return'data-mdname="'+i+'|'+c+'" aria-label="'+esc("The medal's name ("+c+")")+'"'}),"Its name in the album and on the sticker (every language).")+
        row("Icon",psel(P0+".icon",icons.map(function(k){return[k,k]})),"Its symbol (App › 1.2's icons), in the accent once earned.")+
        row("Counts",pseg(P0+".of",["places","finds","routes"],["Places seen","Finds found","Routes completed"]),"What counts: a place's card opened, a find found on the wall, a route walked to its end.")+
        (m.of==="places"?row("Facet",psel(P0+".facet",[["","Any place"]].concat(MEDAL_FACETS)),"Which fact the places share (the same facts the suggestions and Explore's filters read).",true)+
          (m.facet?row("Value",psel(P0+".value",medalFacetValues(m.facet)),"The value they share: "+(av.length?av.map(function(id){return L(placeById(id).name)}).join(", "):"no place with a card has it yet")+".",true):""):"")+
        row("How many",psel(P0+".count",(m.of==="places"?[["all","All"]]:[]).concat([1,2,3,4,5,6,8,10].map(function(n){return[String(n),String(n)]}))),"A number, or All (every place with a card that holds the value).")+
        row("Locked hint",kWords(m.hint,function(c){return'data-mdhint="'+i+'|'+c+'" aria-label="'+esc("The locked hint ("+c+")")+'"'},{kind:"optional"}),"What the locked medal says in the album (\"See 2 places the earthquake took\").")+
        (chk.length?note(esc(L(m.name))+": "+chk.join("; ")+".","warn"):"")+
        '<div class="btnrow"><button class="del" type="button" data-mddel="'+i+'">Remove</button></div>'},3)});
  h+='<div class="btnrow"><button class="ubtn sm" type="button" data-mdadd="1">+ Add a medal</button></div>'+
    rowRo("Section medals",albumSets().map(function(x){return L(x.s.name)}).join(" · "),"The album's sets are the section medals (one source: Places › Zones' sections): completing a set gives its medal, beside Hear the set's story.");
  return h+ownbar("ap:medals")+ownPanels("ap:medals")}
ed.addEventListener("input",function(e){var t=e.target,k=t.dataset&&(t.dataset.mdname||t.dataset.mdhint);if(!k)return;e.stopImmediatePropagation();var q=k.split("|"),m=D.wall.medals[+q[0]];if(!m)return;kWordSet(t.dataset.mdname?m.name:m.hint,q[1],t.value)},true);
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-mdadd],[data-mddel]");if(!b)return;e.stopPropagation();
  if(b.dataset.mdadd){var id=nid("medal");D.wall.medals.push({id:id,name:T("New medal","Nova medalha"),icon:"star",of:"places",facet:"category",value:(D.wall.cats[0]||{}).key||"",count:1,hint:T("","")});ui.op["md:"+id]=true}
  else D.wall.medals.splice(+b.dataset.mddel,1);renderAll(true)},true);
/* each row's demo: the album, its first panel */
rowDemos(function(key){if(/^D\.wall\.medals\./.test(key))return{view:"album",ring:'[data-alset="stamps"]'}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("album.stamp",{cls:"remark",priority:8,pace:"own",name:"A new stamp named aloud (Fun, once the mascot is quiet)",node:"1.9.2",unity:"AlbumStampRule"});
