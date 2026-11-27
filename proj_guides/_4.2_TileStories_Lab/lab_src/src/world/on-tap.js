/* On tap (merge P4.1, from the frozen World Lab's 30_tap.js): a tap on a place shows its On-tap look (core/effects.js, kind "on tap",
   App › 1.3; a place's pick › its level's › the wall's default), resolved: its focus on the place (ring, pulse, spotlight), its tag (label,
   chip, compact card, immersive card, floating panel), its quick buttons (radial, capsule, in the tag, dock, tiles) and its screen card
   (none, peek, half). Story opens the card (doAction "card", at its opening stop); Tour and Ask are the router's other actions. The parts
   are the shared components (panel, iconButton, button); the look's form (the gate) names the class its motion keys on (.fx-still,
   .fx-reduced). Save puts the place in My list (P.favourites through favToggle, screen/you.js: the one list every ♥ writes). The media buttons (W's tap_actions "auto": a button shows
   only when the place's card has its medium): Then & now opens the place's Compare full screen (media/compare.js), Gallery its pictures
   in the viewer (media/gallery.js), 3D its model (media/model.js) and 360 its panorama (media/panorama.js), each reading the card's block
   by its key; App › 1.3 › On tap › Media buttons turns each Off. Every button is a round icon button in the one row of the look (call 60
   a), Story, Tour, Ask, Save and the media's, in the app's Button order (App › 1.3 › On tap), up to 8; a row that does not fit wraps,
   Story, Tour, Ask and Save on top and the media buttons below (call 62 b), every button whole and in view, no sideways scroll.
   The summary card (round P10.7c, study _4.6 S2): a place picked in the search (the loupe's places, world/wall-loupe.js) opens On tap
   from the search; while the place is off the screen (on the real 22.5 m wall a match is often metres away) its compact card is drawn
   docked at the foot instead of anchored: the place's picture, its symbol, name and distance, its summary, Story, ♥ (My list) and Take me
   there (round P10.7d: a route of one place, world/route-mine.js), ✕; the pointer names the place (pointers.target, world/pointing.js) and the wall keeps only the
   pointers (main.pointersOnly). When the visitor turns to it and the place comes into view, the card hands over to the place's own
   anchored look (one component, two placements). Reduce Motion: no rise. Expert: the condition after the category.
   Unity: OnTapLayout (the look), OnTapView (the parts on the phone's UI Toolkit layer over the camera; the wrap a flex-wrap row with its
   break element; PROPOSED: its Placement, Anchored or Docked). */

/* the On-tap components the looks pick by key (W's catalogue: a tag's kind and what it shows; a button set's kind, how many, words) */
var TAP_TAGS={tag_comp_1:{name:"Label",kind:"label"},tag_comp_2:{name:"Chip",kind:"chip",cat:true,summary:false},tag_comp_3:{name:"Compact card",kind:"card",cat:true,summary:true},
  tag_comp_4:{name:"Immersive card",kind:"immersive",cat:true,summary:true,buttons:true},tag_comp_5:{name:"Floating panel",kind:"panel",cat:false,summary:true,buttons:true}};
var TAP_ACTS={act_comp_1:{name:"Radial ring",kind:"radial",labels:true},act_comp_2:{name:"Capsule",kind:"capsule",labels:true},act_comp_3:{name:"Links in the tag",kind:"in_tag",labels:true},
  act_comp_4:{name:"Dock",kind:"dock",labels:true},act_comp_5:{name:"Tiles",kind:"tiles",labels:true}};
/* one row holds every button the place offers, up to 8 (call 60 a: the media's join Story, Tour, Ask and Save) */
var TAP_ROW_MAX=8;
/* the buttons a place offers, in the catalogue's order: Story (its card), Tour (its card's tour), Ask (the guide), Save (My list,
   screen/you.js: it stays on the place, its heart filled); a place whose story is not written yet offers none (its tag says Coming soon) */
var TAP_BUTTONS=[{a:"card",icon:"lines",word:"tap_story"},{a:"tour",icon:"tour",word:"tap_tour"},{a:"ask",icon:"spark",word:"tap_ask"},{a:"save",icon:"heart",word:"tap_save"}];
/* the media buttons: each On (App › 1.3 › On tap › Media buttons) when the place's card has the medium */
var TAP_MEDIA=[{a:"then_now",icon:"compare",word:"tap_then_now",has:function(p){return!!compareBlockOf(p.card)}},{a:"gallery",icon:"gallery",word:"tap_gallery",has:function(p){return galleryPics(p.card).length>0}},
  {a:"model_screen",icon:"ar",word:"tap_3d",has:function(p){return!!modelBlockOf(p.card)}},{a:"pano",icon:"compass",word:"tap_360",has:function(p){return!!panoBlockOf(p.card)}}];
