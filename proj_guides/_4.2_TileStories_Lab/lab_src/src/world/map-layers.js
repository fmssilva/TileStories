/* Today's city on the tiles (round B2, calls 178, 184; study _4.10 M1-M3, §5.2, §5.4, P10.M2's core): the Map layer looks drawn on the
   wall from the baked layers (world/geo-plan.js geoRebake: today's streets and shore from the OSM fixture, each place's spot today), the
   painting always visible under them. One look rule (fixed, _4.10 Q6): the painting dims to at most 70 % (85 % for Calm: the look's dim
   knob, its Calm form), the lines a constant width on the screen, each over a dark casing with a bright glow, the shore over a wide water
   band, the spots' rings large (call 187 b: the contrast that lets them stand out on any tile) (never the city's true width: a 15 m street is 3 mm of tiles), at most 5
   street names (Fun and text L 3, the rest in a list under the bar for text L), a reveal along the river from the museum's end (Calm and
   Reduce Motion: a fade), the credit while a layer shows ("© OpenStreetMap contributors"), Expert's honesty line ("drawn to about 30 m").
   - The doors (_4.10 §5.4): the ✦ menu's Today's city (cue Button: the wall's time sweeps to Today, by "map", then the layers reveal) and
     the time control's offer when it reaches Today (cue Time and date: "Show me today!" and the guide's offer, once a session). The layers'
     When is Today (each look's when): the time leaving Today fades them, coming back shows them; ⌂ As painted takes them away.
   - The forms: Fun "Where is it now?" (three names, the stamps Still here! · Gone, but its spot is here!), Expert (five names,
     the distance from the museum, the honesty line), Calm (no glow, a fade, the painting at 85 %), Reduce Motion (a fade), text L.
   - The bar (on the app's glass at the top): its title, a switch a layer (Streets · Shore · Places today), the credit and Expert's
     honesty line, ⌂ As painted; text L: the streets in view in words.
   Unity: MapLayerView (the baked polylines as one ribbon mesh with a soft emissive URP shader, parented to the tracked wall; the labels
   in the marker-label system), the bar a UI Toolkit view; the dim a quad over the wall's art. */
["ml_title","ml_menu_line","ml_streets","ml_shore","ml_places","ml_credit","ml_honest","ml_see","ml_km","ml_walk","ml_still","ml_part","ml_gone","ml_inview","ml_more","ml_shore_tag",
 "ml_offer","ml_streets_line","ml_shore_line","ml_spots_line","ml_honest_line","ml_gone_short","ml_part_short"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the fixed rules: Fun's and text L's names at most; the fade out (s); the reveal's soft edge (the plane's share); text L's list */
/* spot_gap_px (80 → 100 %, B2's To 100 %): the spots of Today's city closer than this on the phone (the long wall, the camera far) show
   their words for the place in focus only, so they never compete with the markers' names */
var ML_RULES={labels_small:3,out_s:0.6,edge:0.08,inview:6,spot_gap_px:90,chrome_gap_px:4};
/* (80 → 100 % · The map, part 3, item 222) the phone's chrome over the wall while Today's city shows: the city bar, the pointers to places
   off the screen, the direction badge, You are here and the guide on the wall. A word of the layers or a wall name never sits under one (a word cut under a chip
   reads as broken): it takes its short form or waits for its focus. -> [{x0, y0, x1, y1, sel}] in the wall's units (skip: selectors left out) */
var ML_CHROME=[".ml-bar",".mn-ptr.placed",".gw-dir",".gw-here",".azfab.onwall",".azfab.onwall .azgl"];
function mlChromeBoxes(e,skip){var cv=e.ctx.canvas.getBoundingClientRect(),q=cv.width/(e.ctx.canvas.offsetWidth||cv.width)||1,g=ML_RULES.chrome_gap_px,out=[],
    X=function(v){return((v-cv.left)/q-e.g.ox)/e.sc},Y=function(v){return((v-cv.top)/q-e.g.oy)/e.sc};
  // the page may show the phone scaled (q): its rects come back to the canvas's own pixels first
  ML_CHROME.forEach(function(sel){if(skip&&skip.indexOf(sel)>=0)return;[].forEach.call(ph.querySelectorAll(sel),function(el){var r=el.getBoundingClientRect();if(!r.width||!r.height)return;
    out.push({sel:sel,x0:X(r.left)-g/e.sc,y0:Y(r.top)-g/e.sc,x1:X(r.right)+g/e.sc,y1:Y(r.bottom)+g/e.sc})})});return out}
