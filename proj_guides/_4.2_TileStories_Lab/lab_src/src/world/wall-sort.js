/* The timeline sort (round P10.7, call 140; study _4.5 G5, §5.1 "The end"; EDITOR_INDEX 6.0, 6.2). Unity (PROPOSED): TimelineSort (a
   MonoBehaviour over the Main screen) with SortPlan (plain C#, world/game-plan.js's rules); the strip a UI Toolkit drag list, then the
   fly-back in world space (each card a quad flying to its place on the wall); a WallGame asset of kind Sort.
   - Its cards come by themselves from the places' Timeline blocks (Places › the POI › Card: each block's events; a card's words are the
     event's, edited in place on 6.2 or on the block, one set of words): one card a stop ("1580s · The Torreão rises"), then topped up to
     the visitor's count, never two of one era. Fun: 4 cards, each with its picture; Expert: 6, with 1755 and the Pombaline years.
   - Uncertain dates ("c. 1500", "1580s") are spans: cards whose spans meet are one era, right in either order (parseDate, sortJudge).
   - The strip: the cards as a list, the oldest at the top; a tap on two cards swaps them, or a drag drops one on another; Check. A try
     marks the cards in place; 3 tries, then the answer (the cards slide into order, each with its date).
   - The fly-back: in time order, the view goes to each card's place and the card flies there from the strip; the wall keeps the timeline
     drawn on it (a line through the places, each its date); Reduce Motion and Calm: the cards fade and the dates fade in.
   - Along a route (6.2's On a route): each stop gives its card (a small card at the phone's top), and the sort is the route's end; the
     quiz rally's finale, when there is one, comes first.
   - Ways in: Explore's Games, the ✦ menu, 6.2's Try.
   State: D.wall.games (the sort: on a route, Shown), ui.sort (playing: the deck, the strip's order, the tries, the pick, the phase). */
