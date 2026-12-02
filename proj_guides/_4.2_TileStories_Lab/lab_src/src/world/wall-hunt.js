/* The hunt: find it on the wall (round P10.5, call 118 b; study _4.5 G1, G7, §5.1 "The game", §5.3; EDITOR_INDEX 6.0, 6.2). Unity
   (PROPOSED): WallHunt (a MonoBehaviour over the Main screen: the card, the ring, the clock) with FindRule and HuntPlan (plain C#,
   world/zone-plan.js's rules), a WallGame asset of kind Hunt.
   - The game: D.wall.games[] of kind "hunt", automatic from the finds (the zones tagged "find", Places › Zones): its finds in their order,
     Quick plays the first 6 (Fun 6 for Quick), Normal and Deep all. Each find shows as a crop of the wall (the wall's picture cut on
     its box: world/on-tap.js tapPicture) or as a riddle ("something that rings"), voiced; Expert hears its own question ("find the coach
     drawn by horses") and, once found, the explanation. Never a crop of a repeated pattern tile (the zone's flag).
   - Found by (HUNT_RULES, code declarations shown on 6.0): aiming the ring and holding the find in the middle for 1.2 s (Find it on the
     wall's rule and ring: guidance/present.js gdFindR, gdFindC, .gdseek), or a tap on it (its box grown by tap_pad units). A find
     accepts any of its zones; the order is open (another find held or tapped counts too). A wrong tap costs nothing.
   - Found: the glint, Azu celebrates, its found line, its detail stamp in the album (screen/album.js albumLook: only by looking, call 118
     b), then the next find; all found: the end line.
   - Hints climb the mascot's insistence ladder (mascot/attention.js attnPlan, its seconds x HUNT_RULES.pace): Remind, Come closer (with
     the direction), Knock (a Lively mascot only), then I'll show you: Azu hops beside the find and it glints (no stamp: held in the ring
     after that, it is found by looking). The card's A hint climbs one rung now.
   - It pauses for Ask about the view and while a Solemn scene is offered or plays (solemn.now), and for any screen over the wall.
   - Reduce Motion: the ring does not pulse. Text L: the crop is bigger.
   - The rest view's still form (no camera, or the phone lowered): the wall's photo, the finds as a row of small tiles to tick (each its
     crop or a ?), found by a tap on the photo.
   - Ways in: Play on the wall's welcome (world/wall-welcome.js), the ✦ menu, Explore's Games.
   State: D.wall.games (Experiences › 6.2), ui.hunt (the hunt playing: its list, the find shown, the found ones, the clock, the rung). */
D.wall.games=[{id:"hunt",kind:"hunt",from:"finds",name:T("Find it on the wall","Encontra na parede"),order:"open",quick:6,shown:"all",
  forms:{cross:"crop",boatman:"riddle",procession:"crop",dome:"riddle",fence:"crop",walkers:"riddle",carriage:"crop",belltower:"riddle"}}];
/* the hunt's rules: fixed, shown passively on Experiences › 6.0 (Unity: HuntRules constants) */
var HUNT_RULES={hold_s:1.2,tap:true,tap_pad:6,pace:2,reward:"stamp",next_s:1.4},HUNT_LAB_ZOOM=2.2,HUNT_LAB_PAN=[-0.3,1.4];
ui.hunt=null;
COMP["exp:hunt"]=["Experiences","Games › Find it on the wall"];
function huntGame(){return D.wall.games.filter(function(g){return g.kind==="hunt"})[0]||null}
/* the game plays for this visitor: on this wall, Shown for the audience, with finds */
function huntShownFor(g,aud){var s=g&&g.shown||"all";return s==="all"||s===aud}
function huntPlayable(){var g=huntGame();return LAB.wall==="lisbon"&&!!g&&huntShownFor(g,audienceNow())&&wallFinds().length>0}
function huntList(len){return huntFinds(huntGame(),wallFinds(),len||P.profile.length)}
function huntOn(){return!!ui.hunt}
function huntStill(){return!cameraOn()||!!(ui.wt&&ui.wt.rest)}
/* a find's words: its riddle (Expert: its question), its found line (Expert: its explanation), from its first zone */
function huntFind(id){return wallFinds().filter(function(f){return f.id===id})[0]||null}
function huntPrompt(it){var f=huntFind(it.id),H=ui.hunt;if(H&&H.host&&H.host.prompt)return H.host.prompt(it);if(audienceNow()==="expert"||it.form==="riddle")return L(f.home.riddle)||L(f.home.name);return TXT("hunt_crop")}
function huntFoundLine(id){var f=huntFind(id);return L(f.home.found)||TXT("hunt_found_eye")}
function huntCur(){var H=ui.hunt;return H?H.list[H.i]||null:null}
function huntLeft(){var H=ui.hunt;return H?H.list.filter(function(it){return!H.found[it.id]}):[]}

