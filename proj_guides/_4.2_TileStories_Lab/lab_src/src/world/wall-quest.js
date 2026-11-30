/* The story quest: Fun's "{name}'s lost tiles" (the mascot's name) (round P10.6, call 118 c; study _4.5 G8, §5.5; EDITOR_INDEX 6.2). Unity (PROPOSED): WallQuest (a
   MonoBehaviour over the Main screen: the beats, the clock) with QuestPlan (plain C#, world/game-plan.js) and its QuestClue list, each
   pointing at a find (FindRule) and its piece (SnapRule); a WallGame asset of kind Quest.
   - The opening: Azu sneezes and five tiles fly off the wall (each spins away from its place; Reduce Motion and Calm: they fade), and a
     gap stays where each was (Put the tiles back's cover patch, the detail faint through it).
   - The clues, in order: each a find (the hunt, world/wall-hunt.js, as its host: the ring held 1.2 s or a tap, the hint ladder to "I'll
     show you", the detail stamp), then that tile put back (world/wall-puzzle.js, one piece: the drag, the snap, the clink); each answer
     unlocks the next clue and a piece of the story (Azu says it). A find counts only as the clue shown (the story's order).
   - The end: a short show (each restored tile glints in turn along the wall; Azu celebrates), then the album's stamps (the five details
     found) on the end card, Open the album and Done.
   - Never stuck: the ladder ends on "I'll show you". Families: the roles (world/game-family.js) between the clues.
   - Ways in: Fun's Play on the wall's welcome offers the quest first and the hunt beside it; Explore's Games (first for Fun); the ✦ menu.
     Expert's quest ("The merchant's lost letter") is optional and comes later (6.2's TODO).
   State: D.wall.games (the quest: its clues in order, each a find with its clue line and its story line, its opening and ending), ui.quest
   (playing: the clue, the beat, the clues done, the stamps). */
/* its name follows the mascot's (Guide › 7.1 › Who › Name): {name} is filled where it shows (L, core/words.js nameFill) */
D.wall.games.push({id:"lost_tiles",kind:"quest",name:T("{name}'s lost tiles","Os azulejos perdidos do {name}"),shown:"fun",
  opening:T("Ah… ah… ACHOO! Oh no, my tiles! Five of them flew right off the wall! Will you help me put them back?","Ah… ah… ATCHIM! Ai não, os meus azulejos! Cinco saltaram da parede! Ajudas-me a pô-los no lugar?"),
  clues:[{find:"carriage",clue:T("The first tile I lost has wheels, and horses pull it. Where on the wall does it belong?","O primeiro azulejo que perdi tem rodas, e são cavalos que o puxam. Onde é que ele fica na parede?"),
      story:T("Long ago, a rich family climbed into their carriage up on the hill. They were off to the river!","Há muito tempo, uma família rica subiu para a carruagem lá no alto da colina. Iam a caminho do rio!")},
    {find:"fence",clue:T("Next one: wooden posts standing in the water, side by side. Can you find where they go?","A seguir: estacas de madeira dentro de água, lado a lado. Consegues encontrar onde ficam?"),
      story:T("Down at the river, boats were tied to posts like these, waiting for passengers.","Lá em baixo, no rio, os barcos ficavam presos a estacas como estas, à espera de passageiros.")},
    {find:"cross",clue:T("This tile has a stone cross, standing tall. Where did it fly from?","Este azulejo tem uma cruz de pedra, bem alta. De onde é que ela voou?"),
      story:T("On the way, the family stopped by the stone cross to wish for a safe trip.","Pelo caminho, a família parou junto à cruz de pedra para pedir uma boa viagem.")},
    {find:"dome",clue:T("Look for a round roof, like half an egg on top of a tower. That's where tile four lives!","Procura um telhado redondo, como meio ovo em cima de uma torre. É aí que mora o azulejo quatro!"),
      story:T("Ding, dong! The bells by the dome rang as the carriage rolled past.","Dlim, dlão! Os sinos junto à cúpula tocaram quando a carruagem passou.")},
    {find:"boatman",clue:T("Last one! Someone is rowing a little boat. Where is the river missing its tile?","O último! Alguém está a remar num barquinho. Onde é que falta o azulejo do rio?"),
      story:T("And a boatman rowed them across the Tagus. That's the story my five tiles tell together!","E um barqueiro levou-os a remar pelo Tejo. É esta a história que os meus cinco azulejos contam juntos!")}],
  ending:T("You did it! Every tile is back where it belongs. Look, the whole wall is shining for you!","Conseguiste! Todos os azulejos voltaram ao seu lugar. Olha, a parede inteira está a brilhar para ti!")});