/* the wall's own names keep off the same chrome while Today's city shows (world/world.js asks; labelsPlace hides a name with no free room) */
on("world.labelChrome",function(v,e){return mlShown()?v.concat(mlChromeBoxes(e).map(function(b){return{id:"chrome",hard:true,box:{x:b.x0,y:b.y0,w:b.x1-b.x0,h:b.y1-b.y0}}})):v});
/* a name's short form on the wall: its leading article off (the, o, a, os, as) */
function mlShortName(n){return String(n||"").replace(/^(the|o|a|os|as)\s+/i,"")}
/* the visitor's group (runtime): on, which layers, the reveal's start, the lines said this time */
ui.city={on:false,layers:{streets:true,shore:true,spots:true,city3d:false,oldmap:false},t0:0,hideT0:0,shown:false,said:{},offered:false,by:""};
/* the wall's map uses (Places › The wall › On the wall, cue Button), each resolved now */
function mlUses(){return(D.wall.onWall||[]).map(function(u){var r=effectResolve(u);return r&&r.kind==="map layer"?{u:u,r:r,layer:r.o.layer}:null}).filter(Boolean)}
/* is the time at Today (every map look's When) */
function mlTimeFits(){return mlUses().every(function(m){return whenFits(effectWhen(m.u))})}
/* the layers show now: the group on, the time at Today, the wall on the phone */
function mlShown(){return ui.city.on&&worldOn()&&mlTimeFits()}
function mlFun(){return audienceNow()==="fun"}
function mlBig(){return["l","xl"].indexOf(profileNow().text)>=0}

/* ----- the doors ----- */
/* the group on: from the ✦ menu (the time sweeps to Today first) or the control's offer (already there); the guide's lines once */
/* (80 → 100 %) one control on screen (D.wall.time.rules.oneControl): the city bar takes the time control's place (the years stay where it left them) */
function mlOpen(by){var C=ui.city;if(ui.tc&&typeof timeRules==="function"&&timeRules().oneControl)tcHide();C.on=true;C.by=by||"menu";C.said={};var today=stopIndex("years","today");emit("ml.opened",C.by);
  if(timeState().years!==today)timeGlide(today,"map",function(){mlReveal()});else mlReveal()}
function mlReveal(){var C=ui.city;if(!C.on)return;C.t0=performance.now()/1000;C.shown=true;mlBar();worldKick();
  // the guide: the streets, then the shore (and Expert's honesty), once a time the group opens
  var ln=["ml_streets_line","ml_shore_line"].concat(mlFun()?[]:["ml_honest_line"]).filter(function(k){return!C.said[k]&&(k!=="ml_shore_line"||C.layers.shore)}),i=0;
  (function nx(){if(i>=ln.length||!ui.city.on)return;var k=ln[i++];C.said[k]=1;say(TXT(k),function(){},nx)})()}
/* the group off (⌂ As painted, Done, another screen): the layers fade out */
function mlClose(){var C=ui.city;if(!C.on)return;C.on=false;C.hideT0=performance.now()/1000;mlBar();worldKick();emit("ml.closed")}
on("gb.items",function(out){if(!(worldOn()&&ui.stop==="closed"&&!G.scene&&mlUses().length))return out;var i=out.indexOf("time");out=out.slice();out.splice(i>=0?i+1:out.length,0,"city");return out});
on("gb.item",function(k){if(k==="city")return{title:TXT("ml_title"),line:TXT("ml_menu_line"),icon:"map"}});
on("gb.go",function(k){if(k!=="city")return;mlOpen("menu");return true});
/* the time control at Today: its offer (a chip, and the guide's line once a control's session) */
on("tc.acts",function(h){if(!ui.tc||ui.city.on||!mlUses().length||!mlTimeFits()||ui.tc.glide)return h;return h+compHtml("chip",{label:TXT("ml_see"),icon:"map",kind:"suggestion",attrs:' data-ml="see"'})});
on("tc.opened",function(){ui.city.offered=false});
on("timeChanged",function(c){var C=ui.city;if(c&&c.axis==="years"){var fits=mlTimeFits();
    // the offer at Today, once a session (the cue Time and date): the control reached it, the group not on
    if(ui.tc&&fits&&!C.on&&!C.offered&&!G.timeGlide&&!(G.scene&&G.scene.saying)){C.offered=true;say(TXT("ml_offer"),function(){},function(){})}
    // home (⌂ As painted) takes the group away; leaving Today fades it, coming back shows it again
    if(C.on&&c.by==="home"&&timeState().years===axisHome("years"))mlClose();if(C.on){if(fits&&!C.shown){C.shown=true;C.t0=performance.now()/1000}else if(!fits&&C.shown){C.shown=false;C.hideT0=performance.now()/1000}mlBar()}}
  worldKick()});