/* ----- start, the card, the end. host (round P10.6: the quest, world/wall-quest.js): {list: its finds, prompt(it), eye(H), say, onFound(it,
   zone, how)}: the same ring, ladder, taps, pauses and stamps for the host's finds, one at a time; found, the host takes over ----- */
function huntStart(why,host){if(host?LAB.wall!=="lisbon":!huntPlayable())return false;if(G.on)stopTour();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute("the hunt");tapClose();if(ui.wl&&ui.wl.phase)wlClose("the hunt");
  if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
  /* Lab-only: the camera (or the rest view's photo) comes nearer: the Lab's pan stops at the picture's edges, so a find low or high on the
     wall could never reach the ring at the opening zoom; in AR the phone simply points there */
  if(ui.camZoom<HUNT_LAB_ZOOM){ui.camZoom=camZoomClamp(HUNT_LAB_ZOOM);camPaint()}renderPhone(false);
  var list=host?host.list:huntList();ui.hunt={list:list,i:0,found:{},clock:0,tick:performance.now(),movedAt:performance.now(),rung:"ask",shown:false,state:"seek",t0:Date.now(),host:host||null};
  if(typeof gdLog==="function")gdLog("event","the hunt starts ("+(why||"")+"): "+list.length+" finds");emit("hunt.started",why||"");
  huntPaint();stopSpeech();var cur=huntCur();if(host&&host.say===false)return true;say(host?host.say||huntPrompt(cur):fmt(TXT("hunt_start"),fmtNum(list.length))+" "+huntPrompt(cur),function(){},function(){emit("hunt.said")});return true}
function huntEnd(why,quiet){var H=ui.hunt;if(!H)return;ui.hunt=null;ph.classList.remove("hunt-on","hunt-paused");ph.querySelectorAll(".hunt-card,.gdseek,.gdfound").forEach(function(x){x.remove()});if(typeof azWallOff==="function")azWallOff();
  if(!quiet){stopSpeech()}emit("hunt.ended",why||"");worldKick()}
/* the card: the eyebrow (n of m), the crop or the riddle, Expert's question under a crop, the buttons; still form: every find as a tile */
function huntCardHtml(){var H=ui.hunt,it=huntCur(),f=it&&huntFind(it.id),big=["l","xl"].indexOf(profileNow().text)>=0,done=it&&H.found[it.id],ex=audienceNow()==="expert",still=huntStill();if(!it)return"";
  var crop=it.form==="crop"?'<span class="hunt-crop'+(big?" hunt-crop--l":"")+'" role="img" aria-label="'+esc(L(f.home.name))+'" style="'+tapPicture(null,f.home.box)+';aspect-ratio:'+((f.home.box.x1-f.home.box.x0)/(f.home.box.y1-f.home.box.y0)).toFixed(3)+'"></span>':"";
  // the words beside it: the riddle, Expert's question, or Fun's "Can you find this little piece of the wall?" beside a crop
  var words='<p class="hunt-q">'+esc(huntPrompt(it))+'</p>';
  var tiles=still?'<div class="hunt-tiles" role="list">'+H.list.map(function(x,k){var g=huntFind(x.id),got=!!H.found[x.id];return'<button type="button" role="listitem" class="hunt-tile'+(got?" got":"")+(k===H.i?" is-cur":"")+'" data-hunt="pick" data-huntk="'+k+'" aria-label="'+esc((got?L(g.home.name):fmtNum(k+1))+"")+'"'+(x.form==="crop"||got?' style="'+tapPicture(null,g.home.box)+'"':"")+'>'+(got?uiIcon("check"):x.form==="crop"?"":"?")+'</button>'}).join("")+'</div>':"";
  return compHtml("panel",{kind:"solid",hook:"hunt-card rt-offer"+(big?" hunt-card--l":""),attrs:' role="dialog" aria-label="'+TXH("hunt_row")+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(done?TXT("hunt_found_eye"):H.host&&H.host.eye?H.host.eye(H):fmt(TXT("hunt_eye"),fmtNum(H.i+1),fmtNum(H.list.length)))+'</small>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("hunt_stop"),attrs:' data-hunt="stop"'})+'</div>'+
    (still?'<p class="hunt-still">'+TXH("hunt_still")+'</p>':"")+tiles+
    '<div class="hunt-body">'+crop+(done?'<p class="hunt-q">'+esc(huntFoundLine(it.id))+'</p>':words)+'</div>'+(!done&&H.hint?'<p class="hunt-hint" role="status">'+esc(H.hint)+'</p>':"")+
    (done?"":'<div class="hunt-acts">'+compHtml("button",{label:TXT("hunt_hint"),kind:"tonal",size:"s",icon:"spark",attrs:' data-hunt="hint"'})+(huntLeft().length>1?compHtml("button",{label:TXT("hunt_skip"),kind:"soft",size:"s",attrs:' data-hunt="skip"'}):"")+'</div>')})}