ui.quest=null;
COMP["exp:quest"]=["Experiences","Games › The mascot's lost tiles"];
["quest_offer"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the opening's flight and the end's show (s); Reduce Motion and Calm: a fade, no spin */
var QUEST_FLY_S=1.1,QUEST_SHOW_S=2.4;
function questGame(){return D.wall.games.filter(function(g){return g.kind==="quest"})[0]||null}
/* the clues with their finds (a clue whose find is gone from the wall is left out) */
function questClues(g){g=g||questGame();var fs=wallFinds();return(g?g.clues:[]).map(function(c){var f=fs.filter(function(x){return x.id===c.find})[0];return f?{find:c.find,f:f,c:c}:null}).filter(Boolean)}
function questPlayable(){var g=questGame();return LAB.wall==="lisbon"&&!!g&&huntShownFor(g,audienceNow())&&questClues(g).length>0}
/* a clue's piece: a Fun-sized tile round its find's first zone, inside the wall */
function questPiece(k){var q=questClues()[k],m=zoneMid(q.f.home),s=puzzleFormOf("fun").size,pl=D.wall.plane,h=s/2;return{id:q.find,x:Math.max(h,Math.min(pl.w-h,m.x)),y:Math.max(h,Math.min(pl.h-h,m.y)),s:s}}
function questOn(){return!!ui.quest}

/* ----- start: the sneeze; the tiles fly off; then the first clue ----- */
function questStart(why){if(!questPlayable())return false;if(G.on)stopTour();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute("the quest");if(ui.hunt)huntEnd("the quest",true);if(ui.puzzle)puzzleEnd("the quest",true);tapClose();if(ui.wl&&ui.wl.phase)wlClose("the quest");
  ph.querySelectorAll(".qs-offer,.qs-end").forEach(function(x){x.remove()});if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderPhone(false);
  ph.classList.add("qs-on");var g=questGame(),cl=questClues(g);ui.quest={g:g,n:cl.length,i:0,done:{},phase:"sneeze",t0:Date.now(),why:why||"",stamps:[],found:[]};
  if(typeof gdLog==="function")gdLog("event","the quest “"+wordIn(g.name,"en")+"” starts ("+(why||"")+"): "+cl.length+" clues");emit("quest.started",why||"",cl.length);
  ui.camZoom=camZoomClamp(PZ_LAB_ZOOM);camPaint();renderPhone(false);questFly();if(typeof gesturePlay==="function")gesturePlay("shrug",{arrive:true,why:"the quest: the sneeze"});
  stopSpeech();var Q=ui.quest,first=function(){if(ui.quest===Q)questClue(0)},go=function(){if(ui.quest===Q&&Q.phase==="sneeze"&&firstAnswer("game.roles",first)!==true)questClue(0)},t0=Date.now();
  say(L(g.opening),function(){},function(){setTimeout(go,Math.max(0,QUEST_FLY_S*1000-(Date.now()-t0)))});return true}
/* the tiles fly: each a tile of the wall at its place on the screen, spinning away up and out (alternating sides); faded under Reduce
   Motion and Calm. Unity: each piece's quad on a short Timeline (a spin and an arc), the cover patch shown under it */
function questFly(){var calm=motionOf("transition")!=="play"||motionCalm(),ms=QUEST_FLY_S*1000;questClues().forEach(function(q,k){var p=questPiece(k),r=pzScreen(p);if(r.l+r.w<0||r.l>ph.offsetWidth||r.t+r.h<0||r.t>ph.offsetHeight)return;
  var d=document.createElement("div");d.className="qs-fly";d.setAttribute("aria-hidden","true");d.style.cssText=tapPicture(null,pzBox(p));d.style.left=r.l+"px";d.style.top=r.t+"px";d.style.width=r.w+"px";d.style.height=r.h+"px";ph.appendChild(d);
  var dx=(k%2?1:-1)*(60+20*k),f=calm?[{opacity:1},{opacity:0}]:[{translate:"0 0",rotate:"0deg",opacity:1},{translate:dx+"px "+(-140-15*k)+"px",rotate:(k%2?1:-1)*300+"deg",opacity:0}];
  if(d.animate){var a=d.animate(f,{duration:calm?motionMs("fade")||1:ms,delay:k*90,easing:motionEase("out"),fill:"forwards"});a.onfinish=function(){d.remove()}}else d.remove()});worldKick()}
/* clue k: the hunt as the host's, one find (shown as the lost tile's picture, its clue line said) */
function questClue(k){var Q=ui.quest;if(!Q)return;var cl=questClues(Q.g),q=cl[k];Q.i=k;Q.phase="find";emit("quest.clue",k,q.find);
  huntStart("the quest",{list:[{id:q.find,zones:[q.f.home.id],form:"crop"}],prompt:function(){return L(q.c.clue)},eye:function(){return fmt(TXT("quest_eye"),fmtNum(k+1),fmtNum(cl.length))},
    say:L(q.c.clue),onFound:function(it,zone,how){questFound(k,zone,how)}})}
/* found (by looking): "That's it!", then its tile floats in the tray to put back */
function questFound(k,zone,how){var Q=ui.quest;if(!Q)return;var cl=questClues(Q.g);if(!questAccepts(cl.map(function(c){return{find:c.find}}),k,cl[k].find))return;Q.found.push(cl[k].find);Q.phase="put";emit("quest.found",k,cl[k].find,how);
  var put=function(){if(ui.quest!==Q||Q.phase!=="put"||ui.puzzle)return;if(ui.sticker&&Date.now()-ui.sticker.at<2700){setTimeout(put,200);return}
    puzzleStart("the quest",{host:"quest",pieces:[questPiece(k)],say:false,eye:function(){return fmt(TXT("quest_eye"),fmtNum(k+1),fmtNum(cl.length))},words:TXT("quest_put"),onDone:function(){questPlaced(k)}})};
  stopSpeech();say(TXT("quest_found"),function(){},function(){put()})}
/* put back: its piece of the story, then (with the family's roles) Pass the phone!, then the next clue */
function questPlaced(k){var Q=ui.quest;if(!Q)return;var cl=questClues(Q.g);Q.done[cl[k].find]=true;Q.phase="story";emit("quest.placed",k,cl[k].find);azCelebrate("the quest: a tile back");
  var next=function(){if(ui.quest!==Q)return;var i=questNext(cl.map(function(c){return{find:c.find}}),Q.done);if(i<0){questShow();return}if(firstAnswer("game.between",k,cl.length,function(){if(ui.quest===Q)questClue(i)})!==true)questClue(i)};
  questStoryCard(L(cl[k].c.story));stopSpeech();var t0=Date.now();say(L(cl[k].c.story),function(){},function(){setTimeout(next,Math.max(0,1200-(Date.now()-t0)))})}
/* the story's piece, written while it is said (a caption over the wall: a muted phone, a screen reader) */
function questStoryCard(text){ph.querySelectorAll(".qs-story").forEach(function(x){x.remove()});if(!text)return;var w=document.createElement("div");
  w.innerHTML=compHtml("message",{form:"toast",text:text,role:"status",hook:"qs-story rt-offer"});var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
/* the end: the show (each tile glints in turn, Azu celebrates), then the stamps */
/* Lab-only: during the show the phone glides along the wall from its left end to its right, so each tile is seen as it glints (in AR the
   visitor sees the ones in view); Reduce Motion: it stays in the wall's middle */
function questGlide(Q){var t0=performance.now(),still=motionOf("transition")!=="play";ui.camZoom=camZoomClamp(1);if(still){ui.camX=0.5;camPaint();return}
  (function f(){if(ui.quest!==Q||Q.phase!=="show")return;var k=Math.min(1,(performance.now()-t0)/(QUEST_SHOW_S*1000));ui.camX=k<0.5?2*k*k:1-Math.pow(-2*k+2,2)/2;camPaint();if(k<1)requestAnimationFrame(f)})()}
function questShow(){var Q=ui.quest;Q.phase="show";Q.showAt=performance.now();questGlide(Q);ph.querySelectorAll(".qs-story").forEach(function(x){x.remove()});emit("quest.show");azCelebrate("the quest: the wall is whole");
  if(typeof gdLog==="function")gdLog("event","the quest: every tile is back, the show");stopSpeech();var t0=Date.now();
  say(L(Q.g.ending),function(){},function(){setTimeout(function(){if(ui.quest===Q)questEndCard()},Math.max(0,QUEST_SHOW_S*1000-(Date.now()-t0)))});worldKick()}
function questEndCard(){var Q=ui.quest;Q.phase="end";Q.stamps=Q.found.slice();emit("quest.done",Q.found.length);ph.querySelectorAll(".qs-end").forEach(function(x){x.remove()});
  var fs=wallFinds(),items=Q.found.map(function(id){return{kind:"find",f:fs.filter(function(x){return x.id===id})[0]}}).filter(function(it){return it.f}),stars=firstAnswer("game.stars",Q.found)||"";
  var w=document.createElement("div");w.innerHTML=compHtml("panel",{kind:"solid",hook:"qs-end rt-offer",attrs:' role="dialog" aria-label="'+esc(L(Q.g.name))+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(L(Q.g.name))+'</small>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-qse="done"'})+'</div>'+
    '<p class="hunt-q">'+esc(fmt(TXT("quest_all"),fmtNum(items.length)))+'</p>'+stars+'<div class="qs-stamps">'+items.map(function(it){return albumStamp(it,"s")}).join("")+'</div>'+
    '<div class="hunt-acts">'+compHtml("button",{label:TXT("quest_album"),kind:"main",size:"s",attrs:' data-qse="album"'})+compHtml("button",{label:TXT("pz_done"),kind:"tonal",size:"s",attrs:' data-qse="done"'})+'</div>'});
  var d=w.firstChild;ph.appendChild(d);placeStopUi(d)}