on("screenChanged",function(){if(ui.city.on&&(ui.view!=="main"||ui.stop!=="closed"))mlClose()});
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ml]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");var k=t.dataset.ml,C=ui.city;
  if(k==="see"){if(ui.tc)ui.tc.lastTouch=performance.now();mlOpen("offer");if(ui.tc)tcDraw();return}
  if(k==="home"){mlClose();timeGlide(axisHome("years"),"home");return}
  // a layer's switch: on or off (its line the first time it comes on)
  var was=C.layers[k];C.layers[k]=!was;emit("ml.layer",k,!was);if(!was&&k!=="city3d"){var ln=k==="spots"?"ml_spots_line":k==="shore"?"ml_shore_line":"ml_streets_line";if(!C.said[ln]){C.said[ln]=1;say(TXT(ln),function(){},function(){})}}mlBar();worldKick()},true);

/* ----- the bar: the title, the switches, the credit and the honesty line, ⌂ ----- */
function mlBar(){var el=ph.querySelector(".ml-bar"),C=ui.city,show=C.on&&C.shown;if(!show){if(el)el.remove();return}if(!el){el=document.createElement("div");el.className="ml-bar";el.setAttribute("role","group");ph.appendChild(el)}
  el.setAttribute("aria-label",TXT("ml_title"));var big=mlBig(),hm=geoHonestM(),inv=big?mlInView():[];
  el.className="ml-bar"+(big?" ml-bar--big":"");
  el.innerHTML='<div class="ml-bar__head"><b class="ml-bar__title">'+esc(TXT("ml_title"))+'</b>'+compHtml("chip",{label:TXT("tc_home"),icon:"home",kind:"suggestion",attrs:' data-ml="home"'})+'</div>'+
    '<div class="ml-bar__layers">'+[["streets","ml_streets"],["shore","ml_shore"],["spots","ml_places"]].concat(mlUses().some(function(m){return m.layer==="city3d"})?[["city3d","ml_city3d"]]:[]).concat(typeof oldOn==="function"&&oldOn()?[["oldmap","ml_oldmap"]]:[]).map(function(x){return compHtml("chip",{label:TXT(x[1]),kind:"filter",on:!!C.layers[x[0]],attrs:' data-ml="'+x[0]+'" aria-pressed="'+!!C.layers[x[0]]+'"'})}).join("")+'</div>'+
    '<div class="ml-bar__credit">'+esc(TXT("ml_credit"))+(C.layers.city3d?' · '+esc(TXT("ml_city3d_credit")):"")+(C.layers.oldmap&&typeof oldOn==="function"&&oldOn()?' · '+esc(TXT("ml_oldmap_credit")):"")+(!mlFun()&&hm?' · '+esc(fmt(TXT("ml_honest"),hm)):"")+'</div>'+
    // (80 → 100 % · The map, part 2) Expert's sources line under the city in 3D: where its shapes and heights come from
    (C.layers.city3d&&audienceNow()==="expert"&&typeof GEO_HEIGHTS_LAB!=="undefined"?'<div class="ml-bar__sources">'+esc(fmt(TXT("ml_city3d_sources"),fmtNum(GEO_HEIGHTS_LAB.b.length)))+'</div>':"")+
    (inv.length?'<div class="ml-bar__inview">'+esc(fmt(TXT("ml_inview"),fmtList(inv.slice(0,ML_RULES.inview).concat(inv.length>ML_RULES.inview?[fmt(TXT("ml_more"),inv.length-ML_RULES.inview)]:[]))))+'</div>':"");
  var sr=ph.querySelector(".mainc .mn-top");el.style.top=(sr&&sr.getClientRects().length?sr.offsetTop+sr.offsetHeight+8:worldBand().y0+8)+"px"}
/* the streets in view (text L's list): every baked street with a stretch on the screen, by class, each name once */
function mlInView(){var B=geoRebake(),seen={},out=[];B.streets.slice().sort(function(a,b){return a.c-b.c}).forEach(function(w){if(seen[w.n])return;if(w.pts.some(function(q){var s=worldToScreen(q[0],q[1]);return s.x>0&&s.x<ph.offsetWidth&&s.y>0&&s.y<ph.offsetHeight})){seen[w.n]=1;out.push(w.n)}});return out}

/* ----- the drawing: under the places (their markers stay on top), over the art and Wall Life ----- */
/* the group's alpha now (the reveal in, the fade out) and the reveal's sweep (0..1, full form only); Reduce Motion's fade comes from the
   resolver in ms (the kind's duration knob, D.app.motion.reduced) */
function mlEnv(now,u){var C=ui.city,R=u.r,full=R.fx.form==="full"&&R.o.reveal==="river",d=Math.max(0.01,(+R.o.reveal_s||0)/(R.fx.form==="reduced"?1000:1));
  if(C.on&&C.shown){var k=Math.min(1,(now-C.t0)/Math.max(0.01,d));if(k<1)WORLD.busy=true;return{a:full?1:k,sweep:full?k:1,on:true}}
  var o=1-Math.min(1,(now-C.hideT0)/ML_RULES.out_s);if(o>0)WORLD.busy=true;return{a:Math.max(0,o),sweep:1,on:false}}