function huntPaint(){ph.querySelectorAll(".hunt-card").forEach(function(x){x.remove()});var H=ui.hunt;ph.classList.toggle("hunt-on",!!H);if(!H||ui.view!=="main")return;var w=document.createElement("div");w.innerHTML=huntCardHtml();var d=w.firstChild;if(!d)return;ph.appendChild(d);placeStopUi(d);
  if(!huntStill()&&H.state==="seek")gdFindRing();else ph.querySelectorAll(".gdseek").forEach(function(x){x.remove()})}
on("renderPhone.after",function(){if(ui.hunt)huntPaint()});on("profileChanged",function(){if(ui.hunt)huntPaint()});
/* the next find not found yet after k (wrapping), or -1 */
function huntNextFrom(k){var H=ui.hunt,n=H.list.length;for(var j=1;j<=n;j++){var q=(k+j)%n;if(!H.found[H.list[q].id])return q}return-1}
function huntShowFind(k){var H=ui.hunt;H.i=k;H.clock=0;H.tick=performance.now();H.rung="ask";H.shown=false;H.state="seek";H.hint="";H.showZone=null;ph.querySelectorAll(".gdfound").forEach(function(x){x.remove()});if(typeof azWallOff==="function")azWallOff();
  huntPaint();stopSpeech();say(huntPrompt(huntCur()),function(){},function(){emit("hunt.said")});emit("hunt.find",H.list[k].id)}

/* ----- found: by the ring's hold or a tap; how ("hold" | "tap" | "photo"), the zone found ----- */
function huntGot(it,zoneId,how){var H=ui.hunt;if(!H||H.found[it.id])return false;var other=it!==huntCur();H.found[it.id]=zoneId;feedback("found");
  var z=zoneById(zoneId),m=zoneMid(z),s=worldToScreen(m.x,m.y);huntGlint(s);if(!huntStill()){var r=ph.querySelector(".gdseek");if(r)r.classList.add("got")}
  azCelebrate("the hunt: found");albumLook(zoneId);if(typeof gdLog==="function")gdLog("event","the hunt: "+it.id+" found ("+how+", zone "+zoneId+")");emit("hunt.found",it.id,zoneId,how);
  if(H.host){var cb=H.host.onFound;huntEnd("found for its host",true);cb(it,zoneId,how);return true}
  if(other){stopSpeech();say(TXT("hunt_other")+" "+huntFoundLine(it.id),function(){},function(){});huntPaint();return true}
  H.state="found";huntPaint();stopSpeech();var go=function(){if(ui.hunt!==H)return;var k=huntNextFrom(H.i);if(k<0){huntFinish();return}huntShowFind(k)},t0=Date.now();
  say(huntFoundLine(it.id),function(){},function(){var w=Math.max(0,HUNT_RULES.next_s*1000-(Date.now()-t0));setTimeout(go,w)});return true}
