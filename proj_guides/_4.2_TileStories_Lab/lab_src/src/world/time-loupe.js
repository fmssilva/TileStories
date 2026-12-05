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
   - (round Time, part 3) the glass fades in as it opens (a fade alone under Reduce Motion); its edge arrow on the rim points to the next
     change left (loupeArrow), none while one is inside; Expert's list under it: the changes of the wall's section under the glass
     (changesOfSection), each found ticked and each its How we know (a patch: its file's or its act's record's evidence; a place lost:
     what stands in its place today, else its card's dates; built: its card's Built; stayed: what stands today); the glass stays inside a
     scene or a story on the wall (it closes only for a story played as a film on the phone, which covers the wall); the Time detective
     stamp's own art (a $0 draft drawn in code: the glass over a clock, MEDAL_ART.detective).
   Unity PROPOSED: TimeLoupeView (a UI Toolkit ring over the AR view, dragged), a stencil-masked TimePatch layer under a screen-space circle
   (Shader Graph: the circle's middle and radius as material properties set by the drag), WallHunt with TimeStop pairs. */
["tl_title","tl_title_fun","tl_menu_line","tl_menu_line_fun","tl_same","tl_same_fun","tl_close","tl_stop_aria","tl_open_line","tl_find","tl_stayed","tl_found_line","tl_done_line","tl_stayed_line","tl_count","tl_list_head","tl_list_stayed","tl_how_gone","tl_how_gone_card","tl_how_built","tl_how_stayed","tl_arrow_aria"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
D.wall.medals.push({id:"tm_detective",name:T("Time detective","Detetive do tempo"),icon:"search",art:"detective",of:"time",count:TLOUPE_RULES.finds,hint:T("Find three changes with the magic glass","Encontra três mudanças com a lupa mágica")});
var TL={raf:0,last:0,drawn:null};
/* (round Time, part 3) the Time detective stamp's art (a $0 draft drawn in code, the theme's colours: the ink's line, the accent's handle
   and hands, the surface's glass): the glass held over a clock face, its tile's diamond behind */
/* not an icon (a medal picture made of strokes): drawn here, Unity a sprite */
MEDAL_ART.detective='<svg viewBox="0 0 48 48" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">'+
  '<path class="ts-stamp__tile" d="M24 4l20 20-20 20L4 24z" stroke-width="1.4"/><circle class="ts-stamp__lens" cx="21" cy="21" r="11.5"/>'+
  '<path d="M21 12.6v1.6M21 27.8v1.6M12.6 21h1.6M27.8 21h1.6" stroke-width="1.6"/><path class="ts-stamp__hand" d="M21 21v-5.6M21 21l4 2.6"/>'+
  '<path class="ts-stamp__hand" d="M29.6 29.6l7.8 7.8" stroke-width="5"/></svg>';

/* ----- the state: ui.tl {x, y (its middle on the screen, px), stop, game} ----- */
function tlOn(){var L0=D.wall.time.loupe;return!!L0&&(L0.on===true||L0.on==="true")&&!!axisOf("years")}
/* (round Time, part 3) offered inside a scene or a story on the wall too; never while a story plays as a film on the phone */
function tlOffered(){return tlOn()&&worldOn()&&ui.stop==="closed"&&!(G.story&&G.story.way==="film")&&!ui.tl&&(!motionCalm()||D.wall.time.loupe.calm===true||D.wall.time.loupe.calm==="true")}
function tlScene(){return(D.wall.scenes||[]).filter(function(x){return x.id==="quake1755"})[0]||null}
function tlCur(){var A=axisOf("years");return A.stops[timeStop(A,timeState().years)].id}
function tlStops(){return loupeStops(tlScene(),tlCur())}
/* open it at the screen's middle on the author's stop; o {game: "changed" | "stayed" | "" (Fun: What changed at once), x, y} */
function tlOpen(o){o=o||{};if(!tlOn())return false;if(ui.tc)tcHide();if(overlayOn("ask"))setOverlay("ask",false);/* (P10.13, item 204: the glass never opens under Ask's panel) */var W=ph.offsetWidth,H=ph.offsetHeight,c=loupeCircle(o.x!=null?o.x:W/2,o.y!=null?o.y:H*0.46,W,H,audienceNow());
  ui.tl={x:c.x,y:c.y,r:c.r,stop:loupeStopPick(tlStops(),o.stop||D.wall.time.loupe.stop),game:null,said:{},t0:performance.now()};setTimeout(tlModels,0);
  var g=o.game!=null?o.game:audienceNow()==="fun"?"changed":"";if(g)tlGame(g);else tlSay("tl_open_line");tlDraw();worldKick();emit("tl.opened",ui.tl.stop);return true}
function tlClose(){var el=ph.querySelector(".tlp");if(el)el.remove();var ls=ph.querySelector(".tlp-list");if(ls)ls.remove();ui.tl=null;worldKick();tlModels();emit("tl.closed")}
/* the game: the changes between the wall's stop and the glass's (Expert's "What stayed": the places standing at both) */
function tlGame(kind){var T0=ui.tl;if(!T0)return;T0.game={kind:kind,from:tlCur(),to:T0.stop,finds:tlFinds(kind,tlCur(),T0.stop),found:[],hold:null,done:false};tlSay(kind==="stayed"?"tl_stayed_line":"tl_open_line")}
function tlFinds(kind,from,to,n){var sc=tlScene(),s=waStub({sc:1}),B=s?waBox(s):null,pats=[];
  if(B)loupePatched(sc).forEach(function(k){pats.push({stop:k,key:k,box:B,name:L((actOf(sc,k)||{}).name||T(k,k))})});
  var places=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}).map(function(p){var r=22;return{id:p.id,name:L(p.name),p:p,box:{x0:p.pos.x-r,y0:p.pos.y-r,x1:p.pos.x+r,y1:p.pos.y+r}}});
  return whatChanged(from,to,{patches:pats,places:places,kind:kind,n:n})}
