/* On tap (merge P4.1, from the frozen World Lab's 30_tap.js; round M2, the developer's review of 2026-12-01): a tap on a place shows its
   On-tap look (core/effects.js, kind "on tap", App › 1.3; a place's pick › its level's › the wall's default), resolved: its focus on the
   place (ring, pulse, spotlight), its tag (label, chip, compact card, immersive card, floating panel), its buttons (radial, capsule, in the
   tag, dock, tiles) and its screen card (none, peek, half). The parts are the shared components (panel, iconButton, button).
   - The buttons are data (D.app.onTap.buttons, App › 1.3 › On tap › Buttons: add, remove, reorder): each {action, icon, word}, its
     action one of the app's one action registry (screen/router.js actionDef: card, guide, save, media, take, the media's, any a domain
     registers; its spec's offers(p) says whether the place offers it, stays keeps On tap open). One row, never wrapping, at most
     TAP_ROW_MAX (5; more: a warning in the Editor, the first 5 shown). The default: Story (the card), Guide (the guide on this place:
     its tour, else Ask), Save (My list, favToggle) and the media slot ("media"): a place offering one medium of D.app.onTap.media
     (Then & now, Gallery, 3D, 360: their actions in media/) shows that medium's button, several show Media, whose small chooser lists
     them. The summary card's row from the search is D.app.onTap.found (Story, Save, Take me there), the same kind of list.
   - In the world: the tag and its buttons (the float) are laid on the wall's plane (Placement On the wall, the default: the plane's own
     transform, world/camera.js camPlace) or face the phone, at the spot the solver picks (tapSpotSolve): the side with the most free wall
     within Line at most (cm on the real wall), clear of the place's box (its regions, its marker, its standing model), the other places'
     markers and models, the band of the search and the bar, the guide's button and the notices' dock; the side kept while it stays free.
     No free spot: the docked card at the foot. Its size: the tokens' at the default zoom, growing with a closer view up to TAP_SCALE.max.
     The Immersive card's float (the app's default look) is composed (round L2b, world/on-tap-compose.js): its body, picture, buttons,
     layers, line and route, marker, Media's kinds, facing (on the wall with the hinge past 30 deg, or facing the phone), entrance and
     idle are each a part of the resolved plan (a Recipe, each part overridable). W's other looks keep their own layouts and take the
     plan's Line and Facing. A look that lifts its parts off the wall (Floating panels: on_wall, depth_cm) always faces the phone, moved
     by camLift (the parallax) and tied by the needle.
   - Its entrance (the look's form, effectGate: cost light): the line draws from the marker, then the float arrives by the plan's
     Entrance, its buttons pop in one after another; Calm: the line still; Reduced: a fade; still: shown at once.
   The summary card (round P10.7c, study _4.6 S2): a place picked in the search while it is off the screen (often metres away on the
   real wall) is drawn docked at the foot: its picture, symbol, name and distance, its summary, Story, ♥ and Take me there (round P10.7d:
   a route of one place, world/route-mine.js), ✕; the pointer names the place (pointers.target, world/pointing.js) and the wall keeps
   only the pointers (main.pointersOnly). Turned to, the place's own look takes over. Expert: the condition after the category.
   Unity: OnTapLayout (the look), OnTapButtons (PROPOSED: the three lists of {action, icon, word}) over the ActionRegistry, OnTapView: the float a World Space UI Toolkit panel (PanelSettings.renderMode = PanelRenderMode.
   WorldSpace, its UIDocument's worldSpaceSize and pivot; Facing the phone: the panel's transform turned to the camera), the line a
   LineRenderer (alignment TransformZ: flat on the wall; the spring a coil of points), the docked card on the screen layer; PROPOSED:
   OnTapSpotRule (plain C#: the solver, EditMode-tested), OnTapPlacement (Wall · Phone). */

/* the On-tap components the looks pick by key (W's catalogue: a tag's kind and what it shows; a button set's kind, how many, words) */
var TAP_TAGS={tag_comp_1:{name:"Label",kind:"label"},tag_comp_2:{name:"Chip",kind:"chip",cat:true,summary:false},tag_comp_3:{name:"Compact card",kind:"card",cat:true,summary:true},
  tag_comp_4:{name:"Immersive card",kind:"immersive",cat:true,summary:true,buttons:true},tag_comp_5:{name:"Floating panel",kind:"panel",cat:false,summary:true,buttons:true}};
var TAP_ACTS={act_comp_1:{name:"Radial ring",kind:"radial",labels:true},act_comp_2:{name:"Capsule",kind:"capsule",labels:true},act_comp_3:{name:"Links in the tag",kind:"in_tag",labels:true},
  act_comp_4:{name:"Dock",kind:"dock",labels:true},act_comp_5:{name:"Tiles",kind:"tiles",labels:true}};
/* one row, never wrapping: at most this many shown (more is a warning in the Editor, never a lock) */
var TAP_ROW_MAX=5;
/* the app's On tap (App › 1.3 › On tap): the row's buttons, the media its media slot offers, the search's summary card's row (each a list of
   {action, icon, word}: an action of the one registry, screen/router.js actionDef) and how far its line reaches */
D.app.onTap={buttons:[{action:"card",icon:"lines",word:"tap_story"},{action:"guide",icon:"spark",word:"tap_guide"},{action:"save",icon:"heart",word:"tap_save"},{action:"media",icon:"image",word:"tap_media"}],
  media:[{action:"then_now",icon:"compare",word:"tap_then_now"},{action:"gallery",icon:"gallery",word:"tap_gallery"},{action:"model_screen",icon:"ar",word:"tap_3d"},{action:"pano",icon:"compass",word:"tap_360"}],
  found:[{action:"card",icon:"lines",word:"tap_story"},{action:"save",icon:"heart",word:"tap_save"},{action:"take",icon:"route",word:"tap_take"}],line_cm:60};
/* the float's Line, Picture, Button look and Facing are parts of the composer (world/on-tap-compose.js: a Recipe per Style, each part
   a design cell of its own) */
/* the float's size: the tokens' at the default zoom, growing with a closer view up to max (never under the tokens': readable) */
var TAP_SCALE={min:1,max:1.25};
/* a list's items the place offers, as buttons {a, icon, word}: each item's action registered (an unknown one is skipped, the Editor
   names it) and offered by the place (its spec's offers), its icon and word the item's, else the action's own */
function tapItems(list,p){if(p.soon||!p.card)return[];return(list||[]).filter(function(it){var sp=ACTION[it.action];return it.on!==false&&sp&&(!sp.offers||sp.offers(p))})
  .map(function(it){var sp=ACTION[it.action];return{a:it.action,icon:it.icon||sp.icon||"spark",word:it.word||sp.word||""}})}
