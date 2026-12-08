/* Pointing (merge P4.2, from the frozen World Lab's 24_tab_app.js pointers, howFar, edgePoint, clearPointers, stackPointers): on the
   main screen, a pointer at the screen's edge for a place off the screen, in the direction to turn the phone; a tap turns the camera to
   it. App › Screens › Main AR screen › Pointing (D.app.pointing): which places (off, the best N, all), how many (2: every edge pointer counted, round M2), the pointer's look (a
   chip with the name, a dot, an arrow; the arrow on the edge's side) and how far (off, or degrees to turn). The ranking: the higher level first, then the nearer
   turn; the search's filter leaves the others out (world/find.js findCatOk); one target first and always kept (pointers.target: the
   route's next, else the place picked in the search, its distance said). The pointers stay inside the screen, clear of the search and the action bar, and
   never on one another (they slide along their edge). Unity: the pointer layer on the main screen (UI/Screen/Main). */
/* round M2 (the developer's review of 2026-12-01: too many pointers on screen): at most 2 by default, the target counted inside them, and
   every other edge pointer on the screen (the tour's docked bead: pointers.others) counts too */
D.app.pointing={others:"top",max:2,look:"chip",how_far:"off"};
/* the places off the screen, ranked, each with its screen point (px; behind the phone: far off in its direction); a feature may take
   one out (pointers.list: a route's link names its next place on the tour's own edge pointer, world/wall-route.js) */
function pointersList(){var P=D.app.pointing,W=ph.offsetWidth,H=ph.offsetHeight;if(P.others==="off"||LAB.wall!=="lisbon")return[];
  var lv=levelRank;
  var out=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())&&findCatOk(p)}).map(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return{p:p,s:s,d:Math.hypot(s.x-W/2,s.y-H/2)}})
    .filter(function(o){return o.s.behind||o.s.x<0||o.s.x>W||o.s.y<0||o.s.y>H});
  out.sort(function(a,b){return lv(a.p)-lv(b.p)||a.d-b.d});
  /* the one target (round P10.7c, study _4.6 §5.1 rule 4: the route's next, else the place picked in the search; pointers.target, the
     latest answer first): first, inside the cap and always kept, shown even when the filter dims it, with its distance. Unity (PROPOSED): WayTargetRule */
  var tg=firstAnswer("pointers.target");if(tg&&tg.id){var o=out.filter(function(q){return q.p.id===tg.id})[0];
    if(!o){var tp=placeById(tg.id);if(tp&&scopeShown(tp,scopeNow())){var ts=worldToScreen(tp.pos.x,tp.pos.y);if(ts.behind||ts.x<0||ts.x>W||ts.y<0||ts.y>H)o={p:tp,s:ts,d:Math.hypot(ts.x-W/2,ts.y-H/2)}}}
    if(o){o.far=wallFar(tg.id);o.tg=true;if(tg.rt)o.rt=true;out=[o].concat(out.filter(function(q){return q!==o}))}}
  out=pipe("pointers.list",out);if(P.others!=="top")return out;
  // the cap holds every edge pointer: the other features' own (the tour's bead) are taken from it first, the target always kept
  var n=Math.max(1,+P.max||1)-emit0("pointers.others");return out.slice(0,Math.max(out.length&&out[0].tg?1:0,n))}
/* how far to turn the phone: the angle from the screen's centre (W's degrees) */
function pointerFar(o){var W=ph.offsetWidth,H=ph.offsetHeight;return fmtNum(Math.round(Math.atan(o.d/camFocal())*180/Math.PI))+"°"}
/* where a ray from the screen's centre to an off-screen point leaves the screen (a margin inside it), and its angle */
function pointerEdge(s){var W=ph.offsetWidth,H=ph.offsetHeight,m=parseFloat(themeVar("--ts-space-4"))||16,dx=s.x-W/2,dy=s.y-H/2,k=Math.min(Math.abs((W/2-m)/(dx||1e-6)),Math.abs((H/2-m)/(dy||1e-6)));
  return{x:W/2+dx*k,y:H/2+dy*k,a:Math.atan2(dy,dx)*180/Math.PI}}
/* the pointers, each the kit's Pointer (components/nav.js) at its edge point; the host's hooks: mn-ptr, its side (at-l, at-r), is-tg */
function pointersHtml(){var P=D.app.pointing;if(!prefOf("pointers"))return"";return pointersList().map(function(o){var e=pointerEdge(o.s),cat=wallCat(o.p),name=L(o.p.name),side=e.x<ph.offsetWidth*0.3?"l":e.x>ph.offsetWidth*0.7?"r":"";
  return compHtml("pointer",{look:P.look,angle:e.a,side:side,colour:c32(cat.color,1),kind:Math.max(0,D.wall.cats.indexOf(cat))%5,name:name,far:o.far||"",deg:!o.far&&P.how_far==="deg"?pointerFar(o):"",target:!!o.tg,label:nameIn(TXT("main_ptr"),"{0}",name),
    attrs:' data-mainptr="'+esc(o.p.id)+'" style="left:'+e.x.toFixed(0)+'px;top:'+e.y.toFixed(0)+'px"',hook:"ts-mat-glass ts-mat-glass--edge mn-ptr mn-ptr--"+P.look+(side?" at-"+side:"")+(o.tg?" is-tg":"")})}).join("")}
