/* Safe standing spots (decision pass, step 1; Places › 3.1 The wall › Tracking › Safe standing spots).
   The spots in front of the wall where a visitor stands safely and sees the painting well, one home for them all:
   - A spot: on the floor plan in front of the wall (x along the wall, in the wall's units; backM, metres out from it), its name in every
     language (what the guide says: "by the bench") and its reach on the painting (x0..x1, the span seen well from it: the author's, filled
     from the phone camera's field of view when the spot is added, then edited, since a pillar, a bench or the light decide too).
   - The wall's Too close (m): nearer than it, the phone shows A step back.
   - Where to stand: as a tour starts on the wall (world/world-tour.js's wt.started, a route's next stop too) the guide's pill names the
     spot whose reach holds the told place ("Stand by the bench, about 3 m back: the whole place fits"), once a spot a visit
     (sgMem().ssNamed); the tour goes on under it; it closes after SS_RULES.hold_s or on a tap.
   - A step back: on the wall with the camera, nearer than Too close (the Lab: the standing distance, Places › 3.1 › The leash, over the
     camera's zoom; Unity: the tracked pose's distance to the wall's plane), the pill "A step back" shows until the visitor is
     SS_RULES.gap_m past Too close again (no flicker); never while the show's good-spot guide shows (it has its own step back). It appears
     without a slide (Reduce Motion alike). A fixed rule: it shows whatever the visitor's settings (safety and the tiles' care).
   - The Lab's three spots are stand-ins of the museum's room (stand: true); the real wall's come from the floor plan of the tracking
     spike (the Immersal map's floor).
   Fixed rules: SS_RULES. Words: ss_stand_title, ss_stand, ss_back_title, ss_back (Fun's in the row, Expert's own in TXAUD).
   Unity (PROPOSED): StandingSpot on WallConfigData.standingSpots (id, name, floor x and back, reach), StandingSpotRule (the spot for a
   place; too close from the tracked pose against the wall's plane), StandHereHint and StepBackHint (UI Toolkit pills under the top bar);
   the spots placed with the Scene view's handles on the floor plan from the tracking spike. */
D.wall.spots=[{id:"sp_door",name:T("The doorway","A porta"),x:95,backM:2.6,reach:{x0:0,x1:215},stand:true},
  {id:"sp_bench",name:T("The bench","O banco"),x:320,backM:3,reach:{x0:215,x1:430},stand:true},
  {id:"sp_window",name:T("The window","A janela"),x:545,backM:2.6,reach:{x0:430,x1:640},stand:true}];
D.wall.tooCloseM=1;
/* the fixed rules: the phone camera's field of view across the wall (degrees: a new spot's reach), how long the stand pill shows (s), the
   step back's way out past Too close (m), the From the wall slider's ends (m), the floor plan's depth (m) */
var SS_RULES={fov_deg:60,hold_s:6,gap_m:0.2,back_min:0.5,back_max:8,plan_m:5};
ui.ss={stand:null,back:false,shown:""};

/* ----- the rules (pure) ----- */
function ssList(){return D.wall.spots||[]}
function ssById(id){return ssList().filter(function(s){return s.id===id})[0]||null}
/* the wall's units in a metre (the Lab's painting at its measured scale, or the 22 m panel's) */
function ssUnitsPerM(){var w=rtWall();return D.wall.plane.w/Math.max(0.01,w.lengthM)}
/* the reach seen from x, backM metres out: the camera's field of view across the wall, inside the wall */
function ssReachOf(x,backM){var h=Math.tan(SS_RULES.fov_deg*Math.PI/360)*Math.max(0,+backM||0)*ssUnitsPerM(),W=D.wall.plane.w;
  return{x0:Math.max(0,Math.round(x-h)),x1:Math.min(Math.round(W),Math.round(x+h))}}
/* the spot for a place at x: the nearest of the spots whose reach holds it, else the nearest spot (null with none) */
function ssSpotFor(spots,x){var inR=(spots||[]).filter(function(s){var r=s.reach||{};return x>=+r.x0&&x<=+r.x1}),pool=inR.length?inR:(spots||[]),best=null;
  pool.forEach(function(s){if(!best||Math.abs(s.x-x)<Math.abs(best.x-x))best=s});return best}