/* the media the place offers (the media slot's, App › 1.3 › On tap › Media; the slot itself is never one of them) */
function tapMedia(p){return tapItems((D.app.onTap.media||[]).filter(function(it){return it.action!=="media"}),p)}
/* the media slot as an action: offered when the place has a medium; its chooser opens in place */
actionDef("media",{name:"The place's media (one: its own button; several: Media and its chooser)",icon:"image",word:"tap_media",stays:true,offers:function(p){return tapMedia(p).length>0},
  run:function(){if(ui.tap)ui.tap.media=!ui.tap.media;return true}});
/* the place's row: the app's buttons it offers, the media slot as its one medium's own button or Media with its chooser, at most
   TAP_ROW_MAX */
function tapButtons(p){var md=tapMedia(p);return tapItems(D.app.onTap.buttons,p).map(function(b){if(b.a!=="media")return b;
  return md.length===1?Object.assign({slot:true},md[0]):Object.assign({slot:true,media:md},b)}).slice(0,TAP_ROW_MAX)}
/* the place's On-tap look, resolved, with its components */
function tapLookOf(p){var r=placeLook(p,"on tap"),o=r.o;return{r:r,o:o,tag:TAP_TAGS[o.tag]||null,act:TAP_ACTS[o.actions]||null}}
/* the place's own picture: the wall's photo framed on its shapes (stands in for its hero picture); bx: a box of the wall (units) cut as it
   is, no margin (Compare's tiles on the wall in a tour on the wall, world/world-stage.js, so the cut lies exactly on the real tiles) */
function tapPicture(p,bx){var b=bx||placeBox(p),pl=D.wall.plane,pad=bx?0:0.18,w=bx?b.x1-b.x0:Math.max(40,b.x1-b.x0),h=bx?b.y1-b.y0:Math.max(30,b.y1-b.y0),x0=b.x0-w*pad,y0=b.y0-h*pad,bw=w*(1+2*pad),bh=h*(1+2*pad);
  return"background-image:url("+WALLS.lisbon.img()+");background-size:"+(pl.w/bw*100).toFixed(1)+"% "+(pl.h/bh*100).toFixed(1)+"%;background-position:"+(x0/(pl.w-bw)*100).toFixed(1)+"% "+(y0/(pl.h-bh)*100).toFixed(1)+"%"}

/* open, close, act */
function tapOpen(id,o){var p=D.wall.pois.filter(function(x){return x.id===id})[0];if(!p)return false;ui.tap={id:id,find:!!(o&&o.find),media:false,side:null,enter:true};WORLD.focus=id;WORLD.focusT0=performance.now()/1000;tapPaint();worldKick();feedback("open");emit("tap.opened",id);
  /* what the opening drew over the wall (Today's city's direction for the place) is an obstacle: the spot again, the entrance from the start */
  if(ui.tap){ui.tap.enter=true;tapPaint()}return true}
function tapClose(){var was=ui.tap;ui.tap=null;WORLD.focus=null;var l=ph.querySelector(".tapc:not(.tapdet)");if(l)l.remove();worldKick();if(was)emit("tap.closed",was.id)}
/* a button: its action from the one registry, with the place's card and the place (one that stays keeps On tap open and draws it again);
   the summary card's own ✕ and a Coming soon place's tag aside */
function tapAct(a){var p=ui.tap&&D.wall.pois.filter(function(x){return x.id===ui.tap.id})[0];if(!p)return;var sp=ACTION[a];
  if(sp&&sp.stays){sp.run(p.card,"tap",p.id);tapPaint();return}var from=a==="card"?tapMorphFrom():null;tapClose();if(a==="close"){renderPhone(false);return}
  if(a==="soon")soonOpen(p.id);else if(sp){doAction(a,p.card,"tap",p.id);if(from&&ui.view==="main"&&ui.stop!=="closed")tapMorph(from)}}
/* ----- round L1c (R1 §4, check 9): On tap morphs into the card. The shared elements travel: the float's picture becomes the card's hero
   and its title the hero's title, while the sheet rises under them (one hero picture in every frame: the card's own hero hidden until
   they land). A place with several stories opens its Stories here list: the title travels to its row's title and the picture shrinks
   into that row's tile, fading as it lands. Reduced: a cross-fade (the float fades out where it stood, the hero fades in). Lab: two clones on a layer, CSS transitions
   on their box and font size; Unity: UiMorph, two VisualElements with USS transitions on left/top/width/height/font-size ----- */
// A part's box in the phone's own px
function tapPhRect(el){var r=el.getBoundingClientRect(),pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth||1;return{x:(r.left-pr.left)/q,y:(r.top-pr.top)/q,w:r.width/q,h:r.height/q}}
// What travels, read from the open float before it closes (null with no float)
function tapMorphFrom(){var f=ph.querySelector(".tapc:not(.tapdet) .tap-float"),nm=f&&f.querySelector(".tap-name");if(!nm)return null;
  var pic=f.querySelector(".tap-bleed__pic")||f.querySelector(".tap-pic"),cs=getComputedStyle(nm),tg=f.querySelector(".tap-tagp")||f;
  return{float:tapPhRect(f),floatHtml:f.outerHTML,pic:pic?{r:tapPhRect(pic),bg:getComputedStyle(pic).backgroundImage}:null,
    name:{r:tapPhRect(nm),text:nm.textContent,font:cs.fontFamily,weight:cs.fontWeight,size:cs.fontSize,color:cs.color}}}
// Where the picture and the title land: the card's hero and its title, else the Stories here row naming the place (its tile, its title)
function tapMorphTo(from){var hero=scr.querySelector(".hero"),h2=hero&&hero.querySelector("h2");
  /* the hero only when it shows at the sheet's stop (a list above it pushes it out of view); read with the sheet at its stop */
  if(hero&&h2&&tapPhRect(hero).y+hero.offsetHeight/2<ph.offsetHeight)return{pic:hero,name:h2,hero:true};
  var same=function(e){return e.textContent.trim()===from.name.text.trim()&&tapPhRect(e).y<ph.offsetHeight},nm=[].filter.call(ph.querySelectorAll(".ts-row__text b"),same)[0]||[].filter.call(scr.querySelectorAll("h2, h3"),same)[0],row=nm&&nm.closest(".ts-row");
  if(nm)return{pic:row&&row.querySelector(".ts-row__tile")||nm,name:nm,hero:false};
  /* a list that does not name the place (its stories under other titles): both shrink into the sheet's first heading and fade there */
  var hd=[].filter.call(scr.querySelectorAll(".ts-type, h2, h3"),function(e){var y=tapPhRect(e).y;return e.offsetWidth&&y>0&&y<ph.offsetHeight})[0];
  return hd?{pic:hd,name:hd,hero:false,loose:true}:null}