/* after layout: each pointer inside the band between the search and the bar, then slid along its edge off the one before it */
/* the told place's name on the wall and its marker (WORLD.told, world/world-tour.js), in the phone's px */
function ptrToldBoxes(){var T=WORLD.told;if(!T)return[];var out=(WORLD.placed||[]).filter(function(q){return q.id===T.id&&!q.hidden&&!q.off}).map(function(q){return{l:q.x,t:q.y,r:q.x+q.w,b:q.y+q.h}}),p=placeById(T.id);
  if(p){var P=worldToScreen(p.pos.x,p.pos.y),h=(parseFloat(themeVar("--ts-touch-target"))||44)/2;out.push({l:P.x-h,t:P.y-h,r:P.x+h,b:P.y+h})}return out}
function pointersFit(root){var ps=[].slice.call(root.querySelectorAll(".mn-ptr"));if(!ps.length)return;var pr=ph.getBoundingClientRect(),q=pr.height/ph.offsetHeight,
    top=root.querySelector(".mn-top"),bar=root.querySelector(".mn-bar"),gap=parseFloat(themeVar("--ts-space-2"))||8,
    /* round L3d: a bar that stands as a rail (a landscape phone: taller than wide) bounds the pointers at its side, a bar at the foot from below */
    rail=bar&&bar.offsetHeight>bar.offsetWidth?(bar.getBoundingClientRect().left-pr.left)/q:null,
    sideL=parseFloat(themeVar("--ts-safe-left"))||0,sideR=rail!=null?ph.offsetWidth-rail:(parseFloat(themeVar("--ts-safe-right"))||0),
    t0=(top?top.getBoundingClientRect().bottom-pr.top:0)/q+gap,b0=(bar&&rail==null?bar.getBoundingClientRect().top-pr.top:pr.height)/q-gap,
    /* during a tour on the wall (the pointers alone, call 113 c): between the tour's top band and its dock */
    tour=root.classList.contains("mainc--ptr")&&typeof worldBand==="function";if(tour){t0=worldBand().y0;b0=ph.offsetHeight-worldBand().foot}
    /* round P10.2: under the route's wall strip */
    var ws=ph.querySelector(".wstrip");if(ws&&ws.getClientRects().length)t0=Math.max(t0,(ws.getBoundingClientRect().bottom-pr.top)/q+gap);
    /* (80 → 100 % · The map, part 3, item 222) under Today's city's bar and the direction badge under it: a pointer never sits under them */
    [".ml-bar",".gw-dir"].forEach(function(sel){var mb=ph.querySelector(sel);if(mb&&mb.getClientRects().length&&mb.offsetTop<ph.offsetHeight*0.6)t0=Math.max(t0,(mb.getBoundingClientRect().bottom-pr.top)/q+gap)});
    /* round P10.7c: over the docked summary card (world/on-tap.js) */
    var dk=ph.querySelector(".tapc .tap-docked");if(dk&&dk.getClientRects().length)b0=Math.min(b0,(dk.getBoundingClientRect().top-pr.top)/q-gap);
    /* round V4: over the ✦'s time control when it is open (the names stop there too, world/world.js worldBand): a pointer showed
       through its glass */
    var tcm=ph.querySelector(".tc--menu");if(tcm&&tcm.getClientRects().length)b0=Math.min(b0,(tcm.getBoundingClientRect().top-pr.top)/q-gap);var
    /* a model standing on the wall and its label: a pointer that meets them goes over them (under them when there is no room above; call
       62 d), then slides off the pointers before it. The tour balloon is no obstacle (call 113 c): during a world tour the other places'
       pointers stay at their edge, dimmed like their markers (world/world-tour.css), and may pass under the balloon */
    rb=function(e){var r=e.getBoundingClientRect();return{l:(r.left-pr.left)/q,r:(r.right-pr.left)/q,t:(r.top-pr.top)/q,b:(r.bottom-pr.top)/q}},
    /* round P10.0: a model's box with its label's band over it (a touch target high, as world/labels.js's modelWallBoxes: 2.5, its box
       joins the placement), its label wherever the spot rule put it */
    band=parseFloat(themeVar("--ts-touch-target"))||44,
    models=[].map.call(ph.querySelectorAll("[data-m3dwall]"),function(e){var m=rb(e);m.t-=band;return m})
      .concat([].map.call(ph.querySelectorAll("[data-m3dlabel] .ts-recon"),rb))
      /* round P10.2 (the review of P10.1): Azu standing over the bar's ✦ is an obstacle too, so a held route's pointer pill is never under him */
      .concat([].map.call(ph.querySelectorAll(".gbtn-wrap,.rt-offer,.ts-sysdock > *"),rb)).concat(ptrAzuBox(root,bar,rb,band))
      /* round P10.4 (the P10.3 review: in the wake shot the palace's pointer lay over the Arched gate's name): during a tour on the wall the
         told place's name on the wall (WORLD.placed, the phone's px) and its marker are obstacles too */
      .concat(tour?ptrToldBoxes():[])
      /* round OT-L (WC-L2 review, cw_2m prints): an open On tap panel (or its small panel at the edge) is an obstacle: a pointer to another
         place goes over or under it, never across it. Unity: the open WallPanelView registers its rect in KeepOutRegistry */
      .concat([].map.call(ph.querySelectorAll(".tapc:not(.tapdet):not(.tapc--gone) .tap-float,.ts-edge__small"),rb)).filter(function(r){return r.r>r.l}),placed=[];
  ps.sort(function(a,b){return parseFloat(a.style.top)-parseFloat(b.style.top)}).forEach(function(el){var h=el.offsetHeight,w=el.offsetWidth,x=parseFloat(el.style.left),y=parseFloat(el.style.top),
      W=ph.offsetWidth,m=gap,left=el.classList.contains("at-l")?x:el.classList.contains("at-r")?x-w:x-w/2;
    left=Math.max(m+sideL,Math.min(W-m-sideR-w,left));y=Math.max(t0+h/2,Math.min(b0-h/2,y));
    var hit=function(r){return left<r.r+gap&&left+w>r.l-gap&&y-h/2<r.b+gap&&y+h/2>r.t-gap};
    models.forEach(function(r){if(hit(r))y=r.t-gap-h/2>=t0+h/2?r.t-gap-h/2:r.b+gap+h/2});
    placed.forEach(function(r){if(hit(r))y=r.b+gap+h/2});
    // pushed back onto an obstacle by a pointer before it (round P10.2: Azu over the bar): go up over both instead
    var ob=models.filter(hit)[0];if(ob){y=ob.t-gap-h/2;for(var n=0;n<placed.length;n++){var pr2=placed.filter(hit)[0];if(!pr2)break;y=pr2.t-gap-h/2}if(y-h/2<t0||models.some(hit)){el.hidden=true;return}}
    if(y+h/2>b0){el.hidden=true;return}
    el.style.left=left.toFixed(0)+"px";el.style.top=(y-h/2).toFixed(0)+"px";el.classList.add("placed");placed.push({l:left,r:left+w,t:y-h/2,b:y+h/2})});
  /* round V7h0: every redraw of the pointers (a state, a setting, the camera) hides those under an open control at once (world/world.js) */
  if(typeof worldHideUnder==="function")worldHideUnder()}