function questEnd(why,quiet){var Q=ui.quest;if(!Q)return;ui.quest=null;ph.classList.remove("qs-on");if(ui.hunt&&ui.hunt.host)huntEnd("the quest ended",true);if(ui.puzzle&&ui.puzzle.host==="quest")puzzleEnd("the quest ended",true);
  ph.querySelectorAll(".qs-fly,.qs-story,.qs-end").forEach(function(x){x.remove()});if(!quiet)stopSpeech();emit("quest.ended",why||"");worldKick()}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-qse]");if(!b||!ui.quest)return;e.stopPropagation();e.preventDefault();feedback("tap");var k=b.dataset.qse;questEnd("the end card: "+k);
  if(k==="album"){goScreen("album");renderPhone(false)}},true);
/* the hunt's or the puzzle's close button stops the quest too */
on("hunt.ended",function(why){if(ui.quest&&ui.quest.phase==="find"&&/stopped/.test(why||""))questEnd("the visitor stopped it")});
on("puzzle.ended",function(why){if(ui.quest&&ui.quest.phase==="put"&&/stopped/.test(why||""))questEnd("the visitor stopped it")});
on("renderPhone.after",function(){if(ui.quest&&ui.quest.phase==="end"&&!ph.querySelector(".qs-end")&&ui.view==="main")questEndCard()});

