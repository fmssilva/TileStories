/* Put the tiles back (round P10.6, call 118 c; study _4.5 G4, §5.5; EDITOR_INDEX 6.0, 6.2). Unity (PROPOSED): WallPuzzle (a MonoBehaviour
   over the Main screen: the tray, the drag, the clock) with PuzzlePlan and SnapRule (plain C#, world/game-plan.js's rules), the pieces as
   quads under the wall root (their material the wall's texture at the piece's UVs), the gaps as cover-patch quads, a drop a raycast on
   the wall plane; a WallGame asset of kind Puzzle.
   - The game: D.wall.games[] of kind "puzzle", on one section of the wall (Places › Zones): the section shows gaps (a plaster cover patch
     on each piece's place, the detail faint through it, as H2's cover patch) and the pieces float beside the wall, in the tray of the
     game's card. Fun gets 3 big pieces with a magnetic snap (the gap glows as the piece comes near), Expert 5 smaller with a tighter snap
     (PUZZLE_FORMS: shown passively on Experiences › 6.0). The pieces are cut from the wall's picture (world/on-tap.js tapPicture).
   - The play: the visitor drags a piece onto the wall (it grows to its size on the wall as it is lifted); dropped within the snap it
     glides into its gap with a clink (the tiles_clink sound, the scenes' sound service: world/wall-scene.js) and the gap closes; else it
     floats back to the tray ("Nearly!"). The drag works in the wall's units (worldFromScreen), so the rest view's photo plays the same.
   - The end: the panel is whole again, Azu celebrates and tells what restorers really do.
   - Families: co-op, anyone moves any piece (one phone, no turns). Comfort: Reduce Motion fades a piece into place (no glide); Calm has
     no float bob. Never on a Solemn point (the open place's card is Solemn, or a Solemn scene plays). With the phone lowered or without
     the camera it plays on the rest view's photo.
   - The quest (world/wall-quest.js) uses the same play for one piece at a time (puzzleStart with a host: its piece, its words, its end).
   State: D.wall.games (6.2), ui.puzzle (playing: the pieces, the form, the host, the drag, the clinks). */