function tlSay(k){var T0=ui.tl;if(!T0||T0.said[k])return;T0.said[k]=1;say(TXT(k),function(){},function(){})}
/* (round Time, part 3) a change's How we know (Expert's list): a patch, the evidence of the file its act plays (else of its act's record);
   a place lost, what stands in its place today (its Today, from the map), else its card's dates; built, its card's Built; stayed, what
   stands today. f a find of tlFinds; the stops' years from the game's two stops */
function tlHow(f,from,to){var sc=tlScene();if(f.kind==="patch"){var a=actOf(sc,f.id.slice(6)),g=a&&a.media?mediaRec(a.media):null,r=a&&a.record?mediaRec("media:"+a.record):null,ev=function(x){return x&&x.evidence&&!mediaWordBlank(x.evidence.how)?L(x.evidence.how):""};return ev(g)||ev(r)}
  var p=placeById(f.id.slice(6));if(!p)return"";var td=p.today||{},tn=td.name?L(td.name):"",ys=[timeYear("years",stopIndex("years",from)),timeYear("years",stopIndex("years",to))].sort(function(x,y){return x-y});
  if(f.kind==="gone"){var lost=placeAt(p,ys[1]).lostIn;return td.state==="gone"&&tn?fmt(TXT("tl_how_gone"),String(lost),tn):fmt(TXT("tl_how_gone_card"),String(lost))}
  if(f.kind==="built")return fmt(TXT("tl_how_built"),String((p.built||[])[0]||""));return td.state==="standing"&&tn?fmt(TXT("tl_how_stayed"),tn):""}
/* (round Time, part 3) the changes left to find: the game's not found yet, else every change between the two stops */
function tlLeft(){var T0=ui.tl,g=T0&&T0.game;if(!T0)return[];return g?g.finds.filter(function(f){return g.found.indexOf(f.id)<0}):tlFinds("changed",tlCur(),T0.stop)}
/* the edge arrow on the screen: the rule's next change (loupeArrow), its angle from the glass's middle as the screen shows it */
function tlArrow(){var T0=ui.tl,c=tlWall();if(!T0||!c)return null;var a=loupeArrow(tlLeft(),c);if(!a)return null;var m=worldToScreen(a.mid.x,a.mid.y);
  return{id:a.id,deg:Math.round(Math.atan2(m.y-T0.y,m.x-T0.x)*180/Math.PI)}}