/* ----- the wall: the gaps not yet back (the one being put back is the puzzle's), and the end's show ----- */
on("world.drawOver",function(e){var Q=ui.quest;if(!Q||LAB.wall!=="lisbon")return;var x=e.ctx,u=1/e.sc,cl=questClues(Q.g),inPz=ui.puzzle&&ui.puzzle.host==="quest"?ui.puzzle.pieces[0].id:null;
  cl.forEach(function(q,k){if(Q.done[q.find]||q.find===inPz)return;pzGapDraw(x,pzBox(questPiece(k)),u,false)});
  if(Q.phase==="show"){var t=(performance.now()-Q.showAt)/1000,still=motionOf("feedback")!=="play"||motionCalm(),col=themeVar("--ts-wall-mark");x.save();
    // each tile glints as the glide brings it to the middle of the screen (once), Reduce Motion and Calm: all marked, still
    var lit=Q.lit||(Q.lit={}),Wd=ph.offsetWidth,now=performance.now();
    cl.forEach(function(q,k){var pc=questPiece(k),sx=worldToScreen(pc.x,pc.y).x;if(!lit[k]&&sx>Wd*0.1&&sx<Wd*0.9)lit[k]=now;var a=lit[k]?(now-lit[k])/1000:-1;if(!still&&(a<0||a>1.2))return;var b=pzBox(questPiece(k)),w=b.x1-b.x0,g=still?0:a/1.2;x.globalAlpha=still?0.9:1-g;x.lineWidth=3*u;x.strokeStyle=col;x.strokeRect(b.x0-8*u*g,b.y0-8*u*g,w+16*u*g,w+16*u*g)});x.restore();if(t<QUEST_SHOW_S)WORLD.busy=true}
  WORLD.busy=WORLD.busy||Q.phase==="sneeze"});
