/* The time loupe and What changed (round 80 % · Play and extras, calls 178, 202; study _4.8 W5, G3, Q8; the rules: world/time-play-plan.js
   loupeStops, loupeStopPick, loupeCircle, whatChanged, loupeOver, loupeHold):
   - W5, the loupe: a round glass about a third of the screen's width that the visitor drags over the wall; inside it the wall is at
     another stop (today by default; the stop chip on its rim changes it: the home and the stops with patches on a region), outside it the
     wall stays as it is. Inside: the painting, then that stop's region patches (the ash of 1755, the arcades of 1758, today's river
     front) and the places gone by then in their Lost look. Where nothing changed the rim turns dashed with "No change here", so what stayed
     the same is part of the lesson. Two looks (3.1 › Time › The time loupe › Look): the clear glass at the wall's own scale (the default:
     the other time sits exactly on the real tiles) and the magnifier (1.6x). Fun: "the magic glass", bigger. Calm: Off by default (its
     own switch). Reduce Motion: no ripple at its rim. Text L: the stop chip large, under the glass.
   - G3, What changed: the glass finds the changes between the wall's stop and the glass's (the palace's arcades, the places lost): one
     held in the glass's middle for a second is found (a tick on the rim's counter, the guide's line); three found give the Time detective
     stamp in the album (Fun's main use); Expert's "What stayed" finds three places still standing.
   - Ways in: the ✦ menu's Time loupe (Fun: Magic glass), On / Off and its default stop on 3.1 › Time.
   Unity PROPOSED: TimeLoupeView (a UI Toolkit ring over the AR view, dragged), a stencil-masked TimePatch layer under a screen-space circle
   (Shader Graph: the circle's middle and radius as material properties set by the drag), WallHunt with TimeStop pairs. */
["tl_title","tl_title_fun","tl_menu_line","tl_menu_line_fun","tl_same","tl_same_fun","tl_close","tl_stop_aria","tl_open_line","tl_find","tl_stayed","tl_found_line","tl_done_line","tl_stayed_line","tl_count"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
D.wall.medals.push({id:"tm_detective",name:T("Time detective","Detetive do tempo"),icon:"search",of:"time",count:TLOUPE_RULES.finds,hint:T("Find three changes with the magic glass","Encontra três mudanças com a lupa mágica")});
var TL={raf:0,last:0,drawn:null};

/* ----- the state: ui.tl {x, y (its middle on the screen, px), stop, game} ----- */
function tlOn(){var L0=D.wall.time.loupe;return!!L0&&(L0.on===true||L0.on==="true")&&!!axisOf("years")}
function tlOffered(){return tlOn()&&worldOn()&&ui.stop==="closed"&&!G.scene&&!G.story&&!ui.tl&&(!motionCalm()||D.wall.time.loupe.calm===true||D.wall.time.loupe.calm==="true")}
function tlScene(){return(D.wall.scenes||[]).filter(function(x){return x.id==="quake1755"})[0]||null}
function tlCur(){var A=axisOf("years");return A.stops[timeStop(A,timeState().years)].id}
function tlStops(){return loupeStops(tlScene(),tlCur())}
/* open it at the screen's middle on the author's stop; o {game: "changed" | "stayed" | "" (Fun: What changed at once), x, y} */
function tlOpen(o){o=o||{};if(!tlOn())return false;if(ui.tc)tcHide();if(overlayOn("ask"))setOverlay("ask",false);/* (P10.13, item 204: the glass never opens under Ask's panel) */var W=ph.offsetWidth,H=ph.offsetHeight,c=loupeCircle(o.x!=null?o.x:W/2,o.y!=null?o.y:H*0.46,W,H,audienceNow());
  ui.tl={x:c.x,y:c.y,r:c.r,stop:loupeStopPick(tlStops(),o.stop||D.wall.time.loupe.stop),game:null,said:{},t0:performance.now()};setTimeout(tlModels,0);
  var g=o.game!=null?o.game:audienceNow()==="fun"?"changed":"";if(g)tlGame(g);else tlSay("tl_open_line");tlDraw();worldKick();emit("tl.opened",ui.tl.stop);return true}
function tlClose(){var el=ph.querySelector(".tlp");if(el)el.remove();ui.tl=null;worldKick();tlModels();emit("tl.closed")}
/* the game: the changes between the wall's stop and the glass's (Expert's "What stayed": the places standing at both) */
function tlGame(kind){var T0=ui.tl;if(!T0)return;T0.game={kind:kind,from:tlCur(),to:T0.stop,finds:tlFinds(kind,tlCur(),T0.stop),found:[],hold:null,done:false};tlSay(kind==="stayed"?"tl_stayed_line":"tl_open_line")}
function tlFinds(kind,from,to){var sc=tlScene(),s=waStub({sc:1}),B=s?waBox(s):null,pats=[];
  if(B)loupePatched(sc).forEach(function(k){pats.push({stop:k,key:k,box:B,name:L((actOf(sc,k)||{}).name||T(k,k))})});
  var places=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){var r=22;return{id:p.id,name:L(p.name),p:p,box:{x0:p.pos.x-r,y0:p.pos.y-r,x1:p.pos.x+r,y1:p.pos.y+r}}});
  return whatChanged(from,to,{patches:pats,places:places,kind:kind})}