D.wall.games.push({id:"timeline",kind:"sort",name:T("The timeline sort","Ordena a linha do tempo"),shown:"all",route:"off"});
ui.sort=null;
COMP["exp:sort"]=["Experiences","Games › The timeline sort"];
["sort_start"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the view's glide to a card's place and the card's flight to it (s) */
var SORT_FLY={glide_s:0.45,fly_s:0.6};
function sortGame(){return D.wall.games.filter(function(g){return g.kind==="sort"})[0]||null}
/* a place's Timeline events as cards: only the place that owns its card (two places sharing a stand-in card: the one whose point it is) */
function sortEvents(pid){var p=placeById(pid);if(!p||p.soon||!p.card||!POINTS[p.card]&&p.card!=="painting")return[];var own=pointPlace(p.card)||p;if(own.id!==p.id)return[];
  var tl=(pointOf(p.card).card||[]).filter(function(b){return b.kind==="timeline"})[0];if(!tl)return[];var ev=kindWords(tl).events||[];
  return ev.map(function(e,i){return{id:p.id+"|"+i,place:p.id,date:String(e[0]),text:L(e[1]),words:e[1],pic:e[2]?mediaSrc(e[2]):"",block:tl.id}})}
/* the wall's places that give cards, in wall order (a sort on its own door: each a "stop") */
function sortPlaces(){return D.wall.pois.filter(function(p){return sortEvents(p.id).length}).sort(function(a,b){return a.pos.x-b.pos.x}).map(function(p){return p.id})}
function sortDeckOf(places,aud){var f=sortFormOf(aud||audienceNow());return sortDeck(places.map(sortEvents),{n:f.n,pics:f.pics,must:f.must})}
function sortPlayable(){var g=sortGame();return LAB.wall==="lisbon"&&!!g&&huntShownFor(g,audienceNow())&&sortDeckOf(sortPlaces()).length>=3}
function sortOn(){return!!ui.sort}

/* ----- start: o {route: the route playing (its end), places: the stops played} ----- */
function sortStart(why,o){o=o||{};if(!sortPlayable())return false;var places=o.places&&o.places.length?o.places:sortPlaces(),deck=sortDeckOf(places);if(deck.length<3)return false;
  if(ui.hunt)huntEnd("the sort",true);if(ui.rally)rallyEnd("the sort",true);if(ui.quest)questEnd("the sort",true);if(ui.puzzle)puzzleEnd("the sort",true);
  if(!o.route){if(G.on)stopTour();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute("the sort")}tapClose();if(ui.wl&&ui.wl.phase)wlClose("the sort");ph.querySelectorAll(".srt-end,.srt-got").forEach(function(x){x.remove()});
  if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderPhone(false);
  ui.sort={g:sortGame(),deck:deck,order:sortShuffle(deck),tries:0,sel:null,phase:"sort",right:null,o:o,why:why||"",t0:Date.now()};var X=ui.sort;
  if(typeof gdLog==="function")gdLog("event","the timeline sort starts ("+(why||"")+"): "+deck.map(function(c){return c.date}).join(", "));emit("sort.started",why||"",deck.length);
  sortPaint();stopSpeech();say((o.route?TXT("sort_finale")+" ":"")+fmt(TXT("sort_start"),fmtNum(deck.length)),function(){},function(){});return true}
/* the card: the eyebrow (the try), what to do, the strip (the oldest end marked), Check; after a try each card's mark */
function sortCardHtml(){var X=ui.sort,big=["l","xl"].indexOf(profileNow().text)>=0,shown=X.phase!=="sort",fun=sortFormOf(audienceNow()).pics;
  var eye=X.phase==="answer"?TXT("sort_eye_answer"):X.phase==="right"||X.phase==="fly"?TXT("sort_eye_right"):fmt(TXT("sort_eye"),fmtNum(Math.min(X.tries+1,SORT_RULES.tries)),fmtNum(SORT_RULES.tries));
  var cards=X.order.map(function(c,i){var mk=X.right?X.right[i]:null,cls="srt-c"+(X.sel===i?" is-sel":"")+(mk===true?" ok":mk===false?" no":"")+(fun&&c.pic?" srt-c--pic":"");
    return'<li class="srt-slot"><button type="button" class="'+cls+'" data-srt="card" data-srti="'+i+'" aria-pressed="'+(X.sel===i)+'" aria-label="'+esc((i+1)+". "+c.text+(shown||mk?" · "+c.date:""))+'"'+(shown?" disabled":"")+'>'+
      (fun&&c.pic?'<span class="srt-pic" style="background-image:url('+esc(c.pic)+')"></span>':"")+'<span class="srt-tx">'+esc(c.text)+'</span>'+(shown||mk===true?'<b class="srt-date">'+esc(c.date)+'</b>':"")+
      (mk===true?'<span class="srt-mk">'+uiIcon("check")+'</span>':"")+'</button></li>'}).join("");
  return compHtml("panel",{kind:"solid",hook:"srt-card rt-offer"+(big?" srt-card--l":""),attrs:' role="dialog" aria-label="'+esc(L(X.g.name))+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(eye)+'</small>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-srt="stop"'})+'</div>'+
    '<p class="hunt-q">'+esc(X.phase==="sort"?TXT("sort_words"):X.phase==="answer"?TXT("sort_answer"):TXT("sort_right"))+'</p>'+
    '<p class="srt-end-l" aria-hidden="true">'+TXH("sort_oldest")+'</p><ol class="srt-strip">'+cards+'</ol><p class="srt-end-l" aria-hidden="true">'+TXH("sort_newest")+'</p>'+
    (X.phase==="sort"?'<div class="hunt-acts">'+compHtml("button",{label:TXT("sort_check"),kind:"main",size:"s",icon:"check",attrs:' data-srt="check"'})+'</div>':"")})}