// Run the morph from the float to the card now open (its sheet rising to its stop)
function tapMorph(from){
  /* where the sheet lands, not where it is now (it still rises): its transition held for one read, then it rises from where it was */
  var cur=getComputedStyle(scr).top,trn=scr.style.transition,fin=scr.style.top;scr.style.transition="none";void scr.offsetHeight;
  var to=tapMorphTo(from),hr=to&&tapPhRect(to.pic),tr=to&&tapPhRect(to.name);scr.style.top=cur;void scr.offsetHeight;scr.style.transition=trn;scr.style.top=fin;if(!to)return;tapMorphEnd();
  var hero=to.pic,h2=to.name,end={pic:{x:hr.x,y:hr.y,w:hero.offsetWidth,h:hero.offsetHeight},name:{x:tr.x,y:tr.y,w:tr.w,h:tr.h}},cs=getComputedStyle(h2),
    lay=document.createElement("div"),box=function(e,r){e.style.left=r.x.toFixed(1)+"px";e.style.top=r.y.toFixed(1)+"px";e.style.width=r.w.toFixed(1)+"px";e.style.height=r.h.toFixed(1)+"px"},
    red=ph.classList.contains("ts-motion-reduced");
  lay.className="tap-morph"+(red?" tap-morph--fade":"")+(to.hero?"":" tap-morph--row")+(to.loose?" tap-morph--loose":"");lay.setAttribute("aria-hidden","true");ui.tapMorph={from:from,end:end,red:red,hero:to.hero};
  if(red){lay.innerHTML='<div class="tapc tap-morph__float">'+from.floatHtml+'</div>';var fc=lay.firstChild.firstChild;fc.style.transform="none";fc.style.left=from.float.x.toFixed(1)+"px";fc.style.top=from.float.y.toFixed(1)+"px";(to.hero?hero:hero.closest(".ts-row")||hero).classList.add("ts-enter","ts-enter--fade")}
  else{var pc=document.createElement("div"),nm=document.createElement("div");pc.className="tap-morph__pic";nm.className="tap-morph__name";
    pc.style.backgroundImage=from.pic?from.pic.bg:getComputedStyle(hero).backgroundImage;box(pc,from.pic?from.pic.r:from.float);
    nm.textContent=from.name.text;box(nm,from.name.r);nm.style.fontFamily=from.name.font;nm.style.fontWeight=from.name.weight;nm.style.fontSize=from.name.size;nm.style.color=from.name.color;
    lay.appendChild(pc);lay.appendChild(nm);hero.classList.add("tap-morph-wait");h2.classList.add("tap-morph-wait");ph.appendChild(lay);void lay.offsetWidth;
    box(pc,end.pic);box(nm,end.name);nm.style.fontSize=cs.fontSize;nm.style.color=cs.color;nm.style.fontFamily=cs.fontFamily;pc.classList.add("tap-morph__pic--land")}
  if(red)ph.appendChild(lay);
  ui.tapMorphT=setTimeout(tapMorphEnd,themeMs("--ts-duration-slower")+60)}
// Land: the card's own hero shows, the clones go
function tapMorphEnd(){clearTimeout(ui.tapMorphT);ph.querySelectorAll(".tap-morph-wait").forEach(function(x){x.classList.remove("tap-morph-wait")});ph.querySelectorAll(".tap-morph").forEach(function(x){x.remove()});ui.tapMorph=null}

/* a look whose tag or buttons sit lifted off the wall (on_wall, depth_cm: W's floating panels): how far those parts move from where they
   were laid out from the front as the phone turns (world/camera.js camLift: the parallax), null when nothing is lifted */
function tapLift(p,o){var w=o.on_wall||{};if(!(w.tag||w.actions)||!(o.depth_cm>0))return null;var g=camGeom(),pl=D.wall.plane,k=g.dw/pl.w;
  return camLift(g.ox+p.pos.x*k,g.oy+p.pos.y/pl.h*g.dh,o.depth_cm*pl.pxcm*k)}
/* the docked card stands over the guide's button and the mascot standing by it (their tops, measured on the phone) */
function tapDockLift(dd){var c=dd.querySelector(".tap-docked");if(!c)return;var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,top=Infinity;
  [].forEach.call(ph.querySelectorAll(".gbtn-wrap,.gbtn-wrap *"),function(e){var r=e.getBoundingClientRect();if(r.width&&r.height&&r.bottom>pr.top+pr.height*0.6)top=Math.min(top,r.top)});
  if(top<Infinity)c.style.bottom=Math.max(0,(pr.bottom-top)/q+(parseFloat(themeVar("--ts-space-2"))||8)).toFixed(0)+"px"}
/* the summary card docked: a place opened from the search while it is off the screen */
function tapDocked(p){if(!ui.tap||!ui.tap.find||!p)return false;var s=worldToScreen(p.pos.x,p.pos.y);return!!(s.behind||s.x<0||s.x>ph.offsetWidth||s.y<0||s.y>ph.offsetHeight)}
/* one round button of the row (its label under it); i: its place in the row (the entrance's stagger) */
function tapBtn(p,b,lab,i,over){var sv=b.a==="save",on=sv&&favOn(p.id),w=on?"tap_saved":b.word,md=b.a==="media";
  return compHtml("iconButton",{icon:b.icon,fill:on,kind:b.a==="card"?"main":"",over:!!over,role:b.a==="card"?"":actionRole(b.a),label:lab?TXT(w):"",aria:TXT(w),attrs:' data-tapact="'+b.a+'"'+(sv?' aria-pressed="'+on+'"':"")+(md?' aria-expanded="'+!!(ui.tap&&ui.tap.media)+'"':"")+(i!=null?' style="--i:'+i+'"':""),hook:"tap-b"+(on?" tap-b--on":"")})}