/* the app's On tap: each media button's switch and the one row's order (App › 1.3 › On tap) */
D.app.onTap={then_now:"auto",gallery:"auto",model_screen:"auto",pano:"auto",order:["card","tour","ask","save","then_now","gallery","model_screen","pano"]};
function tapMedia(p){if(p.soon||!p.card)return[];return TAP_MEDIA.filter(function(m){return D.app.onTap[m.a]!=="off"&&m.has(p)})}
/* the place's buttons, in the app's order, at most 8; a place whose story is not written yet offers none (its tag says Coming soon) */
function tapButtons(p){if(p.soon||!p.card)return[];var all=TAP_BUTTONS.concat(tapMedia(p)),ord=D.app.onTap.order;
  return all.sort(function(a,b){return ord.indexOf(a.a)-ord.indexOf(b.a)}).slice(0,TAP_ROW_MAX)}
/* a row's buttons: Story, Tour, Ask and Save first, the media buttons after a break that shows only when the row does not fit (call 62 b:
   the media buttons wrap to a second row; every button in view, no sideways scroll) */
function tapRowHtml(btns,draw){var base=TAP_BUTTONS.map(function(b){return b.a}),h="",brk=false;
  btns.forEach(function(b,k){if(!brk&&k>0&&base.indexOf(b.a)<0&&base.indexOf(btns[k-1].a)>=0){h+='<i class="tap-break" aria-hidden="true"></i>';brk=true}h+=draw(b)});return h}
/* a row too wide for its place wraps at its break (measured on the phone): two rows, each button whole */
function tapRowsFit(d){[].forEach.call(d.querySelectorAll(".tap-row,.tap-capp,.tap-dock"),function(el){el.classList.remove("tap-wrap");if(el.scrollWidth>el.clientWidth+1&&el.querySelector(".tap-break"))el.classList.add("tap-wrap")})}
/* the place's On-tap look, resolved, with its components */
function tapLookOf(p){var r=placeLook(p,"on tap"),o=r.o;return{r:r,o:o,tag:TAP_TAGS[o.tag]||null,act:TAP_ACTS[o.actions]||null}}
/* the place's own picture: the wall's photo framed on its shapes (stands in for its hero picture); bx: a box of the wall (units) cut as it
   is, no margin (Compare's tiles on the wall in a tour on the wall, world/world-stage.js, so the cut lies exactly on the real tiles) */
function tapPicture(p,bx){var b=bx||placeBox(p),pl=D.wall.plane,pad=bx?0:0.18,w=bx?b.x1-b.x0:Math.max(40,b.x1-b.x0),h=bx?b.y1-b.y0:Math.max(30,b.y1-b.y0),x0=b.x0-w*pad,y0=b.y0-h*pad,bw=w*(1+2*pad),bh=h*(1+2*pad);
  return"background-image:url("+WALLS.lisbon.img()+");background-size:"+(pl.w/bw*100).toFixed(1)+"% "+(pl.h/bh*100).toFixed(1)+"%;background-position:"+(x0/(pl.w-bw)*100).toFixed(1)+"% "+(y0/(pl.h-bh)*100).toFixed(1)+"%"}

/* open, close, act */
function tapOpen(id,o){var p=D.wall.pois.filter(function(x){return x.id===id})[0];if(!p)return false;ui.tap={id:id,find:!!(o&&o.find)};WORLD.focus=id;WORLD.focusT0=performance.now()/1000;tapPaint();worldKick();emit("tap.opened",id);return true}
function tapClose(){var was=ui.tap;ui.tap=null;WORLD.focus=null;var l=ph.querySelector(".tapc:not(.tapdet)");if(l)l.remove();worldKick();if(was)emit("tap.closed",was.id)}
function tapAct(a){var p=ui.tap&&D.wall.pois.filter(function(x){return x.id===ui.tap.id})[0];if(!p)return;if(a==="save"){favToggle(p.id);tapPaint();return}
  // round P10.7d: Take me there leads there (world/route-mine.js: a route of one place)
  if(a==="take"){tapClose();firstAnswer("tap.take",p.id);return}tapClose();if(a==="close"){renderPhone(false);return}
  if(a==="soon")soonOpen(p.id);else if(a==="card"||a==="tour")doAction(a,p.card,"tap",p.id);else if(a==="ask")doAction("ask",null,"tap");
  else if(a==="gallery")galleryOpen(p.card,0,"tap");else doAction(a,p.card,"tap",p.id)}