on("world.drawUnder",function(e,now){var U=mlUses();ML.pend=[];if(!U.length||!worldOn())return;var C=ui.city,env=mlEnv(now,U[0]);if(env.a<=0.001){ML.drawn={};return}
  var B=geoRebake(),x=e.ctx,pl=e.pl,u=1/e.sc,act=U.filter(function(m){return C.layers[m.layer]}),dim=act.reduce(function(n,m){return Math.max(n,+m.r.o.dim||0)},0);ML.drawn={};
  // the painting dims (the one look rule's cap), then each layer, revealed along the river from the museum's end (the right)
  x.save();if(dim>0){x.globalAlpha=Math.min(0.3,dim)*env.a;x.fillStyle=themeVar("--ts-map-dim");x.fillRect(-pl.w,-pl.h,pl.w*3,pl.h*3);x.globalAlpha=1}
  var x0=env.sweep<1?pl.w*(1-env.sweep*(1+ML_RULES.edge)):-pl.w;if(env.sweep<1){x.beginPath();x.rect(x0,-pl.h,pl.w*3,pl.h*3);x.clip()}ML.x0=x0;
  act.forEach(function(m){x.globalAlpha=env.a;if(m.layer==="streets")mlStreets(e,B.streets,m.r,u);else if(m.layer==="shore")mlShore(e,B.shore,m.r,u);else if(m.layer==="spots")mlSpots(e,B.spots,m.r,u);else if(m.layer==="city3d"&&typeof mlCity3d==="function")mlCity3d(e,m.r,env);else if(m.layer==="oldmap"&&typeof mlOldmap==="function")mlOldmap(e,m.r,env);ML.drawn[m.layer]=Math.round(env.a*100)/100});
  x.restore();ML.env=env;ML.dim=Math.min(0.3,dim)*env.a});
/* the layers' words over everything, after the places' names are placed (world.drawOver): each kept off the markers, the places' names
   (WORLD.placed), the phone's chrome (mlChromeBoxes) and each other, the most important first (the edge arrow's, the place in focus, the
   shore's, the spots', then the streets'); (80 → 100 % · The map, part 3) each tries its forms in turn (a spot: its two lines, its first,
   its short form), and one that finds no room for any is left out: its full words come with its focus */