on("wall.picture",function(){return ui.quest?true:undefined});
/* search during the quest (round P10.7e, S8): every clue's find is an answer the field leaves out, while the quest plays (its hint row:
   the hosted hunt's ladder, world/wall-hunt.js find.hint) */
on("find.hidden",function(){if(!ui.quest)return;return questClues(ui.quest.g).map(function(c){return c.find})});
on("renderPhone.after",function(){ph.classList.toggle("qs-on",!!ui.quest)});

/* ----- the ways in: Fun's Play on the welcome (the quest first, the hunt beside it), Explore's Games, the ✦ menu ----- */
on("welcome.play",function(){if(!questPlayable())return;wlClose("play");questOffer();return true});
/* Play's offer: Azu's line, the quest (the recommended door) and the hunt beside it, in the Stop toast's Message (as the welcome's doors) */
function questOffer(){ph.querySelectorAll(".qs-offer").forEach(function(x){x.remove()});var g=questGame(),acts=[{label:L(g.name),kind:"main",size:"s",width:"full",attrs:' data-qso="quest"'}];
  if(huntPlayable())acts.push({label:TXT("hunt_row"),kind:"soft",size:"s",attrs:' data-qso="hunt"'});
  var w=document.createElement("div");w.innerHTML=compHtml("message",{form:"toast",stack:true,text:TXT("quest_offer"),role:"dialog",hook:"rt-offer qs-offer",attrs:' aria-label="'+TXH("hunt_games")+'"',actions:acts});var d=w.firstChild;ph.appendChild(d);placeStopUi(d);
  emit("quest.offered");stopSpeech();say(TXT("quest_offer"),function(){},function(){})}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-qso]");if(!b)return;e.stopPropagation();e.preventDefault();feedback("tap");ph.querySelectorAll(".qs-offer").forEach(function(x){x.remove()});
  if(b.dataset.qso==="quest")questStart("the welcome's Play");else huntStart("the welcome's Play")},true);
on("explore.games",function(rows){if(!questPlayable())return rows;return[{lead:{icon:"sparkle"},title:L(questGame().name),line:fmt(TXT("quest_row_line"),fmtNum(questClues().length)),trail:{chev:1},attrs:' data-xpgame="quest" tabindex="0"'}].concat(rows)});
on("game.go",function(k,why){if(k==="quest")return questStart(why)});
on("gb.items",function(out){if(ui.stop!=="closed"||!questPlayable()||ui.quest||G.on)return out;return["quest"].concat(out)});
on("gb.item",function(k){if(k==="quest")return{title:L(questGame().name),line:fmt(TXT("quest_row_line"),fmtNum(questClues().length)),icon:"sparkle"}});
on("gb.go",function(k){if(k==="quest"){questStart("the ✦ menu");return true}});

/* ----- the voice registry: the opening, each clue and its story piece, the ending, the offer, found, put back (Fun) ----- */
on("voice.lines",function(V){var O="world/wall-quest",g=questGame();if(!g)return;V.auds(function(a){if(!huntShownFor(g,a))return;var who=" ("+(AUDN[a]||a)+")";
  V.add(O,"The quest · the sneeze"+who,L(g.opening));questClues(g).forEach(function(q,k){V.add(O,"The quest · clue "+(k+1)+who,L(q.c.clue));V.add(O,"The quest · story "+(k+1)+who,L(q.c.story))});
  V.add(O,"The quest · the end"+who,L(g.ending));["offer","found"].forEach(function(k){V.add(O,"The quest · "+k+who,TXT("quest_"+k))})})});