function huntFinish(){var H=ui.hunt,n=Object.keys(H.found).length;emit("hunt.done",n);var line=fmt(TXT("hunt_end"),fmtNum(n));huntEnd("all found",true);stopSpeech();say(line,function(){},function(){})}
/* the glint where the find is (Find it's .gdfound; off the screen: at the edge, an arrow towards it) */
function huntGlint(s){var g=ph.querySelector(".gdfound");if(!g){g=document.createElement("div");g.setAttribute("aria-hidden","true");ph.appendChild(g)}var W=ph.offsetWidth,Hh=ph.offsetHeight,c={x:Math.min(Math.max(s.x,40),W-40),y:Math.min(Math.max(s.y,110),Hh-300)};
  g.className="gdfound"+(motionOf("feedback")!=="play"?" still":"");g.style.left=(c.x-34)+"px";g.style.top=(c.y-34)+"px";return c}
/* the zones of the finds that count now (the order is open: every find not found yet; in order: the one shown) */
function huntLive(){var H=ui.hunt,g=huntGame();return(H.host||g.order==="ordered"?[huntCur()]:huntLeft()).filter(Boolean)}
/* the find whose zone is in the ring now (its middle within the ring's radius of the screen's middle), nearest first */
function huntInRing(){var c=gdFindC(),R=gdFindR(),best=null,bd=1e9;huntLive().forEach(function(it){it.zones.forEach(function(zid){var m=zoneMid(zoneById(zid)),s=worldToScreen(m.x,m.y),d=Math.hypot(s.x-c.x,s.y-c.y);if(d<=R&&d<bd){bd=d;best={it:it,zone:zid}}})});return best}
/* paused: Ask about the view, a Solemn scene, a screen over the wall */
function huntPaused(){return overlayOn("ask")||firstAnswer("solemn.now")===true||ui.view!=="main"||ui.stop!=="closed"||overlayOn("settings")}
/* the clock and the ring, every 120 ms */
setInterval(function(){var H=ui.hunt;if(!H)return;var now=performance.now(),dt=now-H.tick;H.tick=now;if(H.state!=="seek")return;var p=huntPaused();ph.classList.toggle("hunt-paused",p);if(p)return;
  if(!huntStill()){var hit=huntInRing(),ring=ph.querySelector(".gdseek");if(ring)ring.classList.toggle("near",!!hit);
    if(hit){H.inSince=H.inSince||now;if(huntSettled(true,now-Math.max(H.movedAt,H.inSince),HUNT_RULES.hold_s)){huntGot(hit.it,hit.zone,"hold");return}}else H.inSince=0}
  if(H.shown)return;H.clock+=dt;var r=huntRung(huntPlan(),HUNT_RULES.pace,H.clock/1000);if(r!==H.rung)huntRungPlay(r)},120);
on("phone.moved",function(){if(ui.hunt){ui.hunt.movedAt=performance.now();ui.hunt.inSince=0}});
/* ----- the hint ladder ----- */
function huntPlan(){var a=audienceNow(),life=(D.app.audiences[a]||{}).mascotLife||D.guide.life;return attnPlan(attnLadder(a),{life:life})}
/* the direction of the shown find's nearest zone from the screen's middle (the larger way first) */
function huntDir(){var it=huntCur(),c=gdFindC(),best=null,bd=1e9;it.zones.forEach(function(zid){var m=zoneMid(zoneById(zid)),s=worldToScreen(m.x,m.y),d=Math.hypot(s.x-c.x,s.y-c.y);if(d<bd){bd=d;best=s}});
  var dx=best.x-c.x,dy=best.y-c.y;return Math.abs(dx)>=Math.abs(dy)?(dx<0?"left":"right"):(dy<0?"up":"down")}
function huntRungPlay(r){var H=ui.hunt;H.rung=r;if(typeof gdLog==="function")gdLog("event","the hunt: the hint ladder, "+r);emit("hunt.rung",r);
  if(r==="show"){huntShowMe();return}if(typeof gesturePlay==="function")gesturePlay(r,{arrive:true,why:"the hunt's ladder: "+r});
  // the hint is said and written on the card (a muted phone, a screen reader)
  H.hint=TXT(r==="closer"?"hunt_closer_"+huntDir():"hunt_"+r);huntPaint();stopSpeech();say(H.hint,function(){},function(){})}