on("world.drawOver",function(e){var rank={edge:-1,old:-0.2,shore:0,spot:1,street:2},fr=function(q){return rank[q.kind]-(q.id&&q.id===WORLD.focus?0.5:0)},P=(ML.pend||[]).slice().sort(function(p,q){return fr(p)-fr(q)});ML.labels=[];ML.forms={};ML.boxes=[];ML.edgeRect=null;if(!P.length)return;var x=e.ctx,u=1/e.sc,env=ML.env||{a:1},taken=[],band=worldBand({m:6,units:e}),halo=themeVar("--ts-text-halo"),count={};
  D.wall.pois.forEach(function(p){if(scopeShown(p,scopeNow()))taken.push({x0:p.pos.x-16*u,y0:p.pos.y-16*u,x1:p.pos.x+16*u,y1:p.pos.y+16*u})});
  (WORLD.placed||[]).forEach(function(L0){if(!L0.hidden)taken.push({x0:(L0.x-e.g.ox)/e.sc,y0:(L0.y-e.g.oy)/e.sc,x1:(L0.x+L0.w-e.g.ox)/e.sc,y1:(L0.y+L0.h-e.g.oy)/e.sc})});
  // (80 → 100 % · The map, part 3) the phone's chrome is taken; the edge arrow's words alone pass under You are here (it makes room for them)
  var chrome=mlChromeBoxes(e),under=function(b,t){return b.x0<t.x1&&b.x1>t.x0&&b.y0<t.y1&&b.y1>t.y0};
  var hit=function(b,q){return b.x0<band.x0||b.x1>band.x1||b.y0<band.y0||b.y1>band.y1||b.x0<ML.x0&&q.kind!=="edge"||taken.some(function(t){return under(b,t)})||chrome.some(function(t){return!(q.kind==="edge"&&t.sel===".gw-here")&&under(b,t)})};
  P.forEach(function(q){if(q.max!=null&&(count[q.kind]||0)>=q.max)return;var spot=null,lines=null,form=0;
    (q.alts||[q.lines]).some(function(ls,fi){x.save();var w=0;ls.forEach(function(t,k){x.font=(q.fonts||[q.font])[fi][k];w=Math.max(w,x.measureText(t).width)});x.restore();
      var h=q.pt*u*(ls.length>1?2.3:1.25);q.at.some(function(a){var bx=a.anchor==="left"?{x0:a.x,y0:a.y-h/2,x1:a.x+w,y1:a.y+h/2}:a.anchor==="right"?{x0:a.x-w,y0:a.y-h/2,x1:a.x,y1:a.y+h/2}:{x0:a.x-w/2,y0:a.y-h/2,x1:a.x+w/2,y1:a.y+h/2};
        var ex=Math.abs(Math.sin(a.ang||0))*w/2;bx={x0:bx.x0,y0:bx.y0-ex,x1:bx.x1,y1:bx.y1+ex};if(hit(bx,q))return false;spot={a:a,bx:bx};return true});
      if(spot){lines=ls;form=fi}return!!spot});
    if(q.id)ML.forms[q.id]=spot?form:-1;if(!spot)return;taken.push(spot.bx);ML.boxes.push({kind:q.kind,id:q.id||"",l:spot.bx.x0*e.sc+e.g.ox,t:spot.bx.y0*e.sc+e.g.oy,r:spot.bx.x1*e.sc+e.g.ox,b:spot.bx.y1*e.sc+e.g.oy});count[q.kind]=(count[q.kind]||0)+1;if(q.kind==="street")ML.labels.push(lines[0]);var a=spot.a,fonts=(q.fonts||[q.font])[form];
    // the edge arrow and its words, in the phone's px: You are here keeps off them (world/geo-way.js gwHereAt)
    if(q.kind==="edge"){var A0=q.arrow,b=spot.bx,ux=Math.min(A0.x0,b.x0),uy=Math.min(A0.y0,b.y0),vx=Math.max(A0.x1,b.x1),vy=Math.max(A0.y1,b.y1);ML.edgeRect={l:ux*e.sc+e.g.ox,t:uy*e.sc+e.g.oy,r:vx*e.sc+e.g.ox,b:vy*e.sc+e.g.oy}}
    x.save();x.globalAlpha=env.a;x.translate(a.anchor==="left"?spot.bx.x0:a.anchor==="right"?spot.bx.x1:(spot.bx.x0+spot.bx.x1)/2,(spot.bx.y0+spot.bx.y1)/2);x.rotate(a.ang||0);x.textAlign=a.anchor==="left"?"left":a.anchor==="right"?"right":"center";x.textBaseline="middle";x.lineJoin="round";x.lineWidth=3*u;x.strokeStyle=halo;
    lines.forEach(function(t,k){var dy=lines.length>1?(k?0.55:-0.55)*q.pt*u:0;x.font=fonts[k];x.strokeText(t,0,dy);x.fillStyle=q.col;x.fillText(t,0,dy)});x.restore()})});
var ML={drawn:{},labels:[],env:null,dim:0,pend:[],x0:0};
/* a polyline's path (on the screen: the knobs in pt, constant whatever the camera's distance) */
function mlPath(x,pts){x.beginPath();x.moveTo(pts[0][0],pts[0][1]);for(var i=1;i<pts.length;i++)x.lineTo(pts[i][0],pts[i][1]);x.lineJoin="round";x.lineCap="round"}
/* a polyline's dark casing (call 187 b): wider than its line by cas on each side, drawn for every line of a layer before any glow, so a
   crossing never cuts a line already drawn; it keeps the line readable on pale and dark tiles alike */
function mlCasing(x,pts,w,cas){if(pts.length<2||!(cas>0))return;mlPath(x,pts);x.save();x.strokeStyle=themeVar("--ts-map-casing");x.lineWidth=w+2*cas;x.stroke();x.restore()}
/* (80 → 100 % · The map, part 2, _4.10 M1's Fun form) chalk lines, the look's knob Chalk lines (Off · For Fun · Always; Today's streets and
   shore: For Fun, the treasure map's lines): the line drawn as chalk over its dark casing, no glow: a long-dash stroke and a thinner,
   offset second pass of short dashes, so its edge reads grainy, as chalk on a slate. Unity: MapLayerView's chalk ribbon (a tiling chalk
   texture on the line mesh, no emissive) */
function mlChalkOn(r){var c=r&&r.o&&r.o.chalk;return c==="always"||c==="fun"&&mlFun()}
function mlChalk(x,pts,w,col){if(pts.length<2)return;mlPath(x,pts);x.save();x.lineCap="butt";x.strokeStyle=col;x.lineWidth=w;x.setLineDash([w*2.4,w*0.5]);x.globalAlpha*=0.92;x.stroke();
  x.translate(w*0.18,-w*0.12);x.lineWidth=w*0.55;x.setLineDash([w*0.9,w*1.3]);x.globalAlpha*=0.55;mlPath(x,pts);x.stroke();x.restore()}