/* a look whose tag or buttons sit on the wall, lifted off it (on_wall, depth_cm: W's floating panels): how far those parts move from where
   they were laid out from the front as the phone turns (world/camera.js camLift: the parallax), null when nothing is lifted */
function tapLift(p,o){var w=o.on_wall||{};if(!(w.tag||w.actions)||!(o.depth_cm>0))return null;var g=camGeom(),pl=D.wall.plane,k=g.dw/pl.w;
  return camLift(g.ox+p.pos.x*k,g.oy+p.pos.y/pl.h*g.dh,o.depth_cm*pl.pxcm*k)}
/* the docked card stands over the guide's button and the mascot standing by it (their tops, measured on the phone) */
function tapDockLift(dd){var c=dd.querySelector(".tap-docked");if(!c)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,top=Infinity;
  [].forEach.call(ph.querySelectorAll(".gbtn-wrap,.gbtn-wrap *"),function(e){var r=e.getBoundingClientRect();if(r.width&&r.height&&r.bottom>pr.top+pr.height*0.6)top=Math.min(top,r.top)});
  if(top<Infinity)c.style.bottom=Math.max(0,(pr.bottom-top)/q+(parseFloat(themeVar("--ts-space-2"))||8)).toFixed(0)+"px"}
/* the summary card docked: a place opened from the search while it is off the screen */
function tapDocked(p){if(!ui.tap||!ui.tap.find||!p)return false;var s=worldToScreen(p.pos.x,p.pos.y);return!!(s.behind||s.x<0||s.x>ph.offsetWidth||s.y<0||s.y>ph.offsetHeight)}
/* the docked card: the place's picture, its symbol, name and distance, its summary (Expert: its condition after the category), its row
   (Story, ♥, Take me there: the way there, world/route-mine.js) and ✕; a Coming soon place opens its Coming soon state and has no row */
function tapDockHtml(p,T){var name=L(p.name),c=wallCat(p),far=wallFar(p.id),sum=p.soon?TXT("tap_soon_line"):L(p.summary),on=favOn(p.id),st=audienceNow()==="expert"&&p.status?conditionStep(p.status):null,
    open=p.soon?"soon":p.card?"card":"",b=function(a,icon,w,more){return compHtml("iconButton",{icon:icon,fill:a==="save"&&on,kind:a==="card"?"main":"",label:TXT(w),aria:TXT(w),attrs:' data-tapact="'+a+'"'+(more||""),hook:"tap-b"+(a==="save"&&on?" tap-b--on":"")})};
  return'<div class="tap-docked" role="group" aria-label="'+esc(name)+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-dockp",html:
    '<div class="tap-docktop"'+(open?' data-tapact="'+open+'"':"")+'><span class="tap-pic" style="'+tapPicture(p)+'"></span><span class="tap-words">'+
      '<b class="tap-name">'+uiIcon(c.symbol)+esc(name)+(far?'<small class="tap-far"> · '+esc(far)+'</small>':"")+'</b>'+(p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"")+
      '<span class="tap-sum">'+(st?'<b class="tap-cond">'+esc(L(st.row.name))+'</b> · ':"")+esc(sum)+'</span></span></div>'+
    compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("tap_close"),attrs:' data-tapact="close"',hook:"tap-dockx"})+
    (p.soon||!p.card?"":'<div class="tap-row tap-dockrow">'+b("card","lines","tap_story")+b("save","heart",on?"tap_saved":"tap_save",' aria-pressed="'+on+'"')+
      b("take","route","tap_take")+'</div>')})+'</div>'}
