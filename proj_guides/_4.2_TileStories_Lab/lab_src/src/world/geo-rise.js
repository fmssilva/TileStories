/* Today's city from the painter's eye (round 80 % · The map, calls 178, 199; study _4.10 M6 a, M7, M5; the pictures: hero/H8):
   - M6 a, the city in 3D: the look ml_city3d (Library › 5.2 › Map layer looks, form Massing, tier Full) used on 3.1 › On the wall (cue
     Button: Today's city's bar gains City in 3D). Its picture (the record h8_city3d: the massing rendered in Blender through the wall's own
     strip camera, white glaze and cobalt edges, transparent where nothing stands) rises out of the tiles along the tile grid: half-tile
     cells, each column from the ground up, from the museum's end; each cell slides up out of its tile as it comes (the Repaint host's grid
     reveal, the cells rising). Calm: one slow rise; Reduce Motion: a cross-fade. Its credit while it shows.
   - M7, act 4's today's city: the earthquake scene's act 4 shows the photo, today's city or both (3.1 › On the wall › the scene's Acts ›
     Today shows): with both the photo comes first, then a wipe crosses the region to today's city from the painter's eye; in the time
     slider after the scene, today shows the city. Its tag on the wall: "Today's city · from the painter's eye".
   - M5, the new grid over the old city: act 3's part ml_grid (3.1 › the scene's Acts › Act 3 · its parts): today's streets inside the
     region drawn line by line over the painted city as the arcades rise, tagged "Reconstruction · from the 1756 plan". Reduce Motion: no
     drawing animation.
   Unity: MapLayerView's Massing kind (meshes drawn by StripCameraProjection, a vertex shader, 0-4 cm proud of the plane; the rise a
   per-cell threshold in its Shader Graph), the act's wipe a shader mask on the region quad driven by the time control, the grid a
   MapLayerView limited to the region in the WallScene Timeline. */