/* A hint: the ladder's next rung that plays, now */
function huntHint(){var H=ui.hunt;if(!H||H.state!=="seek"||H.shown)return;var plan=huntPlan().filter(function(u){return u.plays&&u.id!=="ask"}),ids=plan.map(function(u){return u.id}),k=ids.indexOf(H.rung),nx=plan[k+1];
  if(!nx)return;H.clock=Math.max(H.clock,nx.at*HUNT_RULES.pace*1000);huntRungPlay(nx.id)}
/* I'll show you: Azu hops beside the find's nearest zone and it glints; it still waits to be held in the ring (found by looking) */
function huntShowMe(){var H=ui.hunt,it=huntCur(),c=gdFindC(),bd=1e9;H.shown=true;it.zones.forEach(function(zid){var m=zoneMid(zoneById(zid)),s=worldToScreen(m.x,m.y),d=Math.hypot(s.x-c.x,s.y-c.y);if(d<bd){bd=d;H.showZone=zid}});
  huntShowPlace(true);
  H.hint=TXT("hunt_show");huntPaint();stopSpeech();say(H.hint,function(){},function(){})}
/* Azu and the glint stay on the find while the phone moves (anchored to the wall, as in AR); hop: his arrival */
function huntShowPlace(hop){var H=ui.hunt;if(!H||!H.shown||!H.showZone)return;var m=zoneMid(zoneById(H.showZone)),s=huntGlint(worldToScreen(m.x,m.y)),W=ph.offsetWidth,x=s.x+44<W-24?s.x+44:s.x-44;
  if(typeof azWallStand==="function")azWallStand({x:x,y:s.y+24},64,!!hop)}
on("camPaint.after",function(){if(ui.hunt&&ui.hunt.shown&&ui.hunt.state==="seek")huntShowPlace(false)});
/* ----- a tap on the wall (or on its photo in the rest view): a find's zone (its box grown by tap_pad) finds it; else not that one ----- */
var HUNT_DOWN=null;
ph.addEventListener("pointerdown",function(e){HUNT_DOWN=ui.hunt?{x:e.clientX,y:e.clientY}:null},true);
ph.addEventListener("click",function(e){var H=ui.hunt;if(!H)return;var b=e.target.closest&&e.target.closest("[data-hunt]");
  if(b){e.stopPropagation();e.preventDefault();feedback("tap");var k=b.dataset.hunt;if(k==="stop")huntEnd("the visitor stopped it");else if(k==="hint")huntHint();else if(k==="skip"){var n=huntNextFrom(H.i);if(n>=0)huntShowFind(n)}else if(k==="pick")huntShowFind(+b.dataset.huntk);return}
  if(!HUNT_RULES.tap||H.state!=="seek"||huntPaused()||e.target.closest("button,.hunt-card,.mn-bar,.gbtn-wrap,.gdock,.wstrip,.mainc .mn-top"))return;
  if(HUNT_DOWN&&Math.hypot(e.clientX-HUNT_DOWN.x,e.clientY-HUNT_DOWN.y)>8)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,sx=(e.clientX-pr.left)/q,sy=(e.clientY-pr.top)/q;
  e.stopPropagation();e.preventDefault();huntTap(sx,sy,huntStill()?"photo":"tap")},true);
/* a tap at a phone point: the find it lands on, else "not that one" (a wrong answer costs nothing) */
function huntTap(sx,sy,how){var w=worldFromScreen(sx,sy),pad=HUNT_RULES.tap_pad,hit=null;huntLive().forEach(function(it){it.zones.forEach(function(zid){var b=zoneById(zid).box;if(!hit&&w.x>=b.x0-pad&&w.x<=b.x1+pad&&w.y>=b.y0-pad&&w.y<=b.y1+pad)hit={it:it,zone:zid}})});
  if(hit)return huntGot(hit.it,hit.zone,how);emit("hunt.miss",w);stopSpeech();say(TXT("hunt_not"),function(){},function(){});return false}
/* Lab-only: while the hunt plays with the camera, the view may pass the picture's edges by a quarter of a screen's pan (world/wall.js
   camPanClamp), so every find can reach the ring */
on("cam.panRange",function(){if(ui.hunt)return HUNT_LAB_PAN});
/* the rest view shows the wall's photo while the hunt plays (its still form) */
on("wall.picture",function(){return ui.hunt?true:undefined});
on("screenChanged",function(){if(ui.hunt)huntPaint()});