/* the row: Story, Guide, Save and the media slot, never wrapping */
function tapRowHtml(p,btns,lab,cls,over){return'<div class="tap-row'+(cls?" "+cls:"")+'">'+btns.map(function(b,i){return tapBtn(p,b,lab,i,over)}).join("")+'</div>'}
/* Media's small chooser: the place's media, each its button (Then & now · Gallery · 3D · 360) */
function tapMediaHtml(p,btns){var m=btns.filter(function(b){return b.a==="media"})[0];if(!m||!ui.tap||!ui.tap.media)return"";
  return'<div class="tap-media" role="group" aria-label="'+esc(TXT("tap_media"))+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-mediap",html:m.media.map(function(x,i){return tapBtn(p,x,true,i)}).join("")})+'</div>'}
/* the docked card: the place's picture, its symbol, name and distance, its summary (Expert: its condition after the category), its row
   and ✕. From the search (find): D.app.onTap.found (Story, ♥ and Take me there); a tap with no free spot on the wall: the On-tap row (and Media's chooser);
   a Coming soon place opens its Coming soon state and has no row */
function tapDockHtml(p,T){var name=L(p.name),c=wallCat(p),far=wallFar(p.id),sum=p.soon?TXT("tap_soon_line"):L(p.summary),st=audienceNow()==="expert"&&p.status?conditionStep(p.status):null,
    open=p.soon?"soon":p.card?"card":"",find=ui.tap&&ui.tap.find,btns=tapButtons(p),oa=open?' data-tapact="'+open+'"':"";
  return'<div class="tap-docked" role="group" aria-label="'+esc(name)+'">'+compHtml("card",{layout:"summary",kind:"glass",hook:"tap-dockp",
    thumbHtml:'<span class="tap-pic" style="'+tapPicture(p)+'"'+oa+'></span>',
    wordsHtml:'<span class="tap-words"'+oa+'><b class="tap-name">'+uiIcon(c.symbol)+esc(name)+(far?'<small class="tap-far"> · '+esc(far)+'</small>':"")+'</b>'+(p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"")+
      '<span class="tap-sum">'+(st?'<b class="tap-cond">'+esc(L(st.row.name))+'</b> · ':"")+esc(sum)+'</span></span>',
    close:true,closeAttrs:' data-tapact="close" aria-label="'+esc(TXT("tap_close"))+'"',closeHook:"tap-dockx",
    actions:p.soon||!p.card?"":find?tapRowHtml(p,tapItems(D.app.onTap.found,p),true,"tap-dockrow"):tapMediaHtml(p,btns)+tapRowHtml(p,btns,true,"tap-dockrow")})+'</div>'}

/* ----- the spot in the world (round M2): where the float stands, in the flat frame's px (the wall seen from the front at this pan and
   zoom: world/wall.js camGeom), so it stays on the wall as the phone turns ----- */
/* a wall box (units) in the flat frame's px */
function tapFlatBox(b){var g=camGeom(),pl=D.wall.plane;return{x:g.ox+b.x0/pl.w*g.dw,y:g.oy+b.y0/pl.h*g.dh,w:(b.x1-b.x0)/pl.w*g.dw,h:(b.y1-b.y0)/pl.h*g.dh}}
/* a screen element's box back on the flat frame (its corners through the pose onto the wall's plane) */
function tapFlatOfRect(r){var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,c=[[r.left,r.top],[r.right,r.top],[r.left,r.bottom],[r.right,r.bottom]].map(function(v){return camUnproject((v[0]-pr.left)/q,(v[1]-pr.top)/q)}),
    xs=c.map(function(v){return v.x}),ys=c.map(function(v){return v.y});return{x:Math.min.apply(null,xs),y:Math.min.apply(null,ys),w:Math.max.apply(null,xs)-Math.min.apply(null,xs),h:Math.max.apply(null,ys)-Math.min.apply(null,ys)}}
/* what the float keeps clear of, in the flat frame's px: the place's box (its shapes that show, its marker, its standing model), the other
   places' markers and models, the guide's button, the notices' dock, the search, the bar and the bands over the wall's top (the route's
   strip, Today's city's bar and its direction) */
function tapObstacles(p){var g=camGeom(),pl=D.wall.plane,r=(parseFloat(themeVar("--ts-touch-target"))||48)/2,out=[{x:0,y:0,w:0,h:0,own:true}];
  var ob=wtPlaceBox(p);out[0]=Object.assign(tapFlatBox(ob),{own:true});
  D.wall.pois.forEach(function(q){if(q===p||!scopeShown(q,scopeNow()))return;var x=g.ox+q.pos.x/pl.w*g.dw,y=g.oy+q.pos.y/pl.h*g.dh;out.push({x:x-r,y:y-r,w:2*r,h:2*r})});
  modelWallBoxes().forEach(function(m){if(m.id!=="m3d:"+p.id)out.push(tapFlatBox({x0:m.box.x,y0:m.box.y,x1:m.box.x+m.box.w,y1:m.box.y+m.box.h}))});
  [].forEach.call(ph.querySelectorAll(".gbtn-wrap,.ts-sysdock,.mainc .mn-top,.mainc .mn-bar,.wstrip,.ml-bar,.gw-dir"),function(e){var b=e.getBoundingClientRect();if(b.width&&b.height)out.push(tapFlatOfRect(b))});return out}
/* the band the float keeps to on the screen: under the search (the notices' dock line), over the bar, the side margins */
function tapBand(){var t=parseFloat(themeVar("--ts-touch-target"))||48,s4=parseFloat(themeVar("--ts-space-4"))||16,nb=+themeVar("--ts-navbar-height")||64;
  return{x0:s4,y0:t*2+s4,x1:ph.offsetWidth-s4,y1:ph.offsetHeight-nb-s4}}
/* the nearest point of a box to a point */
function tapNear(b,x,y){return{x:Math.max(b.x,Math.min(b.x+b.w,x)),y:Math.max(b.y,Math.min(b.y+b.h,y))}}
/* the solver (Unity PROPOSED: OnTapSpotRule): w, h the float's px; o its look (place: auto / above / below; gap); maxPx the line's reach;
   extra: boxes of its own parts it keeps clear of (the composer's arc round the marker).
   For each side (right, left, above, below and the four corners; a look's Tag place keeps it above or below) and each slide along it (12 px steps, the middle first), the
   nearest offset whose box is clear of every obstacle and inside the band (its corners on the screen as the phone holds it); among the
   sides' first fits, the one with the most free wall round it wins, a shorter line next, the side shown before kept while it fits. None
   within maxPx: null (the docked card) */
var TAP_SIDES=[["r",1,0],["l",-1,0],["t",0,-1],["b",0,1],["tr",1,-1],["tl",-1,-1],["br",1,1],["bl",-1,1]];
function tapSpotSolve(p,w,h,o,maxPx,prev,extra){var g=camGeom(),pl=D.wall.plane,A={x:g.ox+p.pos.x/pl.w*g.dw,y:g.oy+p.pos.y/pl.h*g.dh},obs=tapObstacles(p).concat(extra||[]),band=tapBand(),gap=parseFloat(themeVar("--ts-space-2"))||8,
    W=ph.offsetWidth,H=ph.offsetHeight,flat=camFlat(),step=6,best=null,d0=Math.max(gap,+o.gap||0);
  var inBand=function(b){if(flat)return b.x>=band.x0&&b.x+b.w<=band.x1&&b.y>=band.y0&&b.y+b.h<=band.y1;
    return[[b.x,b.y],[b.x+b.w,b.y],[b.x,b.y+b.h],[b.x+b.w,b.y+b.h]].every(function(c){var s=camProject(c[0],c[1],0);return!s.behind&&s.x>=band.x0&&s.x<=band.x1&&s.y>=band.y0&&s.y<=band.y1})};
  var free=function(b){var f=Math.min(b.x-band.x0,band.x1-b.x-b.w,b.y-band.y0,band.y1-b.y-b.h,60);obs.forEach(function(r){var dx=Math.max(r.x-(b.x+b.w),b.x-(r.x+r.w),0),dy=Math.max(r.y-(b.y+b.h),b.y-(r.y+r.h),0);f=Math.min(f,Math.max(dx,dy))});return f};
  TAP_SIDES.forEach(function(sd){var k=sd[0];if(o.place==="above"&&k.indexOf("t")<0||o.place==="below"&&k.indexOf("b")<0)return;
    var span=sd[2]===0?h/2-gap*2:sd[1]===0?w/2-gap*3:0,slides=[0];for(var z=12;z<=span;z+=12)slides.push(-z,z);var fit=null;
    for(var d=d0;d<=maxPx+step&&!fit;d+=step)for(var j=0;j<slides.length&&!fit;j++){var sl=slides[j],b={w:w,h:h};
      if(sd[2]===0){b.x=sd[1]>0?A.x+d:A.x-d-w;b.y=A.y-h/2+sl}else if(sd[1]===0){b.y=sd[2]>0?A.y+d:A.y-d-h;b.x=A.x-w/2+sl}
      else{var q=d*Math.SQRT1_2;b.x=sd[1]>0?A.x+q:A.x-q-w;b.y=sd[2]>0?A.y+q:A.y-q-h}
      var E=tapNear(b,A.x,A.y),len=Math.hypot(E.x-A.x,E.y-A.y);if(len>maxPx)continue;
      if(obs.some(function(r){return lbHit(b,r,gap)}))continue;if(!inBand(b))continue;fit={b:b,E:E,len:len,side:k}}
    if(!fit)return;var sc=free(fit.b)-fit.len*0.25+(k===prev?40:0);if(!best||sc>best.sc)best=Object.assign(fit,{sc:sc})});
  return best?Object.assign(best,{A:A}):null}
/* the line's reach in the flat frame's px: App › 1.3 › Line at most, in cm on the real wall (the wall's scale: media/model.js modelWallCm) */
function tapReachPx(){var g=camGeom();return(+D.app.onTap.line_cm||60)*modelWallCm()*g.dw/D.wall.plane.w}
/* the line, as an SVG in its layer's px: a thin straight line, or a spring's coil (its turns along it) settling as it enters; its halo,
   and its knot on the marker (the tour balloon's string, world/world-tour.css: one look for a line tied to a place) */
function tapLineSvg(A,E,style){if(style==="none")return"";var dx=E.x-A.x,dy=E.y-A.y,len=Math.hypot(dx,dy);if(len<2)return"";var an=Math.atan2(dy,dx)*180/Math.PI,d;
  if(style==="spring"){var amp=parseFloat(themeVar("--ts-space-1"))||4,n=Math.max(3,Math.round(len/14)),pts=[];for(var i=0;i<=n*8;i++){var t=i/(n*8),e=Math.min(1,Math.min(t,1-t)*8);pts.push((t*len).toFixed(1)+" "+(Math.sin(t*n*2*Math.PI)*amp*e).toFixed(1))}d="M"+pts.join(" L")}
  else d="M0 0 L"+len.toFixed(1)+" 0";
  /* not an icon (the tap line, a drawn coil driven by the points): drawn here, Unity Painter2D */
  return'<svg class="tap-line tap-line--'+style+'" aria-hidden="true"><g transform="translate('+A.x.toFixed(1)+' '+A.y.toFixed(1)+') rotate('+an.toFixed(2)+')"><g class="tap-line__coil">'+
    '<path class="tap-line__halo" d="'+d+'"/><path class="tap-line__ink" d="'+d+'" pathLength="1"/></g></g><circle class="tap-line__knot" cx="'+A.x.toFixed(1)+'" cy="'+A.y.toFixed(1)+'" r="3"/></svg>'}
/* the bubble's tail (Playful): on the float's edge where the line meets it, pointing at the marker (its px inside the float, unscaled) */
function tapTailHtml(b,E,s){var e=E.x<=b.x+0.5?"l":E.x>=b.x+b.w-0.5?"r":E.y<=b.y+0.5?"t":"b",x=(E.x-b.x)/s,y=(E.y-b.y)/s,m=parseFloat(themeVar("--ts-bubble-tail"))||12,W=b.w/s,H=b.h/s;
  x=Math.max(m*1.5,Math.min(W-m*1.5,x));y=Math.max(m*1.5,Math.min(H-m*1.5,y));
  // its middle a quarter of its size outside the edge: the tail stands out, its inner corner stays in the padding
  if(e==="l")x=-m/4;if(e==="r")x=W+m/4;if(e==="t")y=-m/4;if(e==="b")y=H+m/4;return'<i class="tap-tail tap-tail--'+e+'" aria-hidden="true" style="left:'+x.toFixed(1)+'px;top:'+y.toFixed(1)+'px"></i>'}

/* round L1c (R2 check 6): a drawn bubble's tail is RoughFrame's (components/shapes.js data-tail): it grows the float by its length on the
   side facing the marker (the float moved so its body stays where it was solved), its tip where the line now ends; the entrance grows
   from the tip. b the solved box and E where the line met it (phone px), s the float's scale; returns the line's new end (else E) */
function tapDrawnTail(f,b,E,s){var tg=f.querySelector(".tap-tagp.ts-drawn");if(!tg||!f.classList.contains("tap-float--drawn"))return E;
  var W=b.w/s,H=b.h/s,x=(E.x-b.x)/s,y=(E.y-b.y)/s,e=x<=0.5?"l":x>=W-0.5?"r":y<=0.5?"t":"b",tw=tg.offsetWidth,th=tg.offsetHeight;
  if(e==="b"&&Math.abs(th-H)>1||e==="r"&&Math.abs(tw-W)>1){delete tg.dataset.tail;return E}
  var T=parseFloat(themeVar("--ts-bubble-tail"))||12,m=(parseFloat(themeVar("--ts-radius-xl"))||30)+T,along=e==="t"||e==="b",
    pos=Math.max(m,Math.min((along?tw:th)-m,along?x:y));tg.dataset.tail=e+":"+pos.toFixed(1);
  if(e==="l")f.style.left=(parseFloat(f.style.left)-T*s).toFixed(1)+"px";if(e==="t")f.style.top=(parseFloat(f.style.top)-T*s).toFixed(1)+"px";
  var ox=along?pos:e==="l"?0:tw+T,oy=along?(e==="t"?0:th+T):pos;f.style.setProperty("--ox",ox.toFixed(1)+"px");f.style.setProperty("--oy",oy.toFixed(1)+"px");
  return{x:b.x+(ox-(e==="l"?T:0))*s,y:b.y+(oy-(e==="t"?T:0))*s}}
/* the layer: drawn for the open place at its place on the phone, each part from its component; the Immersive card's float from the
   composer's plan (world/on-tap-compose.js: ui.tap.plan, its warnings ui.tap.warns) */
function tapPaint(){var old=ph.querySelector(".tapc:not(.tapdet)");if(old)old.remove();if(!ui.tap||!worldOn()||ui.stop!=="closed")return;
  var p=D.wall.pois.filter(function(x){return x.id===ui.tap.id})[0];if(!p)return;var T=tapLookOf(p),o=T.o,form=T.r.fx.form,enter=ui.tap.enter;ui.tap.enter=false;
  var fxc=(form==="still"?" fx-still":form==="reduced"?" fx-reduced":form==="calm"?" fx-calm":"")+(enter?" tapc--enter":""),w0=document.getElementById("wall");
  var dock=function(){var dd=document.createElement("div");dd.className="tapc tapc--docked"+fxc;dd.dataset.tap=p.id;dd.innerHTML=tapDockHtml(p,T);ph.insertBefore(dd,w0?w0.nextSibling:null);tapDockLift(dd);ui.tap.docked=true;ui.tap.spot=null};
  var PL=tapPlanFor(p),plan=PL.plan;if(ui.tap.slim)plan=Object.assign({},plan,{picture:"none"});ui.tap.plan=plan;ui.tap.warns=PL.warns;
  if(tapDocked(p)){dock();return}
  var sw=worldToScreen(p.pos.x,p.pos.y),lift=tapLift(p,o),W=ph.offsetWidth,H=ph.offsetHeight,G0=o.gap||0,name=L(p.name),cat=L(wallCat(p).name),catH=cat?uiIcon(wallCat(p).symbol)+esc(cat):"",
    sum=p.soon?TXT("tap_soon_line"):L(p.summary),tag=T.tag,act=T.act,comp=!!tag&&tag.kind==="immersive",inside=!comp&&(act&&act.kind==="in_tag"||tag&&tag.buttons&&!act),btns=tapButtons(p),h="",
    soon=p.soon?'<span class="tap-soon">'+esc(TXT("tap_soon"))+'</span>':"",chooser=comp?"":tapMediaHtml(p,btns),g=camGeom(),pl0=D.wall.plane,band=tapBand();
  /* the focus on the place */
  if(o.focus==="spotlight")h+='<span class="tap-spot" style="--tx:'+sw.x.toFixed(0)+'px;--ty:'+sw.y.toFixed(0)+'px"></span>';
  if(o.focus==="ring")h+='<span class="tap-ring" style="left:'+sw.x.toFixed(0)+'px;top:'+sw.y.toFixed(0)+'px"></span>';
  if(o.focus==="pulse")h+='<span class="tap-ring tap-ring--pulse" style="left:'+sw.x.toFixed(0)+'px;top:'+sw.y.toFixed(0)+'px"></span>';
  /* the float: the composed one (the Immersive card), or W's tag (its words and the row inside it when the look says so), the capsule under it */
  var fl="",ent=enter&&form!=="still";
  if(comp)fl=tcpFloatHtml(p,plan,btns,ent);
  else if(tag)fl+='<div class="tap-tag tap-tag--'+tag.kind+'" data-family="content"'+(p.soon?' data-tapact="soon"':p.card?' data-tapact="card"':"")+' role="group" aria-label="'+esc(name)+'">'+
    compHtml("panel",{kind:"glass",bare:true,hook:"tap-tagp ts-drawn",attrs:' data-seed="1"',html:(tag.kind==="card"?'<span class="tap-pic" style="'+tapPicture(p)+'"></span>':"")+
      '<span class="tap-words">'+(tag.cat&&cat?'<small class="tap-cat'+(ent?" "+uiEnterCls("rise"):"")+'" style="--i:1">'+catH+'</small>':"")+'<b class="tap-name'+(ent?" "+uiEnterCls("rise"):"")+'" style="--i:2">'+esc(name)+'</b>'+soon+(tag.summary&&sum?'<span class="tap-sum'+(ent?" "+uiEnterCls("rise"):"")+'" style="--i:3">'+esc(sum)+'</span>':"")+'</span>'+
      (inside&&btns.length?tapRowHtml(p,btns,true,""):"")})+'</div>';
  if(!comp&&act&&btns.length&&act.kind==="capsule")fl+='<div class="tap-cap">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-capp",html:btns.map(function(b,i){return tapBtn(p,b,act.labels,i)}).join("")})+'</div>';
  /* the buttons round the place (Radial), at the foot (Dock), or the screen card's tiles */
  if(!comp&&act&&btns.length&&act.kind==="radial"){var n=btns.length,R=64+G0,toC=Math.atan2(H*0.45-sw.y,W/2-sw.x),span=Math.min(Math.PI*0.9,Math.PI*0.24*(n-1));
    btns.forEach(function(b,k){var an=toC-span/2+span*k/Math.max(1,n-1);h+='<div class="tap-rad" style="left:'+(sw.x+Math.cos(an)*R).toFixed(0)+'px;top:'+(sw.y+Math.sin(an)*R).toFixed(0)+'px">'+tapBtn(p,b,act.labels,k)+'</div>'})}
  if(!comp&&act&&btns.length&&act.kind==="dock")h+='<div class="tap-dock">'+btns.map(function(b,i){return tapBtn(p,b,act.labels,i)}).join("")+'</div>';
  if(o.sheet&&o.sheet!=="none")h+='<div class="tap-sheet tap-sheet--'+o.sheet+'">'+compHtml("panel",{kind:"glass",bare:true,hook:"tap-sheetp",html:(o.sheet==="half"?'<span class="tap-pic tap-pic--ban" style="'+tapPicture(p)+'"></span>':"")+
    '<small class="tap-cat">'+catH+'</small><b class="tap-name">'+esc(name)+'</b>'+soon+(sum?'<span class="tap-sum">'+esc(sum)+'</span>':"")+
    (act&&act.kind==="tiles"&&btns.length?chooser+tapRowHtml(p,btns,true,"tap-row--tiles"):"")+
    (p.soon?compHtml("button",{label:TXT("tap_open_card"),icon:"up",kind:"main",width:"full",attrs:' data-tapact="soon"'}):p.card?compHtml("button",{label:TXT("tap_open_card"),icon:"up",kind:"main",width:"full",attrs:' data-tapact="card"'}):"")})+'</div>';
  var d=document.createElement("div");d.className="tapc"+fxc;d.dataset.tap=p.id;d.innerHTML=h;ph.insertBefore(d,w0?w0.nextSibling:null);ui.tap.docked=false;
  /* the composer's arc round the marker (flat frame's px): its box an obstacle of the solver */
  var Af={x:g.ox+p.pos.x/pl0.w*g.dw,y:g.oy+p.pos.y/pl0.h*g.dh},arc=comp&&plan.place==="arc"&&btns.length?tcpArc(p,plan,btns,Af,band,1,{x:0,y:0}):null;ui.tap.arc=arc?{box:arc.box,down:arc.down}:null;
  if(!fl){ui.tap.spot=null;if(arc){var ar=tcpArc(p,plan,btns,sw,band,1,{x:0,y:0});d.insertAdjacentHTML("beforeend",'<div class="tcp-arc">'+ar.html+'</div>');ui.tap.arc={box:ar.box,down:ar.down}}return}
  /* the float measured at its tokens' size, then its spot */
  var f=document.createElement("div");f.className="tap-float"+(comp?tcpClass(plan,ui.tap.media):"")+(ph.classList.contains("ts-style-playful")&&parseFloat(themeVar("--ts-wobble"))>0&&(!comp||plan.body==="bubble"&&plan.layers==="single"&&plan.picture!=="bleed")?" tap-float--drawn":"");
  f.innerHTML=fl;d.appendChild(f);if(comp)tcpFit(f,plan);var fw=f.offsetWidth,fh=f.offsetHeight,s=Math.max(TAP_SCALE.min,Math.min(TAP_SCALE.max,ui.camZoom||1)),
    onWall=!lift&&plan.facing!=="phone";
  if(lift){/* lifted off the wall: laid out from the front beside the place, moved by the parallax, tied by the needle */
    var sp0=tapSpotSolve(p,fw,fh,o,Math.max(W,H),ui.tap.side);if(!sp0){f.remove();d.remove();dock();return}ui.tap.side=sp0.side;var lx=sp0.b.x+lift.x,ly=sp0.b.y+lift.y;
    f.style.left=lx.toFixed(1)+"px";f.style.top=ly.toFixed(1)+"px";
    d.insertAdjacentHTML("afterbegin",'<span class="tap-needle" style="left:'+sw.x.toFixed(1)+'px;top:'+sw.y.toFixed(1)+'px;height:'+Math.hypot(lift.x,lift.y).toFixed(1)+'px;transform:rotate('+(Math.atan2(lift.y,lift.x)*180/Math.PI-90).toFixed(1)+'deg)"></span>');
    ui.tap.spot={side:sp0.side,len:0,cm:0,s:1,wall:false};return}
  var sp=tapSpotSolve(p,fw*s,fh*s,o,tapReachPx(),ui.tap.side,arc?[arc.box]:null);
  /* no free spot for the float with its picture: the same float without it (the words and the row) before docking at the foot */
  if(!sp&&comp&&plan.picture!=="none"&&!ui.tap.slim){f.remove();d.remove();ui.tap.slim=true;ui.tap.enter=enter;tapPaint();return}
  if(!sp){f.remove();d.remove();dock();return}
  /* W's looks: Media's chooser over the float's words, just above its row, so the float keeps its size and its spot */
  if(chooser&&!(act&&act.kind==="tiles")){f.insertAdjacentHTML("beforeend",chooser);var mc=f.lastElementChild,rw=f.querySelector(".tap-row,.tap-capp");mc.classList.add("tap-media--pop");
    mc.style.bottom=(rw?fh-rw.offsetTop+(parseFloat(themeVar("--ts-space-1"))||4):fh).toFixed(0)+"px"}
  var E=comp?tcpJoint(f,sp.b,sp.A,s):sp.E,knot=comp&&plan.place==="strings";
  ui.tap.side=sp.side;ui.tap.spot={side:sp.side,len:sp.len,cm:sp.len/(tapReachPx()/(+D.app.onTap.line_cm||60)),s:s,wall:onWall,x:sp.b.x,y:sp.b.y,w:sp.b.w,h:sp.b.h,A:sp.A,E:E};
  f.insertAdjacentHTML("beforeend",tapTailHtml(sp.b,E,s));f.style.transform=s!==1?"scale("+s.toFixed(3)+")":"";
  /* the entrance's pivot: where the line meets the float (it grows from its marker's side); Fly: from the marker */
  f.style.setProperty("--ox",((E.x-sp.b.x)/s).toFixed(1)+"px");f.style.setProperty("--oy",((E.y-sp.b.y)/s).toFixed(1)+"px");
  f.style.setProperty("--fx",((sp.A.x-sp.b.x-sp.b.w/2)/s).toFixed(1)+"px");f.style.setProperty("--fy",((sp.A.y-sp.b.y-sp.b.h/2)/s).toFixed(1)+"px");
  var mb=comp?tapModelBox(p):null;
  if(onWall){/* on the wall: the float, its line and the arc in a layer laid on the wall's plane (the camera's own transform) */
    var pl=document.createElement("div");pl.className="tap-plane";d.appendChild(pl);var m=camPlace(pl),sh=function(q){return{x:q.x+m.x,y:q.y+m.y}};
    pl.appendChild(f);f.style.left=(sp.b.x+m.x).toFixed(1)+"px";f.style.top=(sp.b.y+m.y).toFixed(1)+"px";var E2=tapDrawnTail(f,sp.b,E,s);ui.tap.spot.tip=E2;
    pl.insertAdjacentHTML("afterbegin",comp?tcpLineSvg(sh(sp.A),sh(E2),plan,mb&&{x:mb.x+m.x,y:mb.y+m.y,w:mb.w,h:mb.h},s,knot):tapLineSvg(sh(sp.A),sh(E2),plan.line));
    if(arc)pl.insertAdjacentHTML("beforeend",'<div class="tcp-arc">'+tcpArc(p,plan,btns,Af,band,1,m).html+'</div>');tapDepth(pl,f,sp,m,s,comp?plan:null)}
  else{/* facing the phone: its middle where the wall's spot is seen (kept inside the band), the line from the marker on the screen to its nearest edge */
    var c=camProject(sp.b.x+sp.b.w/2,sp.b.y+sp.b.h/2,0),bd=tapBand(),bs={x:Math.max(bd.x0,Math.min(bd.x1-sp.b.w,c.x-sp.b.w/2)),y:Math.max(bd.y0,Math.min(bd.y1-sp.b.h,c.y-sp.b.h/2)),w:sp.b.w,h:sp.b.h},Es=comp?tcpJoint(f,bs,sw,s):tapNear(bs,sw.x,sw.y);
    f.style.left=bs.x.toFixed(1)+"px";f.style.top=bs.y.toFixed(1)+"px";var tl=f.querySelector(".tap-tail");if(tl)tl.outerHTML=tapTailHtml(bs,Es,s);Es=tapDrawnTail(f,bs,Es,s);
    var ms=mb&&tcpScreenBox(mb);d.insertAdjacentHTML("afterbegin",comp?tcpLineSvg(sw,Es,plan,ms,s,knot):tapLineSvg(sw,Es,plan.line));
    if(arc){var ar2=tcpArc(p,plan,btns,sw,band,1,{x:0,y:0});d.insertAdjacentHTML("beforeend",'<div class="tcp-arc">'+ar2.html+'</div>');ui.tap.arc={box:ar2.box,down:ar2.down}}
    ui.tap.spot.wall=false;ui.tap.spot.x=bs.x;ui.tap.spot.y=bs.y}
  if(comp)tcpIdleApply(f,plan)}
/* a flat-frame box seen on the screen (its corners through the pose) */
function tcpScreenBox(b){var c=[[b.x,b.y],[b.x+b.w,b.y],[b.x,b.y+b.h],[b.x+b.w,b.y+b.h]].map(function(v){return camProject(v[0],v[1],0)}),xs=c.map(function(v){return v.x}),ys=c.map(function(v){return v.y});
  return{x:Math.min.apply(null,xs),y:Math.min.apply(null,ys),w:Math.max.apply(null,xs)-Math.min.apply(null,xs),h:Math.max.apply(null,ys)-Math.min.apply(null,ys)}}
/* round L1b (R1 §3, 1.2.1 Depth): the float stands off the wall by --ts-depth-panel cm, turns --ts-lean of the way back toward the phone
   (never past --ts-lean-max degrees) and casts a soft contact shadow on the wall under it. Flat: none of it. Round L2b (R3 §2.2): a
   composed float facing the wall hinges on its near edge past TAP_DECL.hinge_deg, so it is never seen at more than that angle; a lectern
   leans 9 deg toward the phone; the arch window's picture, recessed behind it (--ts-ontap-recess), shifts against it (the parallax).
   Lab: 3D transforms on the wall's plane (inline: the camera's own perspective); Unity: the panel's z in world space, LeanToCameraRule,
   OnTapFacingRule's hinge, a ContactShadow quad at z 0, the picture's quad behind the panel */
function tapDepth(pl,f,sp,m,s,plan){var cm=parseFloat(themeVar("--ts-depth-panel"))||0,g=camGeom(),px=cm*modelWallCm()*g.dw/D.wall.plane.w,yaw=ui.camYaw||0,
    lean=Math.max(-1,Math.min(1,(parseFloat(themeVar("--ts-lean"))||0)))*yaw,mx=parseFloat(themeVar("--ts-lean-max"))||25,hg=TAP_DECL.hinge_deg,
    hinge=plan&&plan.facing==="wall"&&Math.abs(yaw)>hg?(Math.abs(yaw)-hg)*(yaw>0?1:-1):0,tilt=plan&&plan.body==="lectern"?9:0,ox=yaw>0?f.offsetWidth:0,sc=s!==1?" scale("+s.toFixed(3)+")":"";
  lean=Math.max(-mx,Math.min(mx,lean));if(hinge)lean=0;
  var hz=hinge?" translateX("+ox+"px) rotateY("+(-hinge).toFixed(2)+"deg) translateX("+(-ox)+"px)":"",tz=tilt?" rotateX("+tilt+"deg)":"",flat=f.style.transform,sh=null;
  if(cm){sh=document.createElement("span");sh.className="tap-shadow";sh.style.left=(sp.b.x+m.x).toFixed(1)+"px";sh.style.top=(sp.b.y+m.y+px*0.5).toFixed(1)+"px";sh.style.width=sp.b.w.toFixed(1)+"px";sh.style.height=sp.b.h.toFixed(1)+"px";pl.insertBefore(sh,pl.firstChild)}
  if(cm||hinge||tilt)pl.style.transformStyle="preserve-3d";
  var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,bd=tapBand(),fits=function(){var r=f.getBoundingClientRect(),x=(r.left-pr.left)/q,y=(r.top-pr.top)/q;return!(x<bd.x0-1||y<bd.y0-1||x+r.width/q>bd.x1+1||y+r.height/q>bd.y1+1)};
  f.style.transformOrigin=tilt?"50% 100%":"";
  f.style.transform=(cm?"translateZ("+px.toFixed(1)+"px)":"")+hz+(cm&&lean?" rotateY("+(-lean).toFixed(2)+"deg)":"")+tz+sc;
  /* lifted and leaning it must still keep inside the screen's band (clear of the search and the bar): else it lies flat on the wall, the
     hinge kept while it fits */
  if(!fits()){if(sh)sh.remove();cm=0;tilt=0;f.style.transformOrigin="";f.style.transform=hz+sc;if(!fits()){hinge=0;f.style.transform=flat}}
  var eff=Math.abs(yaw)-Math.abs(hinge),pic=f.querySelector(".tcp-pic--arch .tcp-pic__img");
  if(pic){var rc=parseFloat(themeVar("--ts-ontap-recess"))||0;pic.style.translate=(-rc*Math.sin(eff*(yaw<0?-1:1)*Math.PI/180)).toFixed(1)+"px 0"}
  ui.tap.spot.hinge=hinge;ui.tap.spot.seen=eff;if(cm)ui.tap.spot.depth={px:px,lean:-lean}}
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