["ml_city3d","ml_city3d_credit","ml_city3d_line","ws_grid_label","ws_grid_line","ws_city_label","ws_city_line","ml_city3d_sources","rise_h_named","rise_h_bld","rise_h_floors","rise_h_none"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the fixed rules: the rise's stagger (a column's start, the share of the rise), the act's wipe (when both: the photo's share first);
   (80 → 100 % · The map, part 2, _4.10 M6's profiles) Fun's pop (a cell overshoots its tile by pop of its size, then settles) and soft
   tick (every tick_cols-th column as it starts, never closer than tick_ms; a short sine of tick_hz, tick_gain); Expert's heights on tap
   (the nearest footprint with a height on record within near_m of the tap's spot in today's city; a named place of the open map data
   within name_m names it; the chip stays chip_s) */
var RISE_RULES={stagger:0.55,wipe_after:0.4,wipe_share:0.45,pop:0.35,tick_cols:6,tick_ms:90,tick_hz:1500,tick_gain:0.05,near_m:40,name_m:60,chip_s:4};
var RISE={t3d:0,said:{},cols:0,tickAt:0,ticks:0,h:null};
/* the city in 3D's use (cue Button) and its picture */
function riseUse(){return mlUses().filter(function(m){return m.layer==="city3d"})[0]||null}
function riseRec(){return mediaRec("media:h8_city3d")}
function riseImg(){var r=riseRec();return r?whImg(r.file):null}
/* the half-tile cells of the wall, in columns from the museum's end (the right), each from the ground up -> [{x, y, g, col (0..1 from
   the right), row (0..1 from the ground)}] */
function riseCells(B){var pl=D.wall.plane,Tg=D.wall.tiles||{cm:14,ox:0,oy:0},g=Tg.cm*pl.pxcm/2,out=[],x0=Tg.ox+Math.floor((B.x0-Tg.ox)/g)*g,y0=Tg.oy+Math.floor((B.y0-Tg.oy)/g)*g;
  for(var x=x0;x<B.x1;x+=g)for(var y=y0;y<B.y1;y+=g)out.push({x:x,y:y,g:g,col:(B.x1-x)/Math.max(1,B.x1-B.x0),row:(B.y1-y-g)/Math.max(1,B.y1-B.y0)});return out}
/* one cell's rise at k (0..1 of the whole): its columns start one after another; inside a column the ground first */
function riseCellK(c,k){var SG=RISE_RULES.stagger,t=(k*(1+SG)-c.col*SG);return Math.max(0,Math.min(1,(t-c.row*0.5)/0.5))}
/* the picture drawn over a box: risen cells whole, rising ones sliding up out of their tile; k the rise (1: all standing) */
/* Fun's pop: the out-back ease (past 1, then back), so a cell overshoots up out of its tile and settles */
function risePop(t){var c=1.70158*(1+RISE_RULES.pop*2),u=t-1;return 1+(c+1)*u*u*u+c*u*u}
function riseDraw(x,I,box,k,alpha,pop){var im=I.im,sx=im.naturalWidth/D.wall.plane.w,sy=im.naturalHeight/D.wall.plane.h;x.save();x.globalAlpha=alpha;
  if(k>=1){x.beginPath();x.rect(box.x0,box.y0,box.x1-box.x0,box.y1-box.y0);x.clip();x.drawImage(im,0,0,D.wall.plane.w,D.wall.plane.h);x.restore();return}
  var cols={};riseCells(box).forEach(function(c){var ck=riseCellK(c,k);if(ck<=0)return;cols[c.x]=1;var off=(1-(pop?risePop(ck):ck))*c.g;if(pop&&off<0){x.save();x.beginPath();x.rect(c.x,c.y-c.g*RISE_RULES.pop,c.g,c.g*(1+RISE_RULES.pop));x.clip();x.drawImage(im,c.x*sx,c.y*sy,c.g*sx,c.g*sy,c.x,c.y+off,c.g,c.g);x.restore();return}x.save();x.beginPath();x.rect(c.x,c.y,c.g,c.g);x.clip();
    x.drawImage(im,c.x*sx,c.y*sy,c.g*sx,c.g*sy,c.x,c.y+off,c.g,c.g);x.restore()});x.restore();return Object.keys(cols).length}
/* Fun's soft tick: a short sine (code-made, no file), every tick_cols-th column as it starts. Unity: a tiny AudioClip made the same way */
function riseTick(){var now=performance.now();if(now-RISE.tickAt<RISE_RULES.tick_ms)return;RISE.tickAt=now;RISE.ticks++;if(typeof actx==="undefined"||!actx)return;
  try{if(actx.state==="suspended")actx.resume();var o=actx.createOscillator(),g=actx.createGain(),t=actx.currentTime;o.type="sine";o.frequency.value=RISE_RULES.tick_hz;g.gain.setValueAtTime(RISE_RULES.tick_gain*(wsSndDuck?wsSndDuck():1),t);g.gain.exponentialRampToValueAtTime(0.0001,t+0.06);o.connect(g);g.connect(actx.destination);o.start(t);o.stop(t+0.07)}catch(e){}}

/* ----- M6 a: Today's city's City in 3D (a map layer drawn by map-layers' loop) ----- */
function mlCity3d(e,r,env){var I=riseImg();if(!I||!I.ok)return;var o=r.o,now=performance.now()/1000,form=r.fx.form,dur=Math.max(0.01,+o.reveal_s||0),k=Math.min(1,(now-Math.max(RISE.t3d,ui.city.t0||0))/(form==="reduced"?0.6:dur));
  if(k<1)WORLD.busy=true;var pl=D.wall.plane,box={x0:0,y0:0,x1:pl.w,y1:pl.h};
  // Fun: each cell pops and every few columns tick softly (the full form only: Calm one slow rise, Reduce Motion a cross-fade)
  var pop=mlFun()&&form==="full";if(form==="reduced"||o.reveal==="fade")riseDraw(e.ctx,I,box,1,env.a*k);else{var nc=riseDraw(e.ctx,I,box,k,env.a,pop);if(pop&&k<1&&nc>=RISE.cols+RISE_RULES.tick_cols){RISE.cols=nc;riseTick()}}RISE.k=k;RISE.form=form;RISE.pop=pop;
  if(!RISE.said.city3d&&k>0.05){RISE.said.city3d=1;say(TXT("ml_city3d_line"),function(){},function(){})}}
/* the layer switched on: its rise starts now */
on("ml.layer",function(k,on){if(k==="city3d"&&on){RISE.t3d=performance.now()/1000;RISE.said.city3d=0;RISE.cols=0;RISE.ticks=0}if(k==="city3d"&&!on)riseHHide()});

/* ----- (80 → 100 % · The map, part 2) Expert's heights on tap: a tap on today's city in 3D names the building's height there ----- */
/* the height at a wall spot: the tap's spot in today's city (the eye's ray met with the ground), the nearest footprint with a height on
   record within near_m, a named place of the open map data within name_m -> {m, how ("h" | "l"), name, floors} or {none} */
function riseHeightAt(w){var g=wallToGeo(w.x,w.y),H=typeof GEO_HEIGHTS_LAB!=="undefined"?GEO_HEIGHTS_LAB.b:[];if(!g)return{none:true};var best=null,nm=null;
  H.forEach(function(b){var d=geoDistance(g,{lat:b[0],lon:b[1]});if(d<=RISE_RULES.near_m&&(!best||d<best.d))best={d:d,m:b[2],how:b[3]}});
  ((typeof GEO_OSM_LAB!=="undefined"&&GEO_OSM_LAB.places)||[]).forEach(function(q){if(!q.n)return;var d=geoDistance(g,{lat:q.at[0],lon:q.at[1]});if(d<=RISE_RULES.name_m&&(!nm||d<nm.d))nm={d:d,n:q.n}});
  return best?{m:Math.round(best.m),how:best.how,name:nm?nm.n:"",floors:best.how==="l"?Math.round(best.m/3.2):0}:{none:true}}
function riseHOn(){return audienceNow()==="expert"&&ui.view==="main"&&ui.stop==="closed"&&ui.city&&ui.city.on&&ui.city.shown&&!!ui.city.layers.city3d&&!ui.rally&&!G.on}
function riseHWords(h){if(h.none)return TXT("rise_h_none");var m=fmtNum(h.m);return h.name?fmt(TXT("rise_h_named"),h.name,m):fmt(TXT("rise_h_bld"),m)+(h.floors?" · "+fmt(TXT("rise_h_floors"),fmtNum(h.floors)):"")}
function riseHHide(){var el=ph.querySelector(".rise-h");if(el)el.remove();RISE.h=null}
function riseHShow(w,sx,sy){var h=riseHeightAt(w),el=ph.querySelector(".rise-h");if(!el){el=document.createElement("div");el.className="rise-h";el.setAttribute("role","status");ph.appendChild(el)}
  el.textContent=riseHWords(h);el.style.left=Math.max(12,Math.min(ph.offsetWidth-12,sx))+"px";el.style.top=Math.max(90,sy-14)+"px";RISE.h={w:w,h:h,words:el.textContent};emit("rise.height",h);
  clearTimeout(RISE.hT);RISE.hT=setTimeout(riseHHide,RISE_RULES.chip_s*1000)}
// on the document, before the phone's own capture listeners (a place's tap would take a tap anywhere near it first)
// (the wall's canvas is a layer under the phone's screen, so a tap is the phone's when it falls inside its frame)
function riseInPhone(e){var r=ph.getBoundingClientRect();return e.clientX>=r.left&&e.clientX<=r.right&&e.clientY>=r.top&&e.clientY<=r.bottom}
var RISE_DOWN=null;document.addEventListener("pointerdown",function(e){RISE_DOWN=riseHOn()&&riseInPhone(e)?{x:e.clientX,y:e.clientY}:null},true);
document.addEventListener("click",function(e){if(!riseHOn()||!RISE_DOWN||!riseInPhone(e)||e.target.closest&&e.target.closest("button,a,input,.ml-bar,.mn-bar,.gbtn-wrap,.gdock,.wstrip,.mainc .mn-top,.gw-dir,.gw-here,.gw-ring,.sw-cap"))return;if(Math.hypot(e.clientX-RISE_DOWN.x,e.clientY-RISE_DOWN.y)>8)return;
  var pr=ph.getBoundingClientRect(),q=pr.width/ph.offsetWidth,sx=(e.clientX-pr.left)/q,sy=(e.clientY-pr.top)/q,w=worldFromScreen(sx,sy);
  // a place's marker keeps its own tap (its On tap)
  if((D.wall.pois||[]).some(function(p){var s=worldToScreen(p.pos.x,p.pos.y);return Math.hypot(s.x-sx,s.y-sy)<22}))return;e.stopPropagation();e.preventDefault();feedback("tap");riseHShow(w,sx,sy)},true);
on("ml.closed",riseHHide);

/* ----- M7 and M5: the earthquake scene's acts (drawn after wall-acts' own patches) ----- */
function riseAct(s,key){return actOf(s.sc,key)}
/* act 4's wipe at the scene's time t: 0 the photo, 1 today's city (shows "city": the city at once; "both": the photo first) */
function riseWipe(s,t){var a=riseAct(s,"today"),pa=(s.plan.acts||[]).filter(function(x){return x.key==="today"})[0];if(!a||!pa||(a.shows||"photo")==="photo")return 0;if(a.shows==="city")return 1;
  var len=pa.t1-pa.t0,st=pa.t0+len*RISE_RULES.wipe_after;return Math.max(0,Math.min(1,(t-st)/Math.max(0.01,len*RISE_RULES.wipe_share)))}
/* a tag on the wall at the region's top left (the act's own words: the grid's reconstruction label, today's city) */
function riseTag(e,B,text,a){var x=e.ctx,u=1/e.sc,pt=wallLabelPt({label_pt:13});x.save();x.globalAlpha=a;x.font="700 "+(pt*u)+"px "+themeVar("--ts-font-body");x.textBaseline="top";x.lineJoin="round";x.lineWidth=3*u;
  x.strokeStyle=themeVar("--ts-text-halo");x.strokeText(text,B.x0+4*u,B.y0+4*u);x.fillStyle=themeVar("--ts-map-ink");x.fillText(text,B.x0+4*u,B.y0+4*u);x.restore()}
/* the grid: today's streets inside the region, drawn line by line to k (Reduce Motion: at once) */
function riseGrid(e,B,k){var ST=geoRebake().streets,x=e.ctx,u=1/e.sc,ink=themeVar("--ts-map-ink"),cas=themeVar("--ts-map-casing"),L0=[];
  ST.forEach(function(s){var run=s.pts.filter(function(q){return q[0]>=B.x0&&q[0]<=B.x1&&q[1]>=B.y0&&q[1]<=B.y1});if(run.length>1)L0.push(run)});
  L0.sort(function(a,b){return a[0][0]-b[0][0]});var n=L0.length;RISE.gridN=n;x.save();x.beginPath();x.rect(B.x0,B.y0,B.x1-B.x0,B.y1-B.y0);x.clip();x.lineCap="round";x.lineJoin="round";
  L0.forEach(function(run,i){var f=Math.max(0,Math.min(1,k*n-i));if(f<=0)return;var pts=wallSlice(run,0,run.length-1,f);if(pts.length<2)return;
    [[cas,4.6*u],[ink,2.4*u]].forEach(function(c){x.beginPath();x.moveTo(pts[0][0],pts[0][1]);pts.slice(1).forEach(function(q){x.lineTo(q[0],q[1])});x.strokeStyle=c[0];x.lineWidth=c[1];x.stroke()})});x.restore()}
on("world.drawUnder",function(e){var s=G.scene;if(!s||s.sc.kind||!s.plan||!s.plan.acts||s.phase==="offer"||s.sc.id!=="quake1755")return;var B=waBox(s),t=s.t,I=riseImg(),rd=motionOf("transition")!=="play";
  // act 3's part, the new grid (while the arcades rise and stand)
  var a3=riseAct(s,"rebuild"),k3=s.actK&&s.actK.rebuild!=null?s.actK.rebuild:0,k4=s.actK&&s.actK.today||0;
  if(a3&&a3.grid!==false&&a3.grid!=="false"&&s.phase!=="slider"&&k3>0&&k4<1){var gk=rd?1:Math.min(1,k3*1.4);riseGrid(e,B,gk);riseTag(e,B,TXT("ws_grid_label"),1-k4);RISE.grid=gk;
    if(!RISE.said.grid&&!s.saying){RISE.said.grid=1;s.actLine="ws_grid_line"}}
  // act 4's today's city: the wipe from the photo, left to right (the slider: the city when today shows)
  if(!I||!I.ok)return;var w=0;if(s.phase==="slider"){var a4=riseAct(s,"today");w=a4&&(a4.shows||"photo")!=="photo"&&s.actK&&s.actK.b==="today"?s.actK.k:0}else if(k4>0)w=riseWipe(s,t);if(s.plan.form!=="full"&&s.actK&&s.actK.still==="today")w=(riseAct(s,"today").shows||"photo")!=="photo"?1:0;
  RISE.wipe=w;if(w<=0)return;var cut=B.x0+(B.x1-B.x0)*w,x=e.ctx;x.save();x.beginPath();x.rect(B.x0,B.y0,cut-B.x0,B.y1-B.y0);x.clip();
  // the region's backing: the painting's own sky-light so the glaze reads, then the city
  x.fillStyle=themeVar("--ts-map-casing");x.globalAlpha=0.35;x.fillRect(B.x0,B.y0,B.x1-B.x0,B.y1-B.y0);x.globalAlpha=1;riseDraw(x,I,B,1,1);x.restore();
  if(w<1){x.save();x.strokeStyle=themeVar("--ts-map-ink");x.lineWidth=2.5/e.sc;x.beginPath();x.moveTo(cut,B.y0);x.lineTo(cut,B.y1);x.stroke();x.restore()}
  riseTag(e,B,TXT("ws_city_label"),Math.min(1,w*2));if(w>=1&&!RISE.said.city&&!s.saying){RISE.said.city=1;s.actLine="ws_city_line"}});
on("scene.end",function(){RISE.said.grid=0;RISE.said.city=0;RISE.wipe=0;RISE.grid=0});

/* ----- the voice registry ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["ml_city3d_line","Today's city · the city rises"],["ws_grid_line","Scene · the new grid"],["ws_city_line","Scene · today's city from the painter's eye"]].forEach(function(x){V.add("world/geo-rise",x[1]+who,V.tx(x[0]))})})});

/* ----- the Editor: 3.1 › On the wall › the scene's Acts: act 3's parts, act 4's Today shows ----- */
on("wsc.rows",function(h,sc,b){if(!sc.acts||sc.id!=="quake1755")return h;var i3=sc.acts.map(function(a){return a.key}).indexOf("rebuild"),i4=sc.acts.map(function(a){return a.key}).indexOf("today");
  return h+(i3>=0?row("Act "+(i3+1)+" · the new grid",pseg(b+".acts."+i3+".grid",["true","false"],["On","Off"]),"Its part ml_grid (Library › 5.2): today's streets inside the region drawn line by line over the painted city as the arcades rise, tagged “"+TXT("ws_grid_label")+"”. Reduce Motion: drawn at once. Off: the arcades alone."):"")+
    (i4>=0?row("Act "+(i4+1)+" · Today shows",pseg(b+".acts."+i4+".shows",["photo","city","both"],["The photo","Today's city","Both"]),"The photo (its record above); today's city from the painter's eye (the record h8_city3d, the massing through the wall's strip camera); both: the photo first, then a wipe across the region to today's city. The time slider after the scene shows the city at today."):"")});