function tlSay(k){var T0=ui.tl;if(!T0||T0.said[k])return;T0.said[k]=1;say(TXT(k),function(){},function(){})}

/* ----- the glass in wall units (for the drawing and the finds) ----- */
function tlWall(){var T0=ui.tl,e=WORLD.env;if(!T0||!e)return null;var w=worldFromScreen(T0.x,T0.y),w2=worldFromScreen(T0.x+T0.r,T0.y);return{x:w.x,y:w.y,r:Math.abs(w2.x-w.x)}}
/* the glass's stop's year, and whether anything changes inside it (the rim's "No change here") */
function tlChanges(){var T0=ui.tl,c=tlWall();if(!T0||!c)return[];return tlFinds("changed",tlCur(),T0.stop).filter(function(f){var b=f.box,dx=Math.max(b.x0-c.x,0,c.x-b.x1),dy=Math.max(b.y0-c.y,0,c.y-b.y1);return Math.hypot(dx,dy)<=c.r})}

/* ----- the drawing: inside the glass the painting, then its stop's patches; the places gone by then take the Lost look ----- */
on("world.drawUnder",function(e){var T0=ui.tl;TL.drawn=null;if(!T0||!worldOn())return;var c=tlWall();if(!c)return;WORLD.busy=true;var s=waStub(e);if(!s)return;var B=waBox(s),x=e.ctx,mag=D.wall.time.loupe.look==="magnify"?TLOUPE_RULES.magnify:1;
  x.save();x.beginPath();x.arc(c.x,c.y,c.r,0,7);x.clip();
  var e2=e;if(mag!==1){var b0=e.base,kx=b0[0];e2=Object.assign({},e,{base:[kx*mag,0,0,kx*mag,b0[4]+kx*c.x*(1-mag),b0[5]+kx*c.y*(1-mag)]});x.setTransform.apply(x,e2.base)}
  wsPic(x,{x0:c.x-c.r/mag-2,y0:c.y-c.r/mag-2,x1:c.x+c.r/mag+2,y1:c.y+c.r/mag+2},0,0);
  if(T0.stop!=="c1700")waStop(e2,s,B,T0.stop,1);
  x.restore();TL.drawn={stop:T0.stop,c:{x:Math.round(c.x),y:Math.round(c.y),r:Math.round(c.r)},mag:mag};tlTick()});
/* a place under the glass shows its state at the glass's stop (the Lost look after its Lost year); the rest are as the wall's time */
on("world.placeTime",function(p){var T0=ui.tl,c=T0&&tlWall();if(!c||Math.hypot(p.pos.x-c.x,p.pos.y-c.y)>c.r)return;var y=timeYear("years",stopIndex("years",T0.stop)),st=placeAt(p,y).state;
  if(st==="gone")return{a:1,grow:1,gone:true,ring:false,tag:fmt(TXT("tm_lost_tag"),String(placeAt(p,y).lostIn))};if(st==="before")return{a:0.25,grow:0.8,ring:false}});

/* a place's own uses (its model standing on the wall among them) wait while the glass over it shows it gone or not yet built: the glass
   shows the other time without the present's model in front of it */
on("life.timeWait",function(o){var T0=ui.tl,c=T0&&o&&o.p&&tlWall();if(!c||Math.hypot(o.p.pos.x-c.x,o.p.pos.y-c.y)>c.r*1.6)return;var st=placeAt(o.p,timeYear("years",stopIndex("years",T0.stop))).state;
  if(st==="gone"||st==="before")return"the time loupe shows it "+(st==="gone"?"gone":"not built yet")});