/* Expert's list: the changes of the section under the glass's middle (What stayed: what stayed there), each found ticked, each its How we know */
function tlList(){var T0=ui.tl,c=tlWall();if(!T0||!c||audienceNow()!=="expert")return null;var g=T0.game,kind=g&&g.kind==="stayed"?"stayed":"changed",from=g?g.from:tlCur(),to=T0.stop,
    all=tlFinds(kind,from,to,99),x=changesOfSection(all,wallSections().map(function(s){return{id:s.id,x0:s.x0,x1:s.x1,name:s.z.name}}),c.x);if(!x||!x.changes.length)return null;
  // a patch named by the scene's place and its act ("The Ribeira Palace · Today"), a place by its name
  var sp=placeById((tlScene()||{}).place);
  return{kind:kind,sec:x.sec,name:L(x.name),rows:x.changes.map(function(f){return{id:f.id,name:f.kind==="patch"&&sp?L(sp.name)+" · "+f.name:f.name,found:!!g&&g.found.indexOf(f.id)>=0,how:tlHow(f,from,to)}})}}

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
  el.className="tlp tlp--in"+(fun?" tlp--fun":"")+(big?" tlp--big":"")+(same?" tlp--same":"")+(D.wall.time.loupe.look==="magnify"?" tlp--mag":"")+(motionOf("transition")!=="play"?" tlp--still":"");
  el.style.left=(T0.x-T0.r)+"px";el.style.top=(T0.y-T0.r)+"px";el.style.width=el.style.height=(2*T0.r)+"px";el.setAttribute("aria-label",TXT(fun?"tl_title_fun":"tl_title"));
  var word=st?(fun&&st.fun?L(st.fun):(st.date&&st.date!=="today"?st.date+" · ":"")+L(st.name)):"";
  var h='<div class="tlp__glass" data-tldrag="1"></div><button type="button" class="tlp__stop" data-tlstop="1" aria-label="'+esc(fmt(TXT("tl_stop_aria"),word))+'">'+esc(word)+' <span aria-hidden="true">'+uiIcon("chev")+'</span></button>'+
    '<button type="button" class="tlp__x" data-tlclose="1" aria-label="'+TXH("tl_close")+'">'+uiIcon("close")+'</button>'+(same?'<span class="tlp__same">'+TXH(fun?"tl_same_fun":"tl_same")+'</span>':"")+
    (g?'<span class="tlp__count" aria-live="polite">'+esc(fmt(TXT("tl_count"),fmtNum(g.found.length),fmtNum(Math.min(TLOUPE_RULES.finds,g.finds.length))))+'</span>':'<span class="tlp__acts">'+
      compHtml("chip",{label:TXT("tl_find"),icon:"search",kind:"suggestion",attrs:' data-tlgame="changed"'})+(audienceNow()==="expert"?compHtml("chip",{label:TXT("tl_stayed"),icon:"check",kind:"suggestion",attrs:' data-tlgame="stayed"'}):"")+'</span>');
  // the edge arrow on the rim, pointing out to the next change (its middle on the rim at the angle)
  var ar=tlArrow();if(ar){var rad=ar.deg*Math.PI/180;h+='<span class="tlp__arrow" role="img" aria-label="'+TXH("tl_arrow_aria")+'" data-tlarrow="'+esc(ar.id)+'" style="left:'+(T0.r+T0.r*Math.cos(rad)).toFixed(1)+'px;top:'+(T0.r+T0.r*Math.sin(rad)).toFixed(1)+'px;rotate:'+ar.deg+'deg">'+uiIcon("chev")+'</span>'}
  if(el._h!==h){el._h=h;el.innerHTML=h}tlListDraw()}
/* Expert's list (DOM over the wall, Unity: a UI Toolkit panel under the ring): on the screen's half away from the glass, inside its gutters */
function tlListDraw(){var T0=ui.tl,x=T0?tlList():null,el=ph.querySelector(".tlp-list");if(!x){if(el)el.remove();return}
  if(!el){el=document.createElement("div");el.className="tlp-list";el.setAttribute("role","region");ph.appendChild(el)}el.setAttribute("aria-label",fmt(TXT(x.kind==="stayed"?"tl_list_stayed":"tl_list_head"),x.name));
  var low=T0.y<ph.offsetHeight*0.5;el.classList.toggle("tlp-list--low",low);el.classList.toggle("tlp-list--still",motionOf("transition")!=="play");
  el.style.top=low?"":(worldBand().y0+parseFloat(themeVar("--ts-touch-target")||48))+"px";el.style.bottom=low?(ph.offsetHeight*0.14).toFixed(0)+"px":"";
  var h='<b class="'+compCls("type",["eyebrow"])+'">'+esc(fmt(TXT(x.kind==="stayed"?"tl_list_stayed":"tl_list_head"),x.name))+'</b>'+
    compHtml("list",{rows:x.rows.map(function(r){return{tick:"start",read:r.found,title:r.name,line:r.how,attrs:' data-tlrow="'+esc(r.id)+'"'}})});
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
/* (round Time, part 3) the glass stays inside a scene or a story on the wall; a story played as a film on the phone covers the wall: closed */
on("story.started",function(s){if(ui.tl&&s&&s.way==="film")tlClose()});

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