/* ----- search during the hunt (round P10.7e, call 150 b; study _4.6 S8; Unity PROPOSED: IFindHider on WallHunt): its finds are the
   answers the field leaves out (world/find.js offers the hint row instead); the row's tap climbs the hint ladder one rung, as the card's
   A hint does; nothing is counted as found. Inside the quest the quest answers for every clue (world/wall-quest.js) ----- */
on("find.hidden",function(){var H=ui.hunt;if(!H||ui.quest)return;return H.list.map(function(it){return it.id})});
on("find.hint",function(){if(!ui.hunt)return;huntHint();return true});
/* ----- the ways in: the welcome's Play, the ✦ menu, Explore's Games ----- */
on("gb.items",function(out){if(ui.stop!=="closed"||!huntPlayable()||ui.hunt||G.on)return out;return out.concat(["hunt"])});
on("gb.item",function(k){if(k==="hunt")return{title:TXT("hunt_row"),line:fmt(TXT("hunt_row_line"),fmtNum(huntList().length)),icon:"search"}});
on("gb.go",function(k){if(k==="hunt"){huntStart("the ✦ menu");return true}});
/* Explore's Games: the hunt's row and each other game's (explore.games, round P10.6: the quest first for Fun, put the tiles back), one section */
sectionDef("explore","games",{name:"Games",line:"the hunt and each game a visitor may start",draw:function(){var h="",rows=pipe("explore.games",huntPlayable()?[{lead:{icon:"search"},title:TXT("hunt_row"),line:fmt(TXT("hunt_row_line"),fmtNum(huntList().length)),trail:{chev:1},attrs:' data-xphunt="1" tabindex="0"'}]:[]);
  if(!rows.length)return h;return h+'<section class="xp-sec" data-xpsec="games"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("hunt_games")+'</b>'+compHtml("list",{rows:rows})+'</section>'}});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-xphunt],[data-xpgame]");if(!t)return;e.stopPropagation();e.preventDefault();feedback("tap");goScreen("main",{stop:"closed"});renderPhone(false);
  if(t.dataset.xpgame)firstAnswer("game.go",t.dataset.xpgame,"Explore");else huntStart("Explore")},true);

/* ----- the voice registry: the start (each visit length's count), a crop's line, each find's riddle and found line, the hints, another
   one, not that one, the end, each section's story; each audience ----- */
on("voice.lines",function(V){var O="world/wall-hunt",g=huntGame();if(!g)return;var ns=[];["quick","classic","deep"].forEach(function(len){var n=huntList(len).length;if(ns.indexOf(n)<0)ns.push(n)});
  V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";ns.forEach(function(n){V.add(O,"The hunt · the start, "+n+" finds"+who,fmt(TXT("hunt_start"),fmtNum(n)));V.add(O,"The hunt · the end, "+n+" found"+who,fmt(TXT("hunt_end"),fmtNum(n)))});
    V.add(O,"The hunt · a crop"+who,TXT("hunt_crop"));
    wallFinds().forEach(function(f){var nm=wordIn(f.home.name,"en");if(f.home.riddle)V.add(O,"The hunt · "+nm+": its riddle"+who,L(f.home.riddle));if(f.home.found)V.add(O,"The hunt · "+nm+": found"+who,L(f.home.found))});
    // round P10.6 (the P10.5 review's mark): a rung is registered only for an audience whose ladder plays it (Expert's stops at Remind:
    // no Knock, no Come closer); I'll show you always ends the ladder
    var plays=huntPlan().filter(function(u){return u.plays}).map(function(u){return u.id});
    ["remind","knock","show","other","not"].forEach(function(k){if(k==="show"||k==="other"||k==="not"||plays.indexOf(k)>=0)V.add(O,"The hunt · "+k+who,TXT("hunt_"+k))});
    if(plays.indexOf("closer")>=0)["left","right","up","down"].forEach(function(d){V.add(O,"The hunt · come closer, "+d+who,TXT("hunt_closer_"+d))});
    wallSections().forEach(function(s){var t=albumStory(s.z);if(t)V.add(O,"The album · the story of "+wordIn(s.z.name,"en")+who,t)})})});