/* too close: under minM; once too close, only gap_m past it is far enough again */
function ssTooClose(d,minM,was){return was?d<+minM+SS_RULES.gap_m:d<+minM}
/* the places no spot reaches (a passive signal in the Editor) */
function ssUnreached(spots,places){return(places||[]).filter(function(p){return!(spots||[]).some(function(s){var r=s.reach||{};return p.pos.x>=+r.x0&&p.pos.x<=+r.x1})})}
/* a new spot: the middle of the widest stretch of the wall no spot reaches (else the middle), at the standing distance */
function ssNewSpot(spots,W,backM){var cut=[[0,W]];(spots||[]).forEach(function(s){var r=s.reach||{},out=[];cut.forEach(function(g){if(+r.x1<=g[0]||+r.x0>=g[1]){out.push(g);return}
    if(+r.x0>g[0])out.push([g[0],+r.x0]);if(+r.x1<g[1])out.push([+r.x1,g[1]])});cut=out});
  var g=cut.sort(function(a,b){return(b[1]-b[0])-(a[1]-a[0])})[0],x=Math.round(g&&g[1]-g[0]>1?(g[0]+g[1])/2:W/2),n=1;while((spots||[]).some(function(s){return s.id==="sp_"+n}))n++;
  return{id:"sp_"+n,name:T("A new spot","Um novo sítio"),x:x,backM:Math.round((+backM||2.6)*10)/10,reach:ssReachOf(x,backM)}}

/* ----- the visitor: where to stand, a step back ----- */
/* how far the phone is from the wall now (m). The Lab: the standing distance over the camera's zoom (zoom 1 stands there; a locked zoom
   stands there too); Unity: the tracked pose against the wall's plane */
function ssDistNow(){var s=+D.wall.standM||2.6;if(firstAnswer("cam.zoomLock")!=null)return s;return s/Math.max(0.1,+ui.camZoom||1)}
function ssOnWall(){return worldOn()&&cameraOn()&&ui.stop==="closed"&&!camAway()}
/* the spot's metres along the wall and out from it, in the visitor's words */
function ssMetres(m){return fmtNum(Math.round(m*10)/10)}
function ssStandLine(s){return nameIn(TXT("ss_stand"),"{0}",L(s.name)).split("{1}").join(ssMetres(s.backM))}
function ssStandShow(s,placeId,why){ui.ss.stand={id:s.id,place:placeId||"",t0:performance.now(),why:why||""};emit("ss.stand",s.id,placeId||"",why||"");ssTick()}
on("wt.started",function(placeId){var p=placeById(placeId),s=p&&ssSpotFor(ssList(),p.pos.x);if(!s)return;var M=sgMem();M.ssNamed=M.ssNamed||[];
  if(M.ssNamed.indexOf(s.id)>=0)return;M.ssNamed.push(s.id);ssStandShow(s,placeId,"a tour's start")});
/* the pill (one at a time: A step back first), under the phone's top band */
function ssPillHtml(){if(ui.ss.back)return{k:"back",h:'<span class="ss-ico">'+uiIcon("down")+'</span><span class="ss-w"><b>'+esc(TXT("ss_back_title"))+'</b><span>'+esc(TXT("ss_back"))+'</span></span>'};
  var st=ui.ss.stand,s=st&&ssById(st.id);if(!s)return null;
  return{k:"stand",h:'<span class="ss-ico">'+uiIcon("pin")+'</span><span class="ss-w"><b>'+esc(TXT("ss_stand_title"))+'</b><span>'+esc(ssStandLine(s))+'</span></span>'}}
function ssTick(){var st=ui.ss.stand;if(st&&performance.now()-st.t0>SS_RULES.hold_s*1000)ui.ss.stand=null;
  var on=ssOnWall(),spotting=!!(G.scene&&G.scene.hold==="spot"),was=ui.ss.back;ui.ss.back=on&&!spotting&&ssTooClose(ssDistNow(),D.wall.tooCloseM,was);
  if(ui.ss.back&&!was)emit("ss.back",Math.round(ssDistNow()*100)/100);
  var el=ph.querySelector(".ss-pill"),pill=on?ssPillHtml():null;if(!pill){if(el)el.remove();ui.ss.shown="";return}
  if(!el){el=document.createElement("div");el.className="ss-pill";el.setAttribute("role","status");ph.appendChild(el)}
  if(el._h!==pill.h){el.innerHTML=pill.h;el._h=pill.h}el.dataset.ss=pill.k;ui.ss.shown=pill.k;el.style.top=(worldBand().y0+8)+"px"}