/* a polyline with its glow over the casing: the glow added light (brighter than the painting under it), then the line itself */
function mlLine(x,pts,w,glow,col,gcol,dpr){if(pts.length<2)return;mlPath(x,pts);
  if(glow>0){x.save();x.strokeStyle=gcol;x.shadowColor=gcol;x.shadowBlur=glow*dpr;x.lineWidth=w*1.6;x.globalCompositeOperation="lighter";x.globalAlpha*=0.8;x.stroke();x.restore()}x.strokeStyle=col;x.lineWidth=w;x.stroke()}
/* a label's font in the wall's units (the wall labels' size: never under 13 pt, following the text step), its weight, a share of it */
function mlFont(w,k){var pt=wallLabelPt({label_pt:13})*(k||1);return w+" "+(pt/(WORLD.env?WORLD.env.sc:1))+"px "+themeVar("--ts-font-body")}
/* today's streets: each class a width (primary the knob's, secondary and tertiary thinner); their names asked for, the most important
   first (class, then the longest stretch on the screen), along their longest straight stretch (level when steep), at most the look's
   (Fun and text L 3) */
function mlStreets(e,SS,r,u){var x=e.ctx,w=(+r.o.width_pt||2)*u,cas=(+r.o.casing_pt||0)*u,ink=themeVar("--ts-map-ink"),gl=themeVar("--ts-map-glow"),k=[1,1,0.8,0.62],by={},band=worldBand({m:6,units:e}),pt=wallLabelPt({label_pt:13});
  SS.forEach(function(s){mlCasing(x,s.pts,w*k[s.c],cas)});
  var chalk=mlChalkOn(r);ML.chalk=chalk;SS.forEach(function(s){if(chalk)mlChalk(x,s.pts,w*k[s.c],ink);else mlLine(x,s.pts,w*k[s.c],+r.o.glow_pt||0,ink,gl,e.dpr);
    for(var i=0;i<s.pts.length-1;i++){var a=s.pts[i],b=s.pts[i+1],L0=Math.hypot(b[0]-a[0],b[1]-a[1]),m=[(a[0]+b[0])/2,(a[1]+b[1])/2];if(m[0]<band.x0||m[0]>band.x1||m[1]<band.y0||m[1]>band.y1)continue;
      var c=by[s.n]||(by[s.n]={n:s.n,c:s.c,L:0,segs:[]});c.c=Math.min(c.c,s.c);c.L=Math.max(c.L,L0);c.segs.push({a:a,b:b,m:m,L:L0})}});
  var n=mlFun()||mlBig()?Math.min(ML_RULES.labels_small,+r.o.labels||0):+r.o.labels||0;
  Object.keys(by).map(function(k2){return by[k2]}).sort(function(p,q){return p.c-q.c||q.L-p.L}).forEach(function(c){var at=[];
    c.segs.sort(function(p,q){return q.L-p.L}).slice(0,4).forEach(function(sg){var ang=Math.atan2(sg.b[1]-sg.a[1],sg.b[0]-sg.a[0]);if(ang>Math.PI/2)ang-=Math.PI;if(ang<-Math.PI/2)ang+=Math.PI;if(Math.abs(ang)>0.6)ang=0;
      at.push({x:sg.m[0],y:sg.m[1]-pt*u*0.7,ang:ang},{x:sg.m[0],y:sg.m[1]+pt*u*0.7,ang:ang})});
    ML.pend.push({kind:"street",max:n,lines:[c.n],font:[mlFont(600)],pt:pt,col:ink,at:at})})}
/* today's shore: a wide water band (call 187 b), its casing, the river's line, and its name over its stretch on the screen (the middle first) */
function mlShore(e,SS,r,u){var x=e.ctx,col=themeVar("--ts-map-water"),w=(+r.o.width_pt||3)*u,bw=(+r.o.band_pt||0)*u;ML.shorePts=0;
  SS.forEach(function(s){if(bw>0&&s.pts.length>1){mlPath(x,s.pts);x.save();x.strokeStyle=themeVar("--ts-map-water-band");x.lineWidth=bw;x.stroke();x.restore()}mlCasing(x,s.pts,w,(+r.o.casing_pt||0)*u)});
  SS.forEach(function(s){ML.shorePts+=s.pts.length;if(mlChalkOn(r))mlChalk(x,s.pts,w,col);else mlLine(x,s.pts,w,+r.o.glow_pt||0,col,col,e.dpr)});
  var s0=SS[0];if(!s0||!(+r.o.labels>0))return;var band=worldBand({m:6,units:e}),in_=s0.pts.filter(function(q){return q[0]>band.x0+30*u&&q[0]<band.x1-30*u});if(!in_.length)return;var pt=wallLabelPt({label_pt:13});
  ML.pend.unshift({kind:"shore",max:1,lines:[TXT("ml_shore_tag")],font:[mlFont(700)],pt:pt,col:col,at:[0.5,0.3,0.7,0.15,0.85].map(function(f){var q=in_[Math.floor(f*(in_.length-1))];return{x:q[0],y:q[1]-pt*u*0.9}})})}