/* the layer: drawn for the open place at its place on the phone, each part from its component */
function tapPaint(){var old=ph.querySelector(".tapc:not(.tapdet)");if(old)old.remove();if(!ui.tap||!worldOn()||ui.stop!=="closed")return;
  var p=D.wall.pois.filter(function(x){return x.id===ui.tap.id})[0];if(!p)return;
  if(tapDocked(p)){var dd=document.createElement("div"),T0=tapLookOf(p),fm=T0.r.fx.form;dd.className="tapc tapc--docked"+(fm==="still"?" fx-still":fm==="reduced"?" fx-reduced":"");dd.dataset.tap=p.id;dd.innerHTML=tapDockHtml(p,T0);
    var w0=document.getElementById("wall");ph.insertBefore(dd,w0?w0.nextSibling:null);tapDockLift(dd);return}
  var T=tapLookOf(p),o=T.o,sw=worldToScreen(p.pos.x,p.pos.y),lift=tapLift(p,o),s=lift?{x:sw.x+lift.x,y:sw.y+lift.y}:sw,W=ph.offsetWidth,H=ph.offsetHeight,G=o.gap||0,above=o.place==="above"||o.place==="auto"&&s.y>H*0.46,
    name=L(p.name),cat=L(wallCat(p).name),catH=cat?uiIcon(wallCat(p).symbol)+esc(cat):"",sum=p.soon?TXT("tap_soon_line"):L(p.summary),tag=T.tag,act=T.act,inside=act&&act.kind==="in_tag"||tag&&tag.buttons&&!act,
    btns=tapButtons(p),form=T.r.fx.form,
    ib=function(b,lab){var sv=b.a==="save",on=sv&&favOn(p.id),w=on?"tap_saved":b.word;return compHtml("iconButton",{icon:b.icon,fill:on,kind:b.a==="card"?"main":"",label:lab?TXT(w):"",aria:TXT(w),attrs:' data-tapact="'+b.a+'"'+(sv?' aria-pressed="'+on+'"':""),hook:"tap-b"+(on?" tap-b--on":"")})},
    at=function(dy){return"left:"+Math.max(16,Math.min(W-16,s.x)).toFixed(0)+"px;"+(above?"bottom:"+(H-s.y+dy+G).toFixed(0)+"px":"top:"+(s.y+dy+G).toFixed(0)+"px")},h="";
  /* the focus on the place */
  if(o.focus==="spotlight")h+='<span class="tap-spot" style="--tx:'+sw.x.toFixed(0)+'px;--ty:'+sw.y.toFixed(0)+'px"></span>';
  if(o.focus==="ring")h+='<span class="tap-ring" style="left:'+sw.x.toFixed(0)+'px;top:'+sw.y.toFixed(0)+'px"></span>';
  if(o.focus==="pulse")h+='<span class="tap-ring tap-ring--pulse" style="left:'+sw.x.toFixed(0)+'px;top:'+sw.y.toFixed(0)+'px"></span>';
  /* the needle: a thin line from the place on the wall up to its lifted parts (seen from the side; from the front it has no length) */
  if(lift)h+='<span class="tap-needle" style="left:'+sw.x.toFixed(1)+'px;top:'+sw.y.toFixed(1)+'px;height:'+Math.hypot(lift.x,lift.y).toFixed(1)+'px;transform:rotate('+(Math.atan2(lift.y,lift.x)*180/Math.PI-90).toFixed(1)+'deg)"></span>';
  /* the tag: the words, the picture, the row of buttons inside it when the look says so */
  var row=inside&&btns.length?'<div class="tap-row">'+tapRowHtml(btns,function(b){return ib(b,true)})+'</div>':"",soon=p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"";
  if(tag)h+='<div class="tap-tag tap-tag--'+tag.kind+(inside&&btns.length>4?" tap-tag--many":"")+'" style="'+at(tag.kind==="panel"?48:22)+'"'+(p.soon?' data-tapact="soon"':p.card?' data-tapact="card"':"")+' role="group" aria-label="'+esc(name)+'">'+
    compHtml("panel",{kind:"glass",bare:true,hook:"tap-tagp",html:(tag.kind==="immersive"||tag.kind==="card"||tag.kind==="panel"?'<span class="tap-pic" style="'+tapPicture(p)+'"></span>':"")+
      '<span class="tap-words">'+(tag.cat&&cat?'<small class="tap-cat">'+catH+'</small>':"")+'<b class="tap-name">'+esc(name)+'</b>'+soon+(tag.summary&&sum?'<span class="tap-sum">'+esc(sum)+'</span>':"")+'</span>'+row})+'</div>';
  /* the buttons around the place, in a capsule, a dock or the screen card's tiles */
  if(act&&btns.length&&act.kind==="radial"){var n=btns.length,R=64+G+Math.max(0,n-4)*10,toC=Math.atan2(H*0.45-s.y,W/2-s.x),span=Math.min(Math.PI*(n>4?1.4:0.9),Math.PI*0.24*(n-1));
    btns.forEach(function(b,k){var an=toC-span/2+span*k/Math.max(1,n-1);h+='<div class="tap-rad" style="left:'+(s.x+Math.cos(an)*R).toFixed(0)+'px;top:'+(s.y+Math.sin(an)*R).toFixed(0)+'px">'+ib(b,act.labels)+'</div>'})}
  if(act&&btns.length&&act.kind==="capsule")h+='<div class="tap-cap" style="'+at(tag?(tag.kind==="chip"||tag.kind==="label"?92:200):22)+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-capp",html:tapRowHtml(btns,function(b){return ib(b,act.labels)})})+'</div>';
  if(act&&btns.length&&act.kind==="dock")h+='<div class="tap-dock">'+tapRowHtml(btns,function(b){return ib(b,act.labels)})+'</div>';
  if(o.sheet&&o.sheet!=="none")h+='<div class="tap-sheet tap-sheet--'+o.sheet+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-sheetp",html:(o.sheet==="half"?'<span class="tap-pic tap-pic--ban" style="'+tapPicture(p)+'"></span>':"")+
    '<small class="tap-cat">'+catH+'</small><b class="tap-name">'+esc(name)+'</b>'+soon+(sum?'<span class="tap-sum">'+esc(sum)+'</span>':"")+
    (act&&act.kind==="tiles"&&btns.length?'<div class="tap-row tap-row--tiles">'+tapRowHtml(btns,function(b){return ib(b,true)})+'</div>':"")+
    (p.soon?compHtml("button",{label:TXT("tap_open_card"),icon:"up",kind:"main",width:"full",attrs:' data-tapact="soon"'}):p.card?compHtml("button",{label:TXT("tap_open_card"),icon:"up",kind:"main",width:"full",attrs:' data-tapact="card"'}):"")})+'</div>';
  var d=document.createElement("div");d.className="tapc"+(form==="still"?" fx-still":form==="reduced"?" fx-reduced":"");d.dataset.tap=p.id;d.innerHTML=h;
  var w=document.getElementById("wall");ph.insertBefore(d,w?w.nextSibling:null);
  tapRowsFit(d);
  /* a centred part stays inside the phone's side margins (its own width, measured on the phone) */
  var m=parseFloat(themeVar("--ts-space-4"))||16;[].forEach.call(d.querySelectorAll(".tap-tag,.tap-cap"),function(el){var hw=el.offsetWidth/2,x=parseFloat(el.style.left);el.style.left=Math.max(m+hw,Math.min(W-m-hw,x)).toFixed(0)+"px"})}