function tlModels(){if(typeof modelWallPlace==="function"&&(ph.querySelector("[data-m3dwall]")||ui.tl))modelWallPlace()}
/* ----- the game's frame: the find held in the glass's middle ----- */
function tlTick(){var T0=ui.tl,g=T0&&T0.game;if(!g||g.done)return;var now=performance.now(),dt=TL.last?Math.min(0.1,(now-TL.last)/1000):0;TL.last=now;var c=tlWall();if(!c)return;
  var left=g.finds.filter(function(f){return g.found.indexOf(f.id)<0}),over=loupeOver(left,c);g.hold=loupeHold(g.hold,over,dt);g.over=over?over.id:"";
  if(g.hold.found){g.found.push(g.hold.found);g.hold=null;feedback("tap");var f=g.finds.filter(function(x){return x.id===g.found[g.found.length-1]})[0];
    say(fmt(TXT("tl_found_line"),f?f.name:""),function(){},function(){});emit("tl.found",f&&f.id);
    if(g.found.length>=Math.min(TLOUPE_RULES.finds,g.finds.length)){g.done=true;var M=(D.wall.medals||[]).filter(function(m){return m.id==="tm_detective"})[0];if(M&&g.kind==="changed")albumStampAdd("medal:tm_detective",{kind:"medal",m:M,entry:"medal:tm_detective"});
      setTimeout(function(){say(TXT("tl_done_line"),function(){},function(){})},900);emit("tl.done",g.kind)}
    tlDraw()}}

/* ----- the ring on the screen (DOM over the wall: Unity's UI Toolkit ring) ----- */
function tlDraw(){var T0=ui.tl;if(!T0)return;var el=ph.querySelector(".tlp");if(!el){el=document.createElement("div");el.className="tlp";el.setAttribute("role","group");ph.appendChild(el)}
  var fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0,same=!tlChanges().length,g=T0.game,st=stopOf("years",T0.stop);
  el.className="tlp"+(fun?" tlp--fun":"")+(big?" tlp--big":"")+(same?" tlp--same":"")+(D.wall.time.loupe.look==="magnify"?" tlp--mag":"")+(motionOf("transition")!=="play"?" tlp--still":"");
  el.style.left=(T0.x-T0.r)+"px";el.style.top=(T0.y-T0.r)+"px";el.style.width=el.style.height=(2*T0.r)+"px";el.setAttribute("aria-label",TXT(fun?"tl_title_fun":"tl_title"));
  var word=st?(fun&&st.fun?L(st.fun):(st.date&&st.date!=="today"?st.date+" · ":"")+L(st.name)):"";
  var h='<div class="tlp__glass" data-tldrag="1"></div><button type="button" class="tlp__stop" data-tlstop="1" aria-label="'+esc(fmt(TXT("tl_stop_aria"),word))+'">'+esc(word)+' <span aria-hidden="true">'+uiIcon("chev")+'</span></button>'+
    '<button type="button" class="tlp__x" data-tlclose="1" aria-label="'+TXH("tl_close")+'">'+uiIcon("close")+'</button>'+(same?'<span class="tlp__same">'+TXH(fun?"tl_same_fun":"tl_same")+'</span>':"")+
    (g?'<span class="tlp__count" aria-live="polite">'+esc(fmt(TXT("tl_count"),fmtNum(g.found.length),fmtNum(Math.min(TLOUPE_RULES.finds,g.finds.length))))+'</span>':'<span class="tlp__acts">'+
      compHtml("chip",{label:TXT("tl_find"),icon:"search",kind:"suggestion",attrs:' data-tlgame="changed"'})+(audienceNow()==="expert"?compHtml("chip",{label:TXT("tl_stayed"),icon:"check",kind:"suggestion",attrs:' data-tlgame="stayed"'}):"")+'</span>');
  if(el._h!==h){el._h=h;el.innerHTML=h}}
/* the drag: the glass follows the finger (no inertia: Calm's rule for everyone), kept inside the screen */
/* on the document, in the capture phase: before the wall's own drag (its pan) sees the finger, so the wall stays put under the glass */
document.addEventListener("pointerdown",function(e){var g=e.target.closest&&e.target.closest("[data-tldrag]");if(!g||!ui.tl)return;e.preventDefault();e.stopPropagation();var T0=ui.tl,r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth;
  T0.drag={dx:(e.clientX-r.left)/q-T0.x,dy:(e.clientY-r.top)/q-T0.y,id:e.pointerId};try{g.setPointerCapture(e.pointerId)}catch(x){}},true);
document.addEventListener("pointermove",function(e){var T0=ui.tl;if(!T0||!T0.drag)return;e.preventDefault();e.stopPropagation();var r=ph.getBoundingClientRect(),q=r.width/ph.offsetWidth,c=loupeCircle((e.clientX-r.left)/q-T0.drag.dx,(e.clientY-r.top)/q-T0.drag.dy,ph.offsetWidth,ph.offsetHeight,audienceNow());
  T0.x=c.x;T0.y=c.y;tlDraw();worldKick();tlModels()},true);
document.addEventListener("pointerup",function(e){if(ui.tl&&ui.tl.drag){e.stopPropagation();ui.tl.drag=null;tlDraw()}},true);
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-tlstop],[data-tlclose],[data-tlgame]");if(!t||!ui.tl)return;e.preventDefault();e.stopPropagation();feedback("tap");
  if(t.dataset.tlclose){tlClose();return}if(t.dataset.tlgame){tlGame(t.dataset.tlgame);tlDraw();return}
  ui.tl.stop=loupeNext(tlStops(),ui.tl.stop,1);if(ui.tl.game&&!ui.tl.game.done)tlGame(ui.tl.game.kind);tlDraw();worldKick();tlModels()},true);