/* ----- the Editor: Experiences › 6.2 › the quest (its clues in order, each a find in place; its story lines; its opening and ending) ----- */
GAME_EDIT.quest={line:function(g){var n=questClues(g).length;return{sub:"A story quest · "+n+" clues · "+({all:"every visitor",fun:"Fun",expert:"Expert",never:"never shown"}[g.shown]||g.shown),count:n+(n===1?" clue":" clues")}},rows:function(g){
  var G0="D.wall.games."+D.wall.games.indexOf(g),fs=wallFinds(),cl=questClues(g),h=rowRo("Kind","A story quest (G8)","Each clue is a find on the wall (by looking, the hunt's rule) and then that tile put back (Put the tiles back's drag and snap); each answer unlocks the next clue and a piece of the story. Unity: WallQuest with its QuestClue list (PROPOSED).")+
    row("Its opening",kWords(g.opening,function(l){return'aria-label="'+esc("The opening ("+langNameEn(l)+")")+'"'},{rows:2}),"The mascot's line as it sneezes and the tiles fly off the wall.")+
    row("Lost things",'<button class="del" type="button" data-qsdraft="1">Draft the clues from the hunt\'s finds</button>',"A template: the clues drafted from the hunt's finds, one a section first, then the rest, in wall order (5). Their lines start from each find's riddle and found line; write the story over them. One Undo step.")+
    note("Its clues, in order (each opened: its find, the clue the mascot says, the story it unlocks, the line for the grown-up).");
  cl.forEach(function(q,k){var j=g.clues.indexOf(q.c),C=G0+".clues."+j,z=q.f.home;h+=fo("qc:"+q.find,fmtNum(k+1)+". "+esc(L(z.name))+' <span class="sub">· '+esc(String(L(q.c.clue)).slice(0,48))+'…</span>',null,function(){
    return row("The find",psel(C+".find",fs.map(function(f){return[f.id,L(f.home.name)]})),"The detail this clue sends the visitor to find (Places › Zones; the hunt's finds). Its tile is the one put back.")+
      row("The clue",kWords(q.c.clue,function(l){return'aria-label="'+esc("The clue ("+langNameEn(l)+")")+'"'},{rows:2}),"What the mascot says (and the card shows beside the lost tile's picture).")+
      row("The story",kWords(q.c.story,function(l){return'aria-label="'+esc("The story ("+langNameEn(l)+")")+'"'},{rows:2}),"The piece of the story the tile unlocks once it is back.")+
      row("For the grown-up",kWords(z.reader,function(l){return'aria-label="'+esc("For the grown-up ("+langNameEn(l)+")")+'"'},{rows:2,kind:"optional"}),"The Reader's psst (family roles, 6.0): a hint or an extra fact, whispered. It is the find's own line (Places › Zones): the hunt says it too. Empty: the hint.")},3)});
  return h+row("Its ending",kWords(g.ending,function(l){return'aria-label="'+esc("The ending ("+langNameEn(l)+")")+'"'},{rows:2}),"The mascot's line as every tile glints back in place, before the stamps.")+
    rowRo("The reward","the details' stamps (found by looking) on the end card, and in the album","The album's detail stamps (call 118 b); with the family's roles, the team's stars.")+
    row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it: Play on the welcome (first, the hunt beside it), Explore's Games, the ✦ menu. Fun's quest; Expert's is its own (later).")+
    row("Try",'<button class="del" type="button" data-qstry="1">Play the quest</button>',"The quest on the phone now, for the scope bar's visitor (Fun).")+ownbar("exp:quest")+ownPanels("exp:quest")}};
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-qstry],[data-qsdraft]");if(!b)return;e.stopPropagation();e.preventDefault();var g=questGame();
  if(b.dataset.qsdraft){var fs=wallFinds(),ids=questDraft(fs.map(function(f){return{id:f.id,x:zoneMid(f.home).x}}),wallSections(),5);g.clues=ids.map(function(id){var f=fs.filter(function(x){return x.id===id})[0],old=g.clues.filter(function(c){return c.find===id})[0];
    return old||{find:id,clue:T(wordIn(f.home.riddle,"en")||wordIn(f.home.name,"en"),wordIn(f.home.riddle,"pt")||wordIn(f.home.name,"pt")),story:T(wordIn(f.home.found,"en"),wordIn(f.home.found,"pt"))}});renderAll(true);return}
  if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.quest)questEnd("tried again",true);goScreen("main",{stop:"closed"});renderPhone(false);questStart("the Editor's Try")},true);
rowDemos(function(key){var g=gameOfKey(key);if(g&&g.kind==="quest")return{wall:true,wait:0,act:function(){if(ui.quest)questEnd("demo",true);goScreen("main",{stop:"closed"});renderPhone(false);questStart("the Editor's demo")},ring:".hunt-card|.pz-card|#camera"}});