/* a button or the tag: its action (a tap on the layer's empty part closes it, as a tap on the wall does) */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tapact]");if(!b||!ui.tap)return;e.stopPropagation();e.preventDefault();feedback("tap");tapAct(b.dataset.tapact)},true);
/* the layer follows the camera and every paint; it closes when the card opens, a tour starts or the wall is left */
on("camPaint.after",function(){if(ui.tap){tapPaint();if(ui.tap.find)mainPaint()}});
on("renderPhone.after",function(){if(ui.tap&&(!worldOn()||ui.stop!=="closed"||G.on))tapClose();else if(ui.tap)tapPaint()});
on("profileChanged",function(){if(ui.tap)tapPaint()});
/* the docked card: the place picked is the pointers' target, and the wall keeps only its pointers (the chrome steps back) */
on("pointers.target",function(){if(ui.tap&&ui.tap.find)return{id:ui.tap.id}});
on("main.pointersOnly",function(){var p=ui.tap&&placeById(ui.tap.id);if(p&&tapDocked(p))return true});

/* ----- a detail's summary card (round P10.7e, call 150 b; study _4.6 S8): a detail of the wall (a find of the hunt, Places › Zones) found
   by the search outside a game opens this docked card: its crop of the wall, "A detail · its section", its name, its Reader line (where to
   look) and Show me, ✕; no ♥ (a detail has no tour). Show me turns the camera to it and it glints, Azu says so. During a game a detail is
   never found (the game hides it: world/find.js's hint row). Unity (PROPOSED): OnTapView's detail form (Docked), WallZone's reader ----- */