setInterval(ssTick,200);
/* a tap on the stand pill closes it (A step back stays while the phone is too close) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest(".ss-pill");if(!t||t.dataset.ss!=="stand")return;e.stopPropagation();ui.ss.stand=null;ssTick()},true);

/* ----- the Editor: Places › 3.1 The wall › Tracking › Safe standing spots (the floor plan, then each spot in place) ----- */
/* the floor plan from above: the wall along the top, the places on it, Too close as a band, each spot with its reach (the open one lit) */
function ssPlanHtml(cur){var W=D.wall.plane.w,H=140,y0=12,k=(H-y0-14)/SS_RULES.plan_m,y=function(m){return y0+Math.min(SS_RULES.plan_m,m)*k},
    /* not an icon (the floor plan, data-driven): drawn here, Unity Painter2D */
    sty=function(v){return'style="'+v+'"'},h='<svg class="ss-plan" viewBox="-12 0 '+(W+24)+' '+H+'" '+sty("display:block;width:100%;height:auto;background:var(--u-field);border:1px solid var(--u-edge);border-radius:4px")+' role="img" aria-label="The floor plan in front of the wall, from above">';
  h+='<rect x="0" y="'+y0+'" width="'+W+'" height="'+(y(+D.wall.tooCloseM||0)-y0).toFixed(1)+'" '+sty("fill:var(--u-warn);fill-opacity:0.14")+'/>';
  ssList().forEach(function(s){var r=s.reach||{},on=cur&&cur.id===s.id;h+='<polygon points="'+(+r.x0)+','+y0+' '+(+r.x1)+','+y0+' '+s.x+','+y(s.backM).toFixed(1)+'" '+sty("fill:var(--u-sel);fill-opacity:"+(on?0.34:0.14)+";stroke:var(--u-sel);stroke-opacity:0.5")+'/>'});
  h+='<line x1="0" y1="'+y0+'" x2="'+W+'" y2="'+y0+'" '+sty("stroke:var(--u-text);stroke-width:4")+'/>';
  D.wall.pois.forEach(function(p){h+='<circle cx="'+p.pos.x+'" cy="'+y0+'" r="4" '+sty("fill:var(--u-dim);stroke:var(--u-dark);stroke-width:1.5")+'/>'});
  ssList().forEach(function(s,i){var on=cur&&cur.id===s.id;h+='<circle cx="'+s.x+'" cy="'+y(s.backM).toFixed(1)+'" r="'+(on?11:9)+'" '+sty("fill:var("+(on?"--u-sel":"--u-warn")+");stroke:var(--u-dark);stroke-width:2")+'/>'+
    '<text x="'+s.x+'" y="'+(y(s.backM)+4).toFixed(1)+'" text-anchor="middle" font-size="12" font-weight="700" '+sty("fill:var(--u-dark)")+'>'+(i+1)+'</text>'});
  return h+'</svg>'}