/* each place's spot today: its dot by its state (standing a solid dot, in part a half, gone a dotted ring), a dashed leader from its
   marker (Calm none), and its words asked for: Fun the stamp, Expert its name today; then its distance from here (Fun a walk) */
function mlSpots(e,SS,r,u){var x=e.ctx,ink=themeVar("--ts-map-ink"),R=(+r.o.ring_pt||6)*u,cas=(+r.o.casing_pt||0)*u,pt=wallLabelPt({label_pt:13}),fun=mlFun();ML.spots=[];
  // small sizes: the nearest two spots on the phone under spot_gap_px apart: their words for the place in focus only
  var shown=SS.filter(function(s){var p=placeById(s.id);return p&&s.inside&&scopeShown(p,scopeNow())}),gap=1e9;shown.forEach(function(a,i){shown.slice(i+1).forEach(function(b){gap=Math.min(gap,Math.hypot(a.x-b.x,a.y-b.y)*e.sc)})});
  var focusOnly=gap<ML_RULES.spot_gap_px;ML.spotWords=focusOnly?"focus":"all";
  SS.forEach(function(s){var p=placeById(s.id);if(p&&!s.inside&&s.edge&&scopeShown(p,scopeNow())){mlSpotEdge(e,s,p,r,u,R,cas,pt,ink);return}if(!p||!s.inside||!scopeShown(p,scopeNow()))return;var st=s.state;
    if(r.o.leaders){x.save();x.setLineDash([3*u,3*u]);x.strokeStyle=ink;x.globalAlpha*=0.8;x.lineWidth=(+r.o.width_pt||1.5)*u;x.beginPath();x.moveTo(p.pos.x,p.pos.y);x.lineTo(s.x,s.y);x.stroke();x.restore()}
    // the ring's dark casing first (a disc a casing wider), then the ring itself with its glow
    if(cas>0){x.save();x.fillStyle=themeVar("--ts-map-casing");x.beginPath();x.arc(s.x,s.y,R+cas+u,0,Math.PI*2);x.fill();x.restore()}
    x.save();x.shadowColor=themeVar("--ts-map-glow");x.shadowBlur=(+r.o.glow_pt||0)*e.dpr;x.lineWidth=2.4*u;x.strokeStyle=ink;x.fillStyle=ink;x.beginPath();x.arc(s.x,s.y,R,0,Math.PI*2);
    if(st==="gone"){x.setLineDash([2*u,2.4*u]);x.stroke()}else if(st==="part"){x.stroke();x.beginPath();x.moveTo(s.x,s.y-R);x.arc(s.x,s.y,R,-Math.PI/2,Math.PI/2);x.closePath();x.fill()}else x.fill();x.restore();
    var nm=L(p.today.name||T("",""))||L(p.name),w1=fun?TXT(st==="gone"?"ml_gone":st==="part"?"ml_part":"ml_still"):nm.charAt(0).toUpperCase()+nm.slice(1),w2=fun?fmt(TXT("ml_walk"),s.walk):fmt(TXT("ml_km"),fmtNum(s.km)),g=R+5*u;
    var ws=fun?TXT(st==="gone"?"ml_gone_short":st==="part"?"ml_part_short":"ml_still"):mlShortName(w1),f1=mlFont(700),f2=mlFont(600,0.92),foc=WORLD.focus===s.id;
    if(!focusOnly||foc)ML.pend.push({kind:"spot",id:s.id,lines:[w1,w2],alts:foc?[[w1,w2],[w1]]:[[w1,w2],[w1],[ws]],fonts:foc?[[f1,f2],[f1]]:[[f1,f2],[f1],[f1]],font:[f1,f2],pt:pt,col:ink,at:[{x:s.x+g,y:s.y,anchor:"left"},{x:s.x-g,y:s.y,anchor:"right"},{x:s.x,y:s.y+g+pt*u*1.2},{x:s.x,y:s.y-g-pt*u*1.2},{x:s.x+g,y:s.y-g-pt*u*1.4,anchor:"left"},{x:s.x-g,y:s.y-g-pt*u*1.4,anchor:"right"},{x:s.x,y:s.y-g-pt*u*3.4}]});
    ML.spots.push({id:s.id,state:st,words:[w1,w2],x:s.x,y:s.y})})}

/* (80 → 100 % · The map, part 2, call 220) a spot past the painting: never at a false spot, held at the plane's edge it lies past, as an
   arrow pointing on out of the painting (over the casing), with its name today (Fun its stamp) and its distance and way from that edge
   ("Praça do Comércio · 0.6 km east"); its leader from the place's marker as the others' */