function sortPaint(){ph.querySelectorAll(".srt-card").forEach(function(x){x.remove()});var X=ui.sort;ph.classList.toggle("srt-on",!!X);if(!X||ui.view!=="main"||X.phase==="fly"||X.phase==="end")return;
  var w=document.createElement("div");w.innerHTML=sortCardHtml();var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
on("renderPhone.after",function(){if(ui.sort)sortPaint()});on("profileChanged",function(){if(ui.sort)sortPaint()});
/* two cards swapped (a tap on each, or a drop of one on the other) */
function sortSwap(i,j){var X=ui.sort;if(!X||X.phase!=="sort"||i===j||i<0||j<0)return;var o=X.order,t=o[i];o[i]=o[j];o[j]=t;X.sel=null;X.right=null;emit("sort.swapped",i,j);sortPaint()}
function sortPick(i){var X=ui.sort;if(!X||X.phase!=="sort")return;if(X.sel==null){X.sel=i;sortPaint();return}if(X.sel===i){X.sel=null;sortPaint();return}sortSwap(X.sel,i)}
/* Check: a try judged; right, again (the cards in place marked), or the answer after the last try */
function sortCheck(){var X=ui.sort;if(!X||X.phase!=="sort")return;X.tries++;X.sel=null;var res=sortJudge(X.order),nx=sortNext(res.ok,X.tries);X.right=res.right;emit("sort.tried",X.tries,res.ok);
  if(typeof gdLog==="function")gdLog("event","the timeline sort: try "+X.tries+" "+(res.ok?"right":res.right.filter(Boolean).length+" of "+res.right.length+" in place"));
  if(nx==="again"){sortPaint();azReact("r-blush",700,"big");stopSpeech();say(TXT("sort_again"),function(){},function(){});return}
  X.phase=nx;if(nx==="answer")X.order=X.deck.slice();X.right=X.order.map(function(){return true});if(nx==="right"){azCelebrate("the timeline sort: in order");haptic()}sortPaint();
  gameSay(TXT(nx==="right"?"sort_right":"sort_answer"),function(){if(ui.sort===X)setTimeout(function(){if(ui.sort===X)sortFly()},700)})}
/* the fly-back, in time order: for each card the view glides to its place (Lab: the camera's pose, as a route's link glides the photo;
   in AR the visitor sees the places in view), then the card flies from the strip to it, shrinking into its date; Reduce Motion and Calm:
   the view moves at once and the card fades, its date fading in on the wall */
function sortFly(){var X=ui.sort;if(!X)return;var rects=[].map.call(ph.querySelectorAll(".srt-card .srt-c"),function(b){return phRect(b)});X.phase="fly";X.flyAt=performance.now();X.landed=0;X.lit={};sortPaint();emit("sort.fly");
  var still=motionOf("transition")!=="play"||motionCalm(),n=X.deck.length,step=(SORT_FLY.glide_s+SORT_FLY.fly_s)*1000;stopSpeech();say(TXT("sort_fly"),function(){},function(){});
  X.deck.forEach(function(c,k){setTimeout(function(){if(ui.sort!==X)return;var i=X.order.indexOf(c),r=rects[i],p=placeById(c.place);sortGlide(p.id,still);
    setTimeout(function(){if(ui.sort!==X)return;X.lit[k]=performance.now();var s=worldToScreen(p.pos.x,p.pos.y),d=document.createElement("div");d.className="srt-fly"+(still?" still":"");d.setAttribute("aria-hidden","true");d.textContent=c.date;
      if(r){d.style.left=r.l+"px";d.style.top=r.t+"px";d.style.width=r.w+"px";d.style.height=r.h+"px";ph.appendChild(d)}
      var done=function(){d.remove();X.landed++;emit("sort.landed",c.place,k);worldKick()},f=still?[{opacity:1},{opacity:0}]:[{translate:"0 0",scale:"1",opacity:1},{translate:(s.x-r.l-r.w/2)+"px "+(s.y-r.t-r.h/2)+"px",scale:"0.3",opacity:0.3}];
      if(r&&d.animate){var a=d.animate(f,{duration:still?motionMs("fade")||1:SORT_FLY.fly_s*1000,easing:motionEase("out"),fill:"forwards"});a.onfinish=done}else done();worldKick()},still?0:SORT_FLY.glide_s*1000)},k*step)});
  setTimeout(function(){if(ui.sort===X)sortDone()},n*step+900);worldKick()}
/* the view to a place: the camera's pose glides there (Lab only: rtPoseOf, as a route's link); still: at once */
function sortGlide(id,still){var to=rtPoseOf(id),from={x:ui.camX,y:ui.camY},t0=performance.now(),ms=SORT_FLY.glide_s*1000;if(still||!ms){ui.camX=to.x;ui.camY=to.y;camPaint();return}
  (function f(){var k=Math.min(1,(performance.now()-t0)/ms),e=k<0.5?2*k*k:1-Math.pow(-2*k+2,2)/2;ui.camX=from.x+(to.x-from.x)*e;ui.camY=from.y+(to.y-from.y)*e;camPaint();if(k<1)requestAnimationFrame(f)})()}
/* after the fly: the view steps back so the whole timeline drawn on the wall shows (Lab: the camera, as the quest's show); on its own,
   the end card; a route's end goes on to What next? */
function sortDone(){var X=ui.sort;X.phase="end";ui.camZoom=camZoomClamp(1);ui.camX=0.5;camPaint();worldKick();emit("sort.done",X.tries,X.right&&X.right.every(Boolean));var R0=X.o&&X.o.route;stopSpeech();
  if(R0){gameSay(TXT("sort_end"),function(){if(ui.sort===X)sortEnd("the route goes on",true);if(ui.route===R0&&!rtAfterStop(R0))rtTourEnd()});return}
  sortEndCard();say(TXT("sort_end"),function(){},function(){})}
function sortEndCard(){var X=ui.sort;ph.querySelectorAll(".srt-end").forEach(function(x){x.remove()});var w=document.createElement("div");
  w.innerHTML=compHtml("panel",{kind:"solid",hook:"srt-end rt-offer",attrs:' role="dialog" aria-label="'+esc(L(X.g.name))+'"',html:'<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(L(X.g.name))+'</small>'+
    compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-srte="done"'})+'</div><p class="hunt-q">'+TXH("sort_end")+'</p><div class="hunt-acts">'+
    compHtml("button",{label:TXT("pz_again"),kind:"tonal",size:"s",attrs:' data-srte="again"'})+compHtml("button",{label:TXT("pz_done"),kind:"main",size:"s",attrs:' data-srte="done"'})+'</div>'});var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
function sortEnd(why,quiet){var X=ui.sort;if(!X)return;ui.sort=null;ph.classList.remove("srt-on");ph.querySelectorAll(".srt-card,.srt-fly,.srt-end").forEach(function(x){x.remove()});if(!quiet)stopSpeech();emit("sort.ended",why||"");worldKick()}
on("renderPhone.after",function(){var X=ui.sort;if(X&&X.phase==="end"&&!(X.o&&X.o.route)&&!ph.querySelector(".srt-end")&&ui.view==="main")sortEndCard()});
/* ----- the taps and the drag (a card dropped on another swaps them) ----- */
var SORT_DRAG=null;
ph.addEventListener("pointerdown",function(e){var b=e.target.closest&&e.target.closest('.srt-c[data-srt="card"]');if(!b||!ui.sort||ui.sort.phase!=="sort")return;SORT_DRAG={i:+b.dataset.srti,x:e.clientX,y:e.clientY,b:b,moved:false}},true);
ph.addEventListener("pointermove",function(e){var D0=SORT_DRAG;if(!D0)return;var dx=e.clientX-D0.x,dy=e.clientY-D0.y;if(!D0.moved&&Math.hypot(dx,dy)<8)return;D0.moved=true;var q=ph.getBoundingClientRect().width/ph.offsetWidth;D0.b.classList.add("is-drag");D0.b.style.translate=(dx/q)+"px "+(dy/q)+"px"},true);
ph.addEventListener("pointerup",function(e){var D0=SORT_DRAG;SORT_DRAG=null;if(!D0||!D0.moved)return;D0.b.style.translate="";D0.b.classList.remove("is-drag");D0.b.style.pointerEvents="none";var t=document.elementFromPoint(e.clientX,e.clientY);D0.b.style.pointerEvents="";
  var to=t&&t.closest&&t.closest('.srt-c[data-srt="card"]');ui.sortDragged=Date.now();if(to)sortSwap(D0.i,+to.dataset.srti);else sortPaint()},true);
ph.addEventListener("click",function(e){var X=ui.sort,b=e.target.closest&&e.target.closest("[data-srt],[data-srte]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");
  if(b.dataset.srte){var keep=X&&X.why;sortEnd("the end card",true);if(b.dataset.srte==="again")sortStart(keep||"Play again");return}if(!X)return;var k=b.dataset.srt;
  if(k==="stop"){var R0=X.o&&X.o.route;sortEnd("the visitor stopped it");if(R0&&ui.route===R0&&!rtAfterStop(R0))rtTourEnd();return}if(k==="check")sortCheck();else if(k==="card"&&Date.now()-(ui.sortDragged||0)>300)sortPick(+b.dataset.srti)},true);
/* ----- the wall: the timeline built, drawn once the cards land (a line through the places in time order, each its date); Reduce Motion:
   the dates fade in, one after the other ----- */
on("world.drawOver",function(e){var X=ui.sort;if(!X||(X.phase!=="fly"&&X.phase!=="end")||LAB.wall!=="lisbon")return;var x=e.ctx,u=1/e.sc,col=themeVar("--ts-wall-mark"),ink=c32(WALL_ART.white,1),busy=false;x.save();
  var now=performance.now(),pts=X.deck.map(function(c,k){var p=placeById(c.place),l=(X.lit||{})[k],a=l?Math.max(0,Math.min(1,(now-l)/1000/SORT_FLY.fly_s)):0;if(a<1)busy=true;return{x:p.pos.x,y:p.pos.y,a:a,d:c.date}});
  x.strokeStyle=col;x.lineWidth=3*u;x.setLineDash([7*u,5*u]);for(var k=1;k<pts.length;k++){if(!pts[k].a)break;x.globalAlpha=pts[k].a;x.beginPath();x.moveTo(pts[k-1].x,pts[k-1].y);x.lineTo(pts[k].x,pts[k].y);x.stroke()}x.setLineDash([]);
  x.font="700 "+(12*u)+"px "+themeVar("--ts-font-body");x.textBaseline="bottom";pts.forEach(function(q,k){if(!q.a)return;x.globalAlpha=q.a;x.fillStyle=col;x.beginPath();x.arc(q.x,q.y,6*u,0,Math.PI*2);x.fill();
    x.lineWidth=3*u;x.strokeStyle=c32(WALL_ART.night,0.85);var s=fmtNum(k+1)+". "+q.d;x.strokeText(s,q.x+8*u,q.y-6*u);x.fillStyle=ink;x.fillText(s,q.x+8*u,q.y-6*u)});x.restore();if(busy)WORLD.busy=true});
on("wall.picture",function(){return ui.sort?true:undefined});

/* ----- along a route: each stop gives its card (shown at the phone's top), the sort is its end (after the rally's finale) ----- */
on("route.stop",function(k){var g=sortGame(),R=ui.route;if(!g||g.route!=="finale"||!R||!sortPlayable())return;var seen=R.srtSeen||(R.srtSeen=[]),pl=R.stops[k].place;if(seen.indexOf(pl)<0)seen.push(pl);
  var f=sortFormOf(audienceNow()),cards=sortDeck(seen.map(sortEvents),{n:99,pics:f.pics}),c=cards.filter(function(x){return x.stop===seen.indexOf(pl)})[0];if(!c)return;(R.srtGot=R.srtGot||[]).push(c.id);emit("sort.card",c.id);
  ui.srtGot={c:c,at:Date.now()};sortGotShow(true)});
/* the card a stop gave, at the phone's top for a moment (drawn again after each redraw of the phone, as the album's sticker) */
ui.srtGot=null;
function sortGotShow(arrive){var G0=ui.srtGot;ph.querySelectorAll(".srt-got").forEach(function(x){x.remove()});if(!G0||Date.now()-G0.at>2600){ui.srtGot=null;return}var c=G0.c,d=document.createElement("div");d.className="srt-got";d.setAttribute("role","status");
  d.innerHTML=compHtml("panel",{kind:"solid",html:(c.pic&&sortFormOf(audienceNow()).pics?'<span class="srt-pic" style="background-image:url('+esc(c.pic)+')"></span>':"")+'<span class="al-cel-tx"><small class="'+compCls("type",["eyebrow"])+'">'+TXH("sort_card")+'</small><b>'+esc(c.date+" · "+c.text)+'</b></span>'});
  ph.appendChild(d);if(arrive&&motionOf("transition")==="play"&&d.animate)d.animate([{opacity:0,translate:"0 -12px"},{opacity:1,translate:"0 0"}],{duration:motionMs("fade"),easing:motionEase("out")});
  clearTimeout(ui.srtGotT);ui.srtGotT=setTimeout(function(){ui.srtGot=null;ph.querySelectorAll(".srt-got").forEach(function(x){x.remove()})},2600-(Date.now()-G0.at))}
on("renderPhone.after",function(){if(ui.srtGot)sortGotShow(false)});
on("route.afterStop",function(R,nx){var g=sortGame();if(!g||g.route!=="finale"||nx||R.srtDone||ui.sort||ui.rally||!sortPlayable())return;if(typeof rallyWants==="function"&&rallyWants(R,nx))return;
  R.srtDone=true;return sortStart("the route's end",{route:R,places:R.srtSeen||[]})?true:undefined});

/* ----- the ways in: Explore's Games, the ✦ menu ----- */
on("explore.games",function(rows){if(!sortPlayable())return rows;return rows.concat([{lead:{icon:"clock"},title:L(sortGame().name),line:fmt(TXT("sort_row_line"),fmtNum(sortDeckOf(sortPlaces()).length)),trail:{chev:1},attrs:' data-xpgame="sort" tabindex="0"'}])});
on("game.go",function(k,why){if(k==="sort")return sortStart(why)});
on("gb.items",function(out){if(ui.stop!=="closed"||!sortPlayable()||ui.sort||G.on)return out;return out.concat(["sort"])});
on("gb.item",function(k){if(k==="sort")return{title:L(sortGame().name),line:fmt(TXT("sort_row_line"),fmtNum(sortDeckOf(sortPlaces()).length)),icon:"clock"}});
on("gb.go",function(k){if(k==="sort"){sortStart("the ✦ menu");return true}});

/* ----- the voice registry: the start (each audience's count), a route's end, again, the answer, right, the fly-back, the end ----- */
on("voice.lines",function(V){var O="world/wall-sort",g=sortGame();if(!g)return;V.auds(function(a){if(!huntShownFor(g,a))return;var who=" ("+(AUDN[a]||a)+")",n=sortDeckOf(sortPlaces(),a).length;
  V.add(O,"The timeline sort · the start, "+n+" cards"+who,fmt(TXT("sort_start"),fmtNum(n)));["finale","again","answer","right","fly","end"].forEach(function(k){V.add(O,"The timeline sort · "+k+who,TXT("sort_"+k))})})});

/* ----- the Editor: 6.0 › Games (the sort's rules), 6.2 › the timeline sort (its cards in place, on a route, Shown, Try) ----- */
on("exp.gamerules",function(h){return h+rowRo("The timeline sort's tries",SORT_RULES.tries+" tries, then the answer (the cards slide into order with their dates)","G5: a try marks the cards in place. A code declaration (SortRules, PROPOSED).")+
  rowRo("The timeline sort's cards","Fun "+SORT_RULES.fun.n+", each with its picture; Expert "+SORT_RULES.expert.n+", with 1755 and the Pombaline years (1756 to 1777); an approximate date spans "+TIME_RULES.approx+" years either side (the one date parser, The wall › Time), and cards of one era are right in either order","Uncertain dates are grouped into eras so the sort is fair. A code declaration.")});
GAME_EDIT.sort={line:function(g){var n=sortDeckOf(sortPlaces()).length;return{sub:"Automatic · from the timelines · "+n+" cards"+(g.route==="finale"?" · a route's end":""),count:n+(n===1?" card":" cards")}},rows:function(g){
  var G0="D.wall.games."+D.wall.games.indexOf(g),deck=sortDeckOf(sortPlaces()),ids=deck.map(function(c){return c.id});
  var h=rowRo("Kind","A timeline sort (G5)","The visitor puts the wall's moments in order on a strip; on the wall each card flies back to its place. Unity: a UI Toolkit drag list, then the fly-back in world space (PROPOSED).")+
    rowRo("Made from","Automatic · from the timelines: each place's Timeline block (Places › the POI › Card), "+sortPlaces().length+" places","A new event on a place's Timeline joins by itself. One card a stop; the visitor's count (6.0).")+
    note("Its cards for the scope bar's audience, in time order (each opened: its words in place, its date's era, its place). A card's words are its Timeline event's: edited here or on the block, one set of words.");
  deck.forEach(function(c,k){var e=parseDate(c.date);h+=fo("sc:"+c.id,fmtNum(k+1)+". "+esc(c.date)+" · "+esc(c.text)+' <span class="sub">· '+esc(rtName(c.place))+'</span>',null,function(){
    return row("Its words",kWords(c.words,function(l){return'aria-label="'+esc("The card's words ("+langNameEn(l)+")")+'"'},{rows:2}),"The Timeline event's words, in the scope bar's language: the card says them on the strip.")+
      rowRo("Its date",esc(c.date)+(e.approx?" · an era: "+e.lo+" to "+e.hi:" · "+e.lo),"From the event. An uncertain date is a span: cards whose spans meet are right in either order.")+
      refRow("Its place",rtName(c.place)+(c.pic?" · with its picture":""),'data-srgo="'+esc(c.place)+'"',"Edit in Places › the POI › Card ›","Where it flies back on the wall; its Timeline block holds the date and the picture.")},3)});
  return h+row("On a route",pseg(G0+".route",["off","finale"],["Off","At the route's end"]),"At the route's end: each stop gives its card (a small card at the phone's top), and the visitor sorts them as the route's finale (after the quiz rally's, when there is one). Off: it plays on its own door.")+
    refRow("Tries","from Shared rules (6.0 › Games): "+SORT_RULES.tries+", then the answer",'data-rlgo="rules"',"Open 6.0 ›","The rules every sort starts with.")+
    row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it (Explore's Games, the ✦ menu). Fun sorts 4 cards with pictures, Expert 6.")+
    row("Try",'<button class="del" type="button" data-srtry="1">Play the timeline sort</button>',"The sort on the phone now, for the scope bar's visitor.")+ownbar("exp:sort")+ownPanels("exp:sort")}};
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-srtry],[data-srgo]");if(!b)return;e.stopPropagation();e.preventDefault();
  if(b.dataset.srgo){var p=placeById(b.dataset.srgo);if(p&&POINTS[p.card])pointOpen(p.card);edGoNode("3.3.7");return}
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.sort)sortEnd("tried again",true);goScreen("main",{stop:"closed"});renderPhone(false);sortStart("the Editor's Try")},true);
rowDemos(function(key){var g=gameOfKey(key);if(g&&g.kind==="sort")return{wall:true,wait:0,act:function(){if(ui.sort)sortEnd("demo",true);goScreen("main",{stop:"closed"});renderPhone(false);sortStart("the Editor's demo")},ring:".srt-card|#camera"}});
/* ----- round Time 80 % (_4.8 G1): the fly-back joins the wall's time: the time control opens as the cards fly, and as each card lands the
   years sweep to its year (one date parser, world/time-plan.js), so the visitor sees the order of time on the track too; at the end the
   control closes and the wall goes home. Unity: SortPlan reads TimeRule.ParseDate, the fly-back drives TimeState ----- */
on("sort.fly",function(){if(axisOf("years")&&!ui.tc)tcShow({host:"menu"});if(ui.tc)ui.tc.by="journey"});
/* (round Time, part 3, G1) each card that lands stays on the track as a mark: a small card at its year, its order (its date and words for
   the screen reader), until the control closes */
on("sort.landed",function(place,k){var X=ui.sort,c=X&&X.deck[k],d=c&&parseDate(c.date);if(!d||!ui.tc)return;ui.tc.lastTouch=performance.now();
  ui.tc.lands=(ui.tc.lands||[]).concat([{y:d.y,n:k+1,label:c.date+" · "+(c.text||L((placeById(c.place)||{}).name))}]);tcGlide(Math.round(timeVOf("years",d.y)*1000)/1000,"journey")});
on("sort.done",function(){if(ui.tc&&!ui.tc.scene){tcHide();timeHome("home")}});