/* ----- the Editor: Experiences › 6.0 Shared rules › Games (the hunt's defaults, passive) ----- */
edPart("exp:gamerules",function(){return fo("exp:gamerules",'Games <span class="sub">· the defaults every game of a kind starts with</span>',null,function(){var pl=huntPlan(),sec=function(id){var u=pl.filter(function(x){return x.id===id})[0];return u&&u.plays?Math.round(u.at*HUNT_RULES.pace)+" s":"not played"};
  return rowRo("A hunt is found by","holding it in the ring in the middle "+HUNT_RULES.hold_s+" s (the phone still), or a tap on it (its box and "+HUNT_RULES.tap_pad+" units round it)","Find it on the wall's rule and ring (Guide › Games on the tour), shared: the find's middle within the ring (a sixth of the phone's width) while the phone is still. A code declaration (HuntRules, PROPOSED); a game sets none of its own.")+
    rowRo("The hints' pace","the mascot's ladder at "+HUNT_RULES.pace+" x its seconds: Remind "+sec("remind")+", Come closer "+sec("closer")+", Knock "+sec("knock")+", I'll show you "+sec("show")+" ("+(AUDN[audienceNow()]||"")+")","The insistence ladder (Guide › The mascot › Asking the visitor), slower for a hunt: looking takes longer than a tap. The scope bar's audience shows its own times. A code declaration.")+
    rowRo("The reward","a detail stamp in the album (App › 1.3 › Album), only when found by looking: the ring's hold or a tap on the wall or its photo; I'll show you gives none","Call 118 b: the album fills by looking. A code declaration.")+
    pipe("exp.gamerules","")},2)});

/* ----- the Editor: Experiences › 6.2 Games (a list node: the automatic hunt first) ----- */
/* round P10.6: the games are of several kinds; each kind's module registers its line and its rows (GAME_EDIT), the open game is current */
/* round P10.7f: the list's last item is the album's Medals (screen/album.js GAME_MEDALS: not a game, the prizes the games give) */
var GAME_EDIT={medals:{line:function(){return medalsLine()},rows:function(){return medalsRows()}}};ui.game=null;
function gameCur(){var id=ui.game;if(ui.op["game:medals"]&&id!=="medals"&&!ui.op["game:"+id])id="medals";if(id==="medals")return GAME_MEDALS;return D.wall.games.filter(function(g){return g.id===id})[0]||D.wall.games[0]||null}
edList("exp:games",function(){var cur=gameCur();return D.wall.games.concat([GAME_MEDALS]).map(function(g){var e=GAME_EDIT[g.kind],s=e?e.line(g):{sub:"",count:""};return{fo:"game:"+g.id,title:L(g.name),sub:s.sub,count:s.count,cur:!!cur&&g.id===cur.id}})});
ed.addEventListener("toggle",function(e){var d=e.target,id=d.dataset&&d.dataset.fo;if(!id||id.indexOf("game:")!==0||!d.open||edQuiet(d))return;var gid=id.slice(5);
  Object.keys(ui.op).forEach(function(k){if(k.indexOf("game:")===0&&k!==id)ui.op[k]=false});ui.op[id]=true;if(gameCur()&&gid===gameCur().id)return;ui.game=gid;renderAll(false)},true);