/* the drag's keyboard twin: the arrow keys move the glass (a tenth of its size a press) while it is open */
document.addEventListener("keydown",function(e){var T0=ui.tl;if(!T0||!/^Arrow/.test(e.key)||e.target.closest&&e.target.closest("#ed"))return;var d=T0.r*0.2,c=loupeCircle(T0.x+(e.key==="ArrowRight"?d:e.key==="ArrowLeft"?-d:0),T0.y+(e.key==="ArrowDown"?d:e.key==="ArrowUp"?-d:0),ph.offsetWidth,ph.offsetHeight,audienceNow());
  T0.x=c.x;T0.y=c.y;tlDraw();worldKick()});
on("renderPhone.after",function(){if(ui.tl&&!worldOn())tlClose();else if(ui.tl)tlDraw()});
on("timeChanged",function(e){if(ui.tl&&e&&e.axis==="years"){var offs=tlStops();if(offs.indexOf(ui.tl.stop)<0)ui.tl.stop=loupeStopPick(offs,D.wall.time.loupe.stop);tlDraw()}});
on("scene.play",function(){if(ui.tl)tlClose()});on("story.started",function(){if(ui.tl)tlClose()});

/* ----- the ✦ menu: Time loupe (Fun: Magic glass) ----- */
on("gb.items",function(out){if(!tlOffered())return out;var i=out.indexOf("time");out=out.slice();out.splice(i>=0?i+1:out.length,0,"loupe");return out});
on("gb.item",function(k){if(k==="loupe"){var fun=audienceNow()==="fun";return{title:TXT(fun?"tl_title_fun":"tl_title"),line:TXT(fun?"tl_menu_line_fun":"tl_menu_line"),icon:"search"}}});
on("gb.go",function(k){if(k!=="loupe")return;gbMenu(false);tlOpen({});return true});

/* ----- the voice registry ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["tl_open_line","the glass opens"],["tl_found_line","a change found"],["tl_done_line","three found"],["tl_stayed_line","What stayed"]].forEach(function(x){V.add("world/time-loupe","The time loupe · "+x[1]+who,fmt(V.tx(x[0]),"the arcades"))})})});

/* ----- the Editor: Places › The wall › Time › The time loupe (in place, inside the wall's time) ----- */
on("tm.rows",function(h){var b="D.wall.time.loupe",L0=D.wall.time.loupe,offs=loupeStops(tlScene(),"c1700");
  return h+fo("tm:loupe",'The time loupe <span class="sub">· '+(L0.on===true||L0.on==="true"?"On · opens on "+esc(tmStopWords(axisOf("years"),loupeStopPick(offs,L0.stop)))+" · "+(L0.look==="magnify"?"a magnifier":"a clear glass"):"Off")+'</span>',null,function(){
    return row("The time loupe",pseg(b+".on",["true","false"],["On","Off"]),"A glass the visitor drags over the wall: inside it the wall is at another stop, outside it as it is. In the ✦ menu as Time loupe (Fun: Magic glass). Unity: a stencil-masked TimePatch layer under a screen-space circle.")+
      row("Opens on",psel(b+".stop",offs.map(function(id){return[id,tmStopWords(axisOf("years"),id)]})),"The stop inside the glass when it opens; the chip on its rim moves through the home and the stops with patches on a region (the wall's own stop left out).")+
      row("Look",pseg(b+".look",["clear","magnify"],["A clear glass","A magnifier"]),"A clear glass keeps the wall's own scale, so the other time sits exactly on the real tiles (the default); a magnifier enlarges it "+TLOUPE_RULES.magnify+"x.")+
      row("At Calm",pseg(b+".calm",["false","true"],["Off","On"]),"A glass held up and dragged is tiring and moves a lot: Off at Calm by default.")+
      rowRo("What changed",TLOUPE_RULES.finds+" changes to find, each held "+TLOUPE_RULES.hold_s+" s in the glass's middle; Fun plays it at once, Expert from its chip (and What stayed)","A fixed rule (WhatChangedRule PROPOSED): the changes are the regions painted at the glass's stop and the places standing at one stop and gone at the other; three found give the Time detective stamp.")},4)});
rowDemos(function(key){if(/^D\.wall\.time\.loupe\./.test(key)||/^tx:tl_/.test(key))return{wall:true,wait:0,act:function(){if(G.scene)sceneEnd("aborted");if(ui.tl)tlClose();tlOpen({x:ph.offsetWidth*0.62,y:ph.offsetHeight*0.5})},ring:".tlp"}});