function ssCur(){var id=Object.keys(ui.op).filter(function(k){return k.indexOf("ss:")===0&&ui.op[k]})[0];return id?ssById(id.slice(3)):null}
/* its words' owner by name (Languages & Terms, the scope bar's empty list) */
COMP["wall:spots"]=["Places","The wall · Safe standing spots"];
edPart("wall:spots",function(){var Ls=ssList(),W=Math.round(D.wall.plane.w),miss=ssUnreached(Ls,D.wall.pois.filter(function(p){return p.card&&!p.soon}));
  return fo("wall:spots",'Safe standing spots <span class="sub">· '+Ls.length+(Ls.length===1?" spot":" spots")+' · where a visitor stands, on the floor plan in front of the wall</span>',null,function(){
    return note("Where a visitor stands safely and sees the painting well. At a tour's start on the wall the guide names the spot whose reach holds the place (once a spot a visit); nearer than Too close the phone says A step back. The Lab's three are stand-ins of the museum's room: the real wall's come from the floor plan of the tracking spike (Unity: StandingSpot on the Immersal map's floor, placed with the Scene view's handles).")+
      '<div class="ss-planwrap" data-ssplan="1">'+ssPlanHtml(ssCur())+'</div>'+note("The floor plan from above: the wall along the top, its places on it; each spot numbered, its reach a wedge to the wall; Too close the band by the wall ("+ssMetres(+D.wall.tooCloseM||0)+" m); "+SS_RULES.plan_m+" m deep.")+
      rowRo("Every place reached",miss.length?"not reached: "+miss.map(function(p){return L(p.name)}).join(", "):"yes: each place with a card is in a spot's reach","A passive check: a place no spot reaches gets no Stand here at its tour (the nearest spot is named instead).")+
      row("Too close",pslider("D.wall.tooCloseM",0.3,2,0.1),"Nearer than this (m), the phone shows A step back until the visitor is "+SS_RULES.gap_m+" m past it again (safety, and the tiles' care). A fixed rule: it shows for every visitor.")+
      Ls.map(function(s,i){var b="D.wall.spots."+i,r=s.reach||{},inR=D.wall.pois.filter(function(p){return p.pos.x>=+r.x0&&p.pos.x<=+r.x1});
        return fo("ss:"+s.id,fmtNum(i+1)+" · "+esc(L(s.name))+' <span class="sub">· '+ssMetres(routeMetres({x:s.x},rtWall()))+" m along, "+ssMetres(+s.backM)+" m back · reaches "+inR.length+(inR.length===1?" place":" places")+(s.stand?" · a stand-in":"")+'</span>',null,function(){
          return row("Its name",kWords(s.name,function(l){return'data-path="'+b+'.name.'+l+'" aria-label="'+esc("The spot's name ("+langNameEn(l)+")")+'"'}),"What the guide says (“Stand by the bench…”), in each language: something a visitor can see in the room.")+
            row("Along the wall",pslider(b+".x",0,W,1),"Where it is along the wall (the wall's units, "+W+" wide: about "+ssMetres(routeMetres({x:s.x},rtWall()))+" m from the left end).")+
            row("From the wall",pslider(b+".backM",SS_RULES.back_min,SS_RULES.back_max,0.1),"How far out from the wall (m): clear of the barrier, room to step back.")+
            row("Its reach · from",pslider(b+".reach.x0",0,W,1),"The left end of what is seen well from here, on the painting (the wall's units). A new spot's comes from the phone's field of view ("+SS_RULES.fov_deg+"°); a pillar or the light may shorten it.")+
            row("Its reach · to",pslider(b+".reach.x1",0,W,1),"The right end of what is seen well from here.")+
            rowRo("Places in its reach",inR.map(function(p){return L(p.name)}).join(" · ")||"none","Derived: a tour of one of these places names this spot.")+
            row("",'<button class="ubtn sm" type="button" data-sstry="'+esc(s.id)+'">Show it on the phone</button> <button class="ubtn sm" type="button" data-ssdel="'+i+'">Remove this spot</button>')},4)}).join("")+
      row("",'<button class="ubtn sm" type="button" data-ssadd="1">+ Add a spot</button>',"A new spot in the widest stretch no spot reaches, at the standing distance (Places › 3.1 › The leash); one Undo step.")},3)});
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-ssadd],[data-ssdel],[data-sstry]");if(!t)return;e.preventDefault();e.stopPropagation();
  if(t.dataset.sstry){ssDemo(t.dataset.sstry);return}
  if(t.dataset.ssadd){var n=ssNewSpot(ssList(),D.wall.plane.w,D.wall.standM);D.wall.spots=ssList();D.wall.spots.push(n);Object.keys(ui.op).forEach(function(k){if(k.indexOf("ss:")===0)ui.op[k]=false});ui.op["ss:"+n.id]=true;renderAll(true);return}
  var i=+t.dataset.ssdel;if(ssList()[i]){D.wall.spots.splice(i,1);renderAll(true)}},true);
/* the demo: the Lisbon wall, the camera on the spot's reach, its Stand here pill (or, for Too close, the camera stepped in past it) */
function ssDemo(id,close){if(G.on)stopTour();if(LAB.wall!=="lisbon")setWall("lisbon");if(ui.view!=="main"||ui.stop!=="closed"){goScreen("main",{stop:"closed"});renderPhone(false)}
  if(close){ui.ss.stand=null;ui.camZoom=camZoomClamp((+D.wall.standM||2.6)/Math.max(0.2,(+D.wall.tooCloseM||1)*0.8));camPaint();camLayer();ssTick();return}
  var s=ssById(id)||ssList()[0];if(!s)return;mainLookAt(s.x/D.wall.plane.w,0.5);var p=D.wall.pois.filter(function(q){var r=s.reach||{};return q.card&&q.pos.x>=+r.x0&&q.pos.x<=+r.x1})[0];ssStandShow(s,p?p.id:"","the Editor's demo")}
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.spots\\.|D\\.wall\\.tooCloseM$|"));
rowDemos(function(key){var m=/^D\.wall\.spots\.(\d+)\./.exec(key);if(m)return{wall:true,wait:300,act:function(){var s=ssList()[+m[1]];ssDemo(s&&s.id)},ring:".ss-pill"};
  if(key==="D.wall.tooCloseM")return{wall:true,wait:300,act:function(){ssDemo(null,true)},ring:".ss-pill"}});
/* the one unprompted manager's record(s) of this module (services/unprompted.js, round L2e) */
unpromptedDef("spot.back",{cls:"safety",priority:50,pace:"state",name:"A step back (too close to the wall)",node:"3.1.3",unity:"StandingSpotRule"});
unpromptedDef("spot.stand",{cls:"notice",priority:10,pace:"own",name:"Stand by the bench (once a spot a visit)",node:"3.1.3",unity:"StandingSpotRule"});