edPart("exp:game",function(){var g=gameCur();if(!g)return"";var e=GAME_EDIT[g.kind];return e?e.rows(g):""});
GAME_EDIT.hunt={line:function(g){var n=huntFinds(g,wallFinds(),"classic").length;return{sub:"Automatic · from the finds · "+n+" finds",count:n+(n===1?" find":" finds")}},rows:huntRows};
function huntRows(g){var G0="D.wall.games."+D.wall.games.indexOf(g),fs=wallFinds(),list=huntFinds(g,fs,"classic");
  var h=rowRo("Kind","A hunt (Find it on the wall)","G1: each find is shown as a crop of the wall or a riddle; the visitor holds it in the ring or taps it. Unity: WallHunt over a WallGame asset (PROPOSED).")+
    rowRo("Made from","the zones tagged find (Places › Zones), in their order: a new find zone joins by itself","Automatic, as the routes' first route is from the places. A find with two zones is one find, found at either.")+
    row("Order",pseg(G0+".order",["open","ordered"],["Open","In order"]),"Open (the default): the card shows one find at a time, but any find held or tapped counts. In order: only the one shown.")+
    row("Quick plays",pslider(G0+".quick",3,Math.max(3,fs.length),1),"How many finds Quick plays (its first ones; Fun 6 for Quick). Normal and Deep play every find.")+
    note("Its finds, in order (each opened: how it shows, its words in the scope bar's language and audience, where it is).");
  list.forEach(function(it,k){var f=huntFind(it.id),z=f.home,zi=D.wall.zones.indexOf(z);
    h+=fo("hf:"+it.id,fmtNum(k+1)+". "+esc(L(z.name))+' <span class="sub">· '+(it.form==="crop"?"a crop":"a riddle")+(f.zones.length>1?" · "+f.zones.length+" zones":"")+'</span>',null,function(){
      return row("Shows as",z.pattern?'<span class="ro">A riddle (a repeated pattern: never a crop)</span>':pseg(G0+".forms."+it.id,["crop","riddle"],["A crop","A riddle"]),"A crop: the wall's picture cut on the find's box (bigger at text L). A riddle: its words alone. Expert hears its own question either way.")+
        (it.form==="crop"?row("The crop",'<span class="hunt-crop hunt-crop--ed" style="'+tapPicture(null,z.box)+';aspect-ratio:'+((z.box.x1-z.box.x0)/(z.box.y1-z.box.y0)).toFixed(3)+'"></span>',"As the card shows it, from the find's first zone."):"")+
        row("Its riddle",kWords(z.riddle,function(l){return'aria-label="'+esc("The riddle ("+langNameEn(l)+")")+'"'},{rows:2}),"Fun: the riddle (a riddle find) or nothing (a crop says “Can you find this little piece of the wall?”). Expert: its question, shown and said for a crop too. The scope bar's language and audience.")+
        row("When found",kWords(z.found,function(l){return'aria-label="'+esc("The found line ("+langNameEn(l)+")")+'"'},{rows:2}),"Azu's line when it is found: Fun a warm fact, Expert its explanation.")+
        row("For the grown-up",kWords(z.reader,function(l){return'aria-label="'+esc("For the grown-up ("+langNameEn(l)+")")+'"'},{rows:2,kind:"optional"}),"Family roles (6.0 › Games › With a family): the Reader's whispered psst for this find, a hint or an extra fact. Empty: the ladder's direction. The quest's clue on this find says the same.")+
        refRow("Where",f.zones.map(function(id){return L(zoneById(id).name)}).join(" · "),'data-zgo="'+esc(z.id)+'"',"Edit in Places › Zones ›","Its zones: the shape, the find tag, the Reader line.")},3)});
  return h+rowRo("The reward","a detail stamp (6.0)","Each find found by looking gives its detail stamp in the album, in its section's set.")+
    row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it (Play on the welcome, the ✦ menu, Explore's Games). Expert plays its own form (its questions and explanations).")+
    row("Try",'<button class="del" type="button" data-hunttry="1">Play the hunt</button>',"The hunt on the phone now, for the scope bar's visitor.")+ownbar("exp:hunt")+ownPanels("exp:hunt")}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-hunttry],[data-zgo]");if(!b)return;e.stopPropagation();e.preventDefault();
  if(b.dataset.hunttry){if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.hunt)huntEnd("tried again");huntStart("the Editor's Try");return}
  ui.zone=b.dataset.zgo;ui.op["zone:"+ui.zone]=true;ui.op["n:3.2"]=true;ui.zonesOnWall=true;ui.tab="places";renderEditor();worldKick()},true);
/* each game row's demo: the hunt plays on the phone (its order, its count, a find's form, who is offered it) */
/* a game row's kind (round P10.6: each kind's module answers for its own rows) */
function gameOfKey(key){var m=/^D\.wall\.games\.(\d+)\./.exec(key);return m?D.wall.games[+m[1]]||null:null}
rowDemos(function(key){var g=gameOfKey(key);if(g&&g.kind==="hunt")return{wall:true,wait:0,act:function(){if(ui.hunt)huntEnd("demo");huntStart("the Editor's demo")},ring:".hunt-card"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("hunt.hints",{cls:"remark",priority:20,pace:"own",name:"A hunt's hint ladder",node:"6.5",unity:"HuntHintRule"});