D.wall.games.push({id:"puzzle",kind:"puzzle",name:T("Put the tiles back","Põe os azulejos no lugar"),section:"sec_3",shown:"all"});
ui.puzzle=null;
COMP["exp:puzzle"]=["Experiences","Games › Put the tiles back"];
["pz_start","pz_miss","pz_restorer","pz_drag"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the clink (the first half second of the scenes' tiles_clink, quiet); Lab-only: the wall at its opening zoom, where a piece's size reads */
var PUZZLE_SND="media:sfx_tiles_clink",PUZZLE_CLINK={from:0.05,len:0.5,vol:0.7},PZ_LAB_ZOOM=1.1;
function puzzleGame(){return D.wall.games.filter(function(g){return g.kind==="puzzle"})[0]||null}
function puzzleSection(g){g=g||puzzleGame();return g?wallSections().filter(function(s){return s.id===g.section})[0]||null:null}
/* a Solemn point: the open place's card is Solemn and its place lies in the section, or a Solemn scene is offered or plays */
function puzzleSolemn(sec){if(firstAnswer("solemn.now")===true)return true;if(!D.poi.solemn||!sec)return false;var pid=ui.m&&ui.m.poi;
  return D.wall.pois.some(function(p){return p.card===pid&&p.pos.x>=sec.x0&&p.pos.x<=sec.x1})}
function puzzlePlayable(){var g=puzzleGame(),s=puzzleSection(g);return LAB.wall==="lisbon"&&!!g&&!!s&&huntShownFor(g,audienceNow())&&!puzzleSolemn(s)}
/* the section's pieces for an audience: its find zones' middles first (world/game-plan.js puzzlePieces) */
function puzzlePiecesFor(g,aud){var s=puzzleSection(g),f=puzzleFormOf(aud||audienceNow()),pl=D.wall.plane;if(!s)return[];
  var fz=(D.wall.zones||[]).filter(function(z){if(z.kind!=="find")return false;var m=zoneMid(z);return m.x>=s.x0&&m.x<=s.x1}).map(function(z){var m=zoneMid(z);return{id:z.id,x:m.x,y:m.y}});
  return puzzlePieces(s,fz,f.n,f.size,pl.w,pl.h)}
function puzzleOn(){return!!ui.puzzle}
function puzzleLeft(){var Z=ui.puzzle;return Z?Z.pieces.filter(function(p){return!p.placed}):[]}
/* a piece's box on the wall (wall units) and on the phone (px) */
function pzBox(p){var h=p.s/2;return{x0:p.x-h,y0:p.y-h,x1:p.x+h,y1:p.y+h}}
function pzScreen(p){var b=pzBox(p),a=worldToScreen(b.x0,b.y0),c=worldToScreen(b.x1,b.y1);return{l:a.x,t:a.y,w:c.x-a.x,h:c.y-a.y}}
/* the card floats above the wall at the top of the screen, under the search (the tray beside the wall): the gaps, often low on a panel
   (the river's shore), stay free between it and the action bar */
function pzCardPlace(d){var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,s=ph.querySelector(".mainc .mn-top"),m=parseFloat(themeVar("--ts-space-2"))||8,top=s&&s.getClientRects().length?(s.getBoundingClientRect().bottom-pr.top)/q+m:m*3;d.style.bottom="auto";d.style.top=Math.round(top)+"px"}
/* the band of the screen the gaps show in: under the card, over the action bar (phone px) */
function pzBand(){var c=ph.querySelector(".pz-card"),b=ph.querySelector(".mainc .mn-bar"),t0=c?c.offsetTop+c.offsetHeight:ph.offsetHeight*0.4,t1=b&&b.getClientRects().length?b.offsetTop:ph.offsetHeight;return{y0:t0,y1:t1}}
/* Lab-only: the phone turned so the gaps sit in the middle of that band (in AR the visitor faces the section); the pan may pass the
   picture's lower edge a little (cam.panRange) so a gap on the shore clears the bar */
var PZ_LAB_PAN=[-0.3,2.6];
function pzAim(x,y){var g=camGeom(),pl=D.wall.plane,B=pzBand();if(g.W!==g.dw)ui.camX=camPanClamp((g.W/2-x/pl.w*g.dw)/(g.W-g.dw));if(g.H!==g.dh)ui.camY=camPanClamp(((B.y0+B.y1)/2-y/pl.h*g.dh)/(g.H-g.dh));camPaint()}
on("cam.panRange",function(){if(ui.puzzle)return PZ_LAB_PAN});

/* ----- start, the card, the end. o: {host, pieces, eye, words, say, onDone} (the quest); none: the game on its section ----- */
function puzzleStart(why,o){o=o||{};if(!o.host&&!puzzlePlayable())return false;var g=puzzleGame(),f=puzzleFormOf(audienceNow());
  if(!o.host){if(G.on)stopTour();if(typeof rtEndRoute==="function"&&ui.route)rtEndRoute("the puzzle");if(ui.hunt)huntEnd("the puzzle",true);tapClose();if(ui.wl&&ui.wl.phase)wlClose("the puzzle");
    if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderPhone(false)}
  var pcs=(o.pieces||puzzlePiecesFor(g)).map(function(p){return{id:p.id,x:p.x,y:p.y,s:p.s,placed:false}});if(!pcs.length)return false;
  ui.puzzle={pieces:pcs,form:f,host:o.host||"",o:o,why:why||"",clinks:[],misses:0,done:false,t0:Date.now(),glint:{}};wsSndLoad(PUZZLE_SND);
  ui.camZoom=camZoomClamp(PZ_LAB_ZOOM);puzzlePaint();var s=o.host?null:puzzleSection(g);pzAim(s?(s.x0+s.x1)/2:pcs[0].x,pcs.reduce(function(a,p){return a+p.y},0)/pcs.length);
  if(typeof gdLog==="function")gdLog("event","put the tiles back starts ("+(why||"")+"): "+pcs.length+" pieces, snap "+f.tol);emit("puzzle.started",why||"",pcs.length);
  puzzlePaint();worldKick();if(o.say!==false){stopSpeech();say(o.say||TXT("pz_start"),function(){},function(){})}return true}
function puzzleEnd(why,quiet){var Z=ui.puzzle;if(!Z)return;ui.puzzle=null;ph.classList.remove("pz-on");ph.querySelectorAll(".pz-card,.pz-drag").forEach(function(x){x.remove()});if(!quiet)stopSpeech();emit("puzzle.ended",why||"");worldKick()}
function puzzleCardHtml(){var Z=ui.puzzle,o=Z.o,n=Z.pieces.length,got=n-puzzleLeft().length,big=["l","xl"].indexOf(profileNow().text)>=0;
  var eye=o.eye?o.eye(got,n):Z.done?TXT("pz_done_eye"):fmt(TXT("pz_eye"),fmtNum(got),fmtNum(n));
  var tray=Z.done?"":'<div class="pz-tray" role="list">'+Z.pieces.map(function(p,k){var b=pzBox(p);return p.placed?"":'<button type="button" role="listitem" class="pz-piece'+(Z.form.magnet?" pz-piece--big":"")+(Z.hint===p.id?" is-hint":"")+'" data-pz="'+esc(p.id)+'" aria-label="'+esc(fmt(TXT("pz_piece"),fmtNum(k+1)))+'" style="'+tapPicture(null,b)+'"></button>'}).join("")+'</div>';
  return compHtml("panel",{kind:"solid",hook:"pz-card rt-offer"+(big?" pz-card--l":""),attrs:' role="dialog" aria-label="'+TXH("pz_row")+'"',html:
    '<div class="hunt-top"><small class="'+compCls("type",["eyebrow"])+'">'+esc(eye)+'</small>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("pz_stop"),attrs:' data-pzk="stop"'})+'</div>'+
    '<p class="hunt-q">'+esc(Z.done?(o.doneWords||TXT("pz_whole")):o.words||TXT("pz_drag"))+'</p>'+(Z.note?'<p class="hunt-hint" role="status">'+esc(Z.note)+'</p>':"")+tray+
    (Z.done&&!o.host?'<div class="hunt-acts">'+compHtml("button",{label:TXT("pz_again"),kind:"tonal",size:"s",attrs:' data-pzk="again"'})+compHtml("button",{label:TXT("pz_done"),kind:"main",size:"s",attrs:' data-pzk="stop"'})+'</div>':
      Z.done?"":'<div class="hunt-acts">'+compHtml("button",{label:TXT("hunt_hint"),kind:"tonal",size:"s",icon:"spark",attrs:' data-pzk="hint"'})+'</div>')})}
function puzzlePaint(){ph.querySelectorAll(".pz-card").forEach(function(x){x.remove()});var Z=ui.puzzle;ph.classList.toggle("pz-on",!!Z);if(!Z||ui.view!=="main")return;
  var w=document.createElement("div");w.innerHTML=puzzleCardHtml();var d=w.firstChild;if(!d)return;ph.appendChild(d);pzCardPlace(d)}
on("renderPhone.after",function(){if(ui.puzzle)puzzlePaint()});on("profileChanged",function(){if(ui.puzzle)puzzlePaint()});on("screenChanged",function(){if(ui.puzzle)puzzlePaint()});
/* paused: Ask about the view, a Solemn scene, a screen over the wall (the drag takes nothing then) */
function puzzlePaused(){return overlayOn("ask")||firstAnswer("solemn.now")===true||ui.view!=="main"||ui.stop!=="closed"||overlayOn("settings")}
/* all back: the host's end (the quest), or Azu celebrates and tells what restorers do */
function puzzleWhole(){var Z=ui.puzzle;Z.done=true;emit("puzzle.done",Z.pieces.length);if(typeof gdLog==="function")gdLog("event","put the tiles back: the panel is whole again");
  if(Z.o.onDone){var cb=Z.o.onDone;puzzleEnd("whole",true);cb();return}
  azCelebrate("the panel is whole again");puzzlePaint();stopSpeech();say(TXT("pz_restorer"),function(){},function(){})}

/* ----- the drag: a piece lifted from the tray follows the finger at its size on the wall; dropped, the snap decides ----- */
var PZ_DRAG=null;
ph.addEventListener("pointerdown",function(e){var Z=ui.puzzle,b=e.target.closest&&e.target.closest("[data-pz]");if(!Z||!b||Z.done||puzzlePaused())return;var p=Z.pieces.filter(function(q){return q.id===b.dataset.pz})[0];if(!p||p.placed)return;
  e.preventDefault();e.stopPropagation();var sr=pzScreen(p),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,d=document.createElement("div");d.className="pz-drag";d.setAttribute("aria-hidden","true");d.style.cssText=tapPicture(null,pzBox(p));
  d.style.width=sr.w+"px";d.style.height=sr.h+"px";ph.appendChild(d);PZ_DRAG={p:p,el:d,src:b,q:q,id:e.pointerId,w:sr.w,h:sr.h};b.classList.add("is-lifted");pzMove(e);feedback("tap")},true);
document.addEventListener("pointermove",function(e){if(PZ_DRAG&&e.pointerId===PZ_DRAG.id)pzMove(e)},true);
document.addEventListener("pointerup",function(e){if(PZ_DRAG&&e.pointerId===PZ_DRAG.id)pzDrop(e)},true);
document.addEventListener("pointercancel",function(e){if(PZ_DRAG&&e.pointerId===PZ_DRAG.id){pzBack(PZ_DRAG);PZ_DRAG=null}},true);
/* the piece's middle under the finger (phone px), its wall point, and the magnet's glow (Fun) */
function pzMove(e){var D0=PZ_DRAG,pr=ph.getBoundingClientRect(),x=(e.clientX-pr.left)/D0.q,y=(e.clientY-pr.top)/D0.q;D0.x=x;D0.y=y;D0.el.style.left=(x-D0.w/2)+"px";D0.el.style.top=(y-D0.h/2)+"px";
  var Z=ui.puzzle,w=worldFromScreen(x,y),near=Z.form.magnet&&snapNear(w,D0.p,Z.form.tol);if(near!==!!Z.near){Z.near=near?D0.p.id:null;worldKick()}}
function pzDrop(e){var D0=PZ_DRAG,Z=ui.puzzle;PZ_DRAG=null;if(!Z){D0.el.remove();return}pzMove2(D0,e);var w=worldFromScreen(D0.x,D0.y),r=snapRule(w,D0.p,Z.form.tol);Z.near=null;
  emit("puzzle.drop",D0.p.id,Math.round(r.d*10)/10,r.snap);if(r.snap){pzPlace(D0,r.d);return}Z.misses++;Z.note=TXT("pz_miss");pzBack(D0);puzzlePaint();stopSpeech();say(TXT("pz_miss"),function(){},function(){})}
function pzMove2(D0,e){var pr=ph.getBoundingClientRect();D0.x=(e.clientX-pr.left)/D0.q;D0.y=(e.clientY-pr.top)/D0.q}
/* not within the snap: the piece floats back to the tray */
function pzBack(D0){var el=D0.el,t=D0.src&&D0.src.isConnected?phRect(D0.src):null;if(D0.src)D0.src.classList.remove("is-lifted");
  if(t&&motionOf("transition")==="play"&&el.animate){var a=el.animate([{translate:"0 0",opacity:1},{translate:(t.l+t.w/2-D0.x)+"px "+(t.t+t.h/2-D0.y)+"px",opacity:0.3}],{duration:motionMs("fade"),easing:motionEase("out")});a.onfinish=function(){el.remove()}}else el.remove();worldKick()}
/* within the snap: it glides into its gap (Reduce Motion: it fades there), the clink, the gap closes */
function pzPlace(D0,d){var Z=ui.puzzle,p=D0.p,el=D0.el,sr=pzScreen(p);p.placed=true;p.d=Math.round(d*10)/10;Z.note="";Z.glint[p.id]=performance.now();Z.hint=null;
  var fin=function(){el.remove();worldKick()};
  if(motionOf("transition")==="play"&&el.animate){var a=el.animate([{left:el.style.left,top:el.style.top},{left:sr.l+"px",top:sr.t+"px"}],{duration:motionMs("fade"),easing:motionEase("out"),fill:"forwards"});a.onfinish=fin}
  else{el.style.left=sr.l+"px";el.style.top=sr.t+"px";el.classList.add("pz-fade");setTimeout(fin,motionMs("fade"))}
  pzClink();haptic();feedback("done");if(typeof gdLog==="function")gdLog("event","put the tiles back: "+p.id+" in its gap ("+p.d+" units off, snap "+Z.form.tol+")");emit("puzzle.placed",p.id,p.d);
  if(!puzzleLeft().length){puzzleWhole();return}puzzlePaint();worldKick()}
/* the clink: the first half second of tiles_clink, quiet; silent with the tour muted or the visitor's Sounds off (its why logged) */
function pzClink(){var Z=ui.puzzle,why=wsSndSilent(),rec={played:false,why:why};Z.clinks.push(rec);if(why)return rec;var b=wsSndLoad(PUZZLE_SND);if(!b){rec.why=b===false?"its file did not load":"its file is still loading";return rec}
  try{if(actx.state==="suspended")actx.resume();var src=actx.createBufferSource(),gn=actx.createGain();src.buffer=b;gn.gain.value=PUZZLE_CLINK.vol;src.connect(gn);gn.connect(actx.destination);src.start(0,PUZZLE_CLINK.from,PUZZLE_CLINK.len);rec.played=true}catch(e){rec.why="Web Audio: "+e.message}return rec}
/* A hint: the next piece's gap glows and its tile in the tray stands out, for a moment */
function puzzleHint(){var Z=ui.puzzle,p=puzzleLeft()[0];if(!p)return;Z.hint=p.id;Z.hintAt=performance.now();emit("puzzle.hint",p.id);puzzlePaint();worldKick()}
ph.addEventListener("click",function(e){var Z=ui.puzzle,b=e.target.closest&&e.target.closest("[data-pzk]");if(!Z||!b)return;e.stopPropagation();e.preventDefault();feedback("tap");var k=b.dataset.pzk;
  if(k==="stop")puzzleEnd("the visitor stopped it");else if(k==="hint")puzzleHint();else if(k==="again"){puzzleEnd("again",true);puzzleStart("Play again")}},true);

/* a gap on the wall: where the tile was, the bare mortar bed (a warm grey; the detail faint through it, so it is still found by looking:
   the painting round it tells where it belongs), a shadow on its upper and left edges (the tiles round it stand proud), and the warm mark
   round it when it glows (the magnet, a hint). Also the quest's gaps (world/wall-quest.js). Unity: a cover-patch quad (the mortar
   material at 80 %), its inner shadow in the material, the outline a LineRenderer */
function pzGapDraw(x,b,u,glow){var w=b.x1-b.x0,h=b.y1-b.y0,e=3*u;x.save();x.globalAlpha=0.8;x.fillStyle=c32(WALL_ART.silt,1);x.fillRect(b.x0,b.y0,w,h);x.globalAlpha=1;
  x.fillStyle=c32(WALL_ART.shade,0.35);x.fillRect(b.x0,b.y0,w,e);x.fillRect(b.x0,b.y0+e,e,h-e);x.lineWidth=1.5*u;x.strokeStyle=c32(WALL_ART.shade,0.5);x.strokeRect(b.x0,b.y0,w,h);
  if(glow){x.lineWidth=4*u;x.strokeStyle=themeVar("--ts-wall-mark");x.strokeRect(b.x0-2*u,b.y0-2*u,w+4*u,h+4*u)}x.restore()}
/* ----- the wall: each gap a plaster cover patch (the detail faint through it), the magnet's glow, a placed piece's glint ----- */
on("world.drawOver",function(e){var Z=ui.puzzle;if(!Z||LAB.wall!=="lisbon")return;var x=e.ctx,u=1/e.sc,now=performance.now(),still=motionOf("feedback")!=="play",col=themeVar("--ts-wall-mark");x.save();
  Z.pieces.forEach(function(p){var b=pzBox(p),w=b.x1-b.x0;
    if(!p.placed){pzGapDraw(x,b,u,Z.near===p.id||Z.hint===p.id&&now-Z.hintAt<2400);return}
    var at=Z.glint[p.id]?now-Z.glint[p.id]:-1;if(at<0||at>900||still)return;var q=at/900;x.globalAlpha=1-q;x.lineWidth=3*u;x.strokeStyle=col;x.strokeRect(b.x0-6*u*q,b.y0-6*u*q,w+12*u*q,w+12*u*q)});
  x.restore();WORLD.busy=true});
/* the rest view shows the wall's photo while it plays (its still form) */
on("wall.picture",function(){return ui.puzzle?true:undefined});

/* ----- the ways in: Explore's Games (beside the hunt), the Editor's Try ----- */
on("explore.games",function(rows){if(!puzzlePlayable())return rows;return rows.concat([{lead:{icon:"grid"},title:TXT("pz_row"),line:fmt(TXT("pz_row_line"),fmtNum(puzzlePiecesFor(puzzleGame()).length)),trail:{chev:1},attrs:' data-xpgame="puzzle" tabindex="0"'}])});
on("game.go",function(k,why){if(k==="puzzle")return puzzleStart(why)});

/* ----- the voice registry: the start, a near miss, the restorer's line; each audience ----- */
on("voice.lines",function(V){var O="world/wall-puzzle";if(!puzzleGame())return;V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";["start","miss","restorer"].forEach(function(k){V.add(O,"Put the tiles back · "+k+who,TXT("pz_"+k))})})});

/* ----- the Editor: Experiences › 6.0 Shared rules › Games (the snap, passive) ----- */
function puzzleRulesRows(){var f=PUZZLE_FORMS.fun,x=PUZZLE_FORMS.expert;
  return rowRo("Put it back: pieces and snap","Fun "+f.n+" big pieces ("+f.size+" units), a magnetic snap within "+f.tol+" units (the gap glows within "+2*f.tol+"); Expert "+x.n+" pieces ("+x.size+" units), a tighter snap within "+x.tol+" units","G4: Fun's big pieces forgive a shaky hand held up to the wall; Expert's are smaller and must sit nearly exactly. A code declaration (PuzzleForms, SnapRule, PROPOSED); a game sets none of its own.")+
    rowRo("Put it back: comfort","Reduce Motion: a piece fades into place; Calm: the pieces do not bob; never on a Solemn point; the phone lowered or no camera: the rest view's photo","Fixed rules (accessibility and the Solemn mood).")}
on("exp.gamerules",function(h){return h+puzzleRulesRows()});

/* ----- the Editor: Experiences › 6.2 › Put the tiles back (its section, its pieces in place, Shown, Try) ----- */
GAME_EDIT.puzzle={line:function(g){var s=puzzleSection(g),n=puzzlePiecesFor(g,"fun").length,x=puzzlePiecesFor(g,"expert").length;return{sub:"On "+(s?L(s.z.name):"no section")+" · Fun "+n+", Expert "+x+" pieces",count:x+" pieces"}},rows:function(g){
  var G0="D.wall.games."+D.wall.games.indexOf(g),ss=wallSections(),h=rowRo("Kind","Put the tiles back (G4)","A section shows gaps; the visitor drags each piece into its gap; it snaps with a clink and the mascot tells what restorers really do. Unity: WallPuzzle over a WallGame asset (PROPOSED).")+
    row("Its section",psel(G0+".section",ss.map(function(s,k){return[s.id,fmtNum(k+1)+". "+L(s.z.name)]})),"Which section shows the gaps (Places › Zones). The pieces are cut round its finds first, then spread over it.")+
    note("Its pieces, as the scope bar's audience plays them (Fun big and few, Expert smaller and more: 6.0).");
  puzzlePiecesFor(g).forEach(function(p,k){var z=zoneById(p.id);h+=row(fmtNum(k+1)+". "+(z?L(z.name):"A tile of the section"),'<span class="hunt-crop hunt-crop--ed" style="'+tapPicture(null,pzBox(p))+';aspect-ratio:1"></span>',z?"Round the find "+L(z.name)+" (Places › Zones), "+p.s+" units square.":"A tile spread over the section ("+Math.round(p.x)+", "+Math.round(p.y)+"), "+p.s+" units square.")});
  return h+row("Shown",pseg(G0+".shown",["all","fun","expert","never"],["Every visitor","Fun only","Expert only","Never"]),"Who is offered it (Explore's Games). Never on a Solemn point.")+
    row("Try",'<button class="del" type="button" data-pztry="1">Put the tiles back</button>',"The game on the phone now, for the scope bar's visitor.")+ownbar("exp:puzzle")+ownPanels("exp:puzzle")}};
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-pztry]");if(!b)return;e.stopPropagation();e.preventDefault();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.puzzle)puzzleEnd("tried again",true);goScreen("main",{stop:"closed"});renderPhone(false);puzzleStart("the Editor's Try")},true);
rowDemos(function(key){var g=gameOfKey(key);if(g&&g.kind==="puzzle")return{wall:true,wait:0,act:function(){if(ui.puzzle)puzzleEnd("demo",true);goScreen("main",{stop:"closed"});renderPhone(false);puzzleStart("the Editor's demo")},ring:".pz-card"}});