/* round V4 (M3j: labels yield to keep-out boxes): an edge pointer placed on the screen is a keep-out box for the wall's names (world/
   world.js wallLabelsDraw: a name it would cover moves beside it, its leader line drawn), so a pointer never sits over a place's name.
   Unity: the pointer layer registers its rects in Wall's KeepOutRegistry */
on("world.labelChrome",function(v,e){return v.concat([].map.call(ph.querySelectorAll(".mn-ptr.placed"),function(el){if(el.hidden||!el.offsetWidth)return null;
  var x=parseFloat(el.style.left),y=parseFloat(el.style.top);return{id:"ptr",box:{x:(x-e.g.ox)/e.sc,y:(y-e.g.oy)/e.sc,w:el.offsetWidth/e.sc,h:el.offsetHeight/e.sc}}}).filter(Boolean))});
/* Azu standing over the action bar's ✦ (its middle slot): a touch target each side of the bar's centre, as tall as him above its top
   (read from the bar, so it holds before the guide button's layer is drawn) */
function ptrAzuBox(root,bar,rb,tt){if(!bar||!bar.getClientRects().length||typeof mainBarHasGuide!=="function"||!mainBarHasGuide())return[];var r=rb(bar),c=(r.l+r.r)/2;return[{l:c-tt,r:c+tt,t:r.t-tt*1.2,b:r.t}]}
/* a tap on a pointer turns the camera to the place (frontal, the place at the centre); its On tap stays closed */
ph.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-mainptr]");if(!b)return;e.stopPropagation();var p=D.wall.pois.filter(function(x){return x.id===b.dataset.mainptr})[0];if(!p)return;
  var g=camGeom(),pl=D.wall.plane,sx=g.W-g.dw,sy=g.H-g.dh;ui.camYaw=ui.camPitch=ui.camRoll=0;if(sx)ui.camX=Math.max(0,Math.min(1,(g.W/2-p.pos.x/pl.w*g.dw)/sx));if(sy)ui.camY=Math.max(0,Math.min(1,(g.H/2-p.pos.y/pl.h*g.dh)/sy));
  feedback("tap");emit("phone.moved");camPaint();renderPhone(false)},true);