function mlSpotEdge(e,s,p,r,u,R,cas,pt,ink){var x=e.ctx,E=s.edge,a={right:0,left:Math.PI,top:-Math.PI/2,bottom:Math.PI/2}[E.side],ox=Math.cos(a),oy=Math.sin(a),k=R*1.6,
    tip=[E.x-ox*R*0.2,E.y-oy*R*0.2],b0=[tip[0]-ox*k-oy*k*0.7,tip[1]-oy*k+ox*k*0.7],b1=[tip[0]-ox*k+oy*k*0.7,tip[1]-oy*k-ox*k*0.7],fun=mlFun();
  if(r.o.leaders){x.save();x.setLineDash([3*u,3*u]);x.strokeStyle=ink;x.globalAlpha*=0.8;x.lineWidth=(+r.o.width_pt||1.5)*u;x.beginPath();x.moveTo(p.pos.x,p.pos.y);x.lineTo((b0[0]+b1[0])/2,(b0[1]+b1[1])/2);x.stroke();x.restore()}
  x.save();x.beginPath();x.moveTo(tip[0],tip[1]);x.lineTo(b0[0],b0[1]);x.lineTo(b1[0],b1[1]);x.closePath();x.lineJoin="round";if(cas>0){x.strokeStyle=themeVar("--ts-map-casing");x.lineWidth=2*cas+2*u;x.stroke()}
  x.shadowColor=themeVar("--ts-map-glow");x.shadowBlur=(+r.o.glow_pt||0)*e.dpr;x.fillStyle=ink;x.fill();x.restore();
  var nm=L(p.today.name||T("",""))||L(p.name),st=s.state,w1=fun?TXT(st==="gone"?"ml_gone":st==="part"?"ml_part":"ml_still"):nm.charAt(0).toUpperCase()+nm.slice(1),w2=fmt(TXT("ml_edge"),fmtNum(E.km),TXT("gw_c_"+E.dir.replace("-","_"))),g=k+5*u,
    bx=E.side==="right"?{x:tip[0]-g,y:tip[1],anchor:"right"}:E.side==="left"?{x:tip[0]+g,y:tip[1],anchor:"left"}:{x:tip[0],y:tip[1]+(E.side==="top"?g+pt*u*1.2:-g-pt*u*1.2)};
  // (80 → 100 % · The map, part 3, call 223) its words by the arrow, placed before every other word: beside it, then just over or under it
  var ws=fun?TXT(st==="gone"?"ml_gone_short":st==="part"?"ml_part_short":"ml_still"):mlShortName(w1),f1=mlFont(700),f2=mlFont(600,0.92);
  if(ML.spotWords!=="focus"||WORLD.focus===s.id)ML.pend.push({kind:"edge",id:s.id,lines:[w1,w2],alts:[[w1,w2],[ws,w2],[w2]],fonts:[[f1,f2],[f1,f2],[f2]],font:[f1,f2],pt:pt,col:ink,
    arrow:{x0:Math.min(tip[0],b0[0],b1[0]),y0:Math.min(tip[1],b0[1],b1[1]),x1:Math.max(tip[0],b0[0],b1[0]),y1:Math.max(tip[1],b0[1],b1[1])},at:[bx,{x:bx.x,y:bx.y-pt*u*1.6,anchor:bx.anchor},{x:bx.x,y:bx.y+pt*u*1.6,anchor:bx.anchor}]});
  ML.spots.push({id:s.id,state:st,words:[w1,w2],x:E.x,y:E.y,edge:E.side})}

/* ----- the voice registry: the offer, the streets, the shore, the spots, the honesty line, each audience ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["ml_offer","the offer at Today"],["ml_streets_line","the streets"],["ml_shore_line","the shore"],["ml_spots_line","where it stands today"],["ml_honest_line","the honesty line"]].forEach(function(x){V.add("world/map-layers","Today's city · "+x[1]+who,V.tx(x[0]))})})});

/* ----- the Editor: each map row's ▶ shows its layer on the wall (Library › 5.2's looks, 3.1's uses, Georeference) ----- */
rowDemos(function(key){var w=/^D\.wall\.onWall\.(\d+)/.exec(key),use=w?(D.wall.onWall||[])[+w[1]]:null,lay=use&&/^ml_/.test(use.look)?use.look.slice(3):"";
  if(lay||/^D\.effects\.looks\.\d+\./.test(key)&&/ml_/.test(JSON.stringify(getPath(key.split(".").slice(0,4).join("."))||""))||/^tx:ml_/.test(key)||/^D\.wall\.geo\./.test(key))return{wall:true,wait:0,act:function(){if(lay){ui.city.layers={streets:false,shore:false,spots:false};ui.city.layers[lay]=true}else ui.city.layers={streets:true,shore:true,spots:true};mlOpen("editor")},ring:".ml-bar"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("geo.today",{cls:"offer",priority:10,pace:"state",name:"Show me today! and Go see it at a route's end",node:"6.6",unity:"GeoTodayRule"});