ui.tapDet=null;
function tapDetailOpen(id){var z=zoneById(id);if(!z||!z.box)return false;tapClose();ui.tapDet={id:id,shown:false};tapDetailPaint();emit("tap.detail",id);return true}
function tapDetailClose(){var was=ui.tapDet;ui.tapDet=null;ph.querySelectorAll(".tapdet,.gdfound.tapdet-glint").forEach(function(x){x.remove()});if(was)emit("tap.detailClosed",was.id)}
/* the card: the crop, its eyebrow (A detail · the section), its name, the Reader line, Show me and ✕ */
function tapDetailHtml(z){var sec=wallSections().filter(function(x){return z.box.x0>=x.x0&&z.box.x0<x.x1})[0],rd=L(z.reader||"");
  return'<div class="tap-docked" role="group" aria-label="'+esc(L(z.name))+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-dockp",html:
    '<div class="tap-docktop"><span class="tap-pic" style="'+tapPicture(null,z.box)+'"></span><span class="tap-words"><small class="tap-cat">'+uiIcon("search")+esc(fmt(TXT("find_det_eye"),sec?L(sec.z.name):""))+'</small>'+
      '<b class="tap-name">'+esc(L(z.name))+'</b>'+(rd?'<span class="tap-sum">'+esc(rd)+'</span>':"")+'</span></div>'+
    compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("tap_close"),attrs:' data-tapdet="close"',hook:"tap-dockx"})+
    '<div class="tap-row tap-dockrow">'+compHtml("button",{label:TXT("find_det_show"),icon:"search",kind:"main",size:"s",attrs:' data-tapdet="show"'})+'</div>'})+'</div>'}
function tapDetailPaint(){var old=ph.querySelector(".tapdet");if(old)old.remove();var D0=ui.tapDet,z=D0&&zoneById(D0.id);if(!z||!worldOn()||ui.stop!=="closed"||ui.view!=="main")return;
  var dd=document.createElement("div");dd.className="tapc tapc--docked tapdet";dd.dataset.tapdet=D0.id;dd.innerHTML=tapDetailHtml(z);var w0=document.getElementById("wall");ph.insertBefore(dd,w0?w0.nextSibling:null);tapDockLift(dd);
  if(D0.shown){var m=zoneMid(z),g=huntGlint(worldToScreen(m.x,m.y)),e=ph.querySelector(".gdfound");if(e)e.classList.add("tapdet-glint")}}
/* Show me: the camera turns to the detail, it glints, Azu says so */
function tapDetailShow(){var D0=ui.tapDet,z=D0&&zoneById(D0.id);if(!z)return;var pl=D.wall.plane,m=zoneMid(z);D0.shown=true;
  /* Lab-only, as the hunt's (world/wall-hunt.js): the view comes nearer and may pass the picture's edges, so a detail low or high on the
     wall reaches the middle; in AR the phone simply points there */
  if(ui.camZoom<HUNT_LAB_ZOOM)ui.camZoom=camZoomClamp(HUNT_LAB_ZOOM);mainLookAt(m.x/pl.w,m.y/pl.h);var g=camGeom(),sx=g.W-g.dw,sy=g.H-g.dh;
  if(sx)ui.camX=camPanClamp((g.W/2-m.x/pl.w*g.dw)/sx);if(sy)ui.camY=camPanClamp((g.H/2-m.y/pl.h*g.dh)/sy);camPaint();renderPhone(false);tapDetailPaint();
  stopSpeech();say(TXT("find_det_shown"),function(){},function(){},{owner:"world/on-tap"});emit("tap.detailShown",D0.id)}
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-tapdet]");if(!b||!b.closest(".tapdet")||!ui.tapDet)return;e.stopPropagation();e.preventDefault();feedback("tap");
  if(b.dataset.tapdet==="close")tapDetailClose();else if(b.dataset.tapdet==="show")tapDetailShow()},true);
on("camPaint.after",function(){if(ui.tapDet)tapDetailPaint()});
on("cam.panRange",function(){if(ui.tapDet&&ui.tapDet.shown)return HUNT_LAB_PAN});
on("renderPhone.after",function(){if(ui.tapDet&&(!worldOn()||ui.stop!=="closed"||ui.view!=="main"||G.on))tapDetailClose();else if(ui.tapDet)tapDetailPaint()});
on("tap.opened",function(){if(ui.tapDet)tapDetailClose()});
