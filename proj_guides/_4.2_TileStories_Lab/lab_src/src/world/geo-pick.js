/* The Editor's georeference tools (round 80 → 100 % · The map, part 3, calls 178, 222, 223; study _4.10 §5.5; the rules: world/geo-plan.js
   geoSnap, geoWdProposals, geoPointProposals). Editor only (LAB ONLY in the phone's sense: never the visitor's):
   - Pick on the map: today's map of the section (the static map map_city_lab, the light one: the Editor's skin is never themed) with the pins (each place's spot today, each control point's map spot, the spot being picked); a click picks a spot
     (one Undo step), snapped to a building's corner or a street's line within GEO_PROPOSE.snap_px (Alt: free); Closer · Whole map. Used by
     3.1 › Georeference › a control point (its map spot), 3.3.1 › Today (Pick on the map) and 3.1 › Questions › a Where today question
     (its spots, + Add a spot: M16);
   - the nudge: the arrows move the spot in focus by a metre (Shift: 10 m) on the map, and the selected control point's wall mark by a unit
     (Shift: 10) on the Lab's wall; a burst of presses is one Undo step;
   - the proposals (3.1 › Georeference › Proposals): Wikidata's by name and the point proposer's, each Accept · Refuse in one click (a
     refused one is kept in D.wall.geo.refused, never proposed again), drawn on the Lab's wall while the foldout is open.
   Unity: GeoMapPicker (the Editor window's IMGUI field over the same map texture, Event.current for the click and the arrows), GeoSnap,
   WikidataProposer (live calls in the Editor window, the same two), PointProposer; one Undo.RecordObject a pick or a burst. */
/* the fixed rules: the closer view's zoom; a nudge's steps (m on the map, plane units on the wall); a burst ends after burst_ms quiet; a
   new spot takes the name of an open-data place within name_m */
var GP_RULES={zoom:2.5,nudge_m:[1,10],nudge_u:[1,10],burst_ms:700,name_m:60};
/* the Editor's state (runtime): the pickers opened by a button (Today, + Add a spot), the whole map or closer, the last snap's words, the
   selected control point on the wall, the nudge's burst */
ui.gp={open:{},whole:false,snap:{},sel:"",burst:null};
/* the map's record (Today's city's light map: its bbox and size) */
function gpRec(){return typeof mediaRec==="function"?mediaRec("media:map_city_lab"):null}

/* ----- a slot: what a picker edits ("cp|i": a control point's map spot; "today|i": a place's spot today; "spot|q|key": a Where today
   question's spot; "add|q": a new spot for that question) ----- */
function gpParts(slot){return String(slot||"").split("|")}
function gpGet(slot){var k=gpParts(slot),g=D.wall.geo;if(k[0]==="cp"){var c=g.points[+k[1]];return c?{lat:+c.at.lat,lon:+c.at.lon}:null}
  if(k[0]==="today"){var p=D.wall.pois[+k[1]];return p?placeTodaySpot(p):null}
  if(k[0]==="spot"){var q=D.wall.questions[+k[1]],s=q&&q.spots&&q.spots[k[2]];return s&&s.at?{lat:+s.at.lat,lon:+s.at.lon}:null}return null}
/* the spot a picker centres on when its slot has none: the place's painted spot, else the wall's middle on today's map */
function gpCentre(slot){var k=gpParts(slot),F=geoNow();if(k[0]==="today"){var p=D.wall.pois[+k[1]],ps=p&&placePaintedSpot(p,F);if(ps)return ps}var w=F&&F.cams?wallToGeo(D.wall.plane.w/2,D.wall.plane.h*0.6,F):null;return w?{lat:w.lat,lon:w.lon}:{lat:D.wall.geo.site.lat,lon:D.wall.geo.site.lon}}
/* the name a slot's spot goes by (its Undo step's words) */
function gpName(slot){var k=gpParts(slot);if(k[0]==="cp"){var c=D.wall.geo.points[+k[1]];return c?L(c.what):""}if(k[0]==="today"){var p=D.wall.pois[+k[1]];return p?L(p.name):""}
  var q=D.wall.questions[+k[1]],s=q&&q.spots&&q.spots[k[2]];return s?L(s.name):"a new spot"}
/* write a spot (the Editor's one write point for a pick or a nudge; the caller makes the Undo step): its source follows the snap */
function gpSet(slot,at,sn){var k=gpParts(slot),g=D.wall.geo,a={lat:Math.round(at.lat*1e5)/1e5,lon:Math.round(at.lon*1e5)/1e5};
  if(k[0]==="cp"){var c=g.points[+k[1]];if(!c)return;c.at.lat=a.lat;c.at.lon=a.lon;if(sn&&sn.kind)c.from=c.from&&/^osm:/.test(c.from)?c.from:"osm:"+(sn.kind==="corner"?"building":"street")}
  else if(k[0]==="today"){var p=D.wall.pois[+k[1]];if(!p)return;placeTodayMigrate();p.today.at=a;p.today.from="author"}
  else if(k[0]==="spot"){var q=D.wall.questions[+k[1]],s=q&&q.spots&&q.spots[k[2]];if(!s)return;s.at=a;s.from="author"}
  else if(k[0]==="add"){var q2=D.wall.questions[+k[1]];if(!q2)return;q2.spots=q2.spots||{};var n=1;while(q2.spots["s"+n])n++;var nm=gpNearName(a);
    q2.spots["s"+n]={name:nm?T(nm.name,nm.name):T("A new spot","Um sítio novo"),at:a,from:nm&&nm.id?nm.id:"author"};ui.gp.open[slot]=false;ui.op["wq:spots:"+q2.id]=true;ui.op["wqs:"+q2.id+":s"+n]=true}
  geoRebake()}
/* a new spot's name: the nearest named place of the open map data within name_m (a church, a lookout), else the nearest street */
function gpNearName(at){var src=typeof GEO_OSM_LAB!=="undefined"?GEO_OSM_LAB:null,best=null;if(!src)return null;(src.places||[]).forEach(function(q){if(!q.n)return;var m=geoDistance(at,{lat:q.at[0],lon:q.at[1]});if(m<=GP_RULES.name_m&&(!best||m<best.m))best={name:q.n,id:"osm:"+q.id,m:m}});
  if(best)return best;var sn=geoSnap(at,GP_RULES.name_m,src,[]);return sn.kind==="street"?{name:sn.name,id:"",m:sn.m}:null}

/* ----- the picker (drawn in place by the rows that edit a spot) ----- */
/* a spot on the map image, in % of its width and height */
function gpPct(f,at){var v=geoMapPx(f.bbox,f.w,f.h,at.lat,at.lon);return{x:v.x/f.w*100,y:v.y/f.h*100,inside:v.inside}}
function gpMapHtml(slot,label){var rec=gpRec();if(!rec||!rec.format)return note("No map of today's city for this wall (Library › All media: map_city_lab).");var f=rec.format,cur=gpGet(slot),c=cur||gpCentre(slot),
    z=ui.gp.whole?1:GP_RULES.zoom,cp=gpPct(f,c),ox=Math.max(100-100*z,Math.min(0,50-cp.x*z)),oy=Math.max(100-100*z,Math.min(0,50-cp.y*z)),k=gpParts(slot),sn=ui.gp.snap[slot];
  var pin=function(at,cls,t){var q=gpPct(f,at);return q.inside?'<i class="gp-pin '+cls+'" style="left:'+q.x.toFixed(2)+'%;top:'+q.y.toFixed(2)+'%" title="'+esc(t)+'"></i>':""};
  var pins=D.wall.pois.map(function(p){var a=placeTodaySpot(p);return a&&!(k[0]==="today"&&D.wall.pois[+k[1]]===p)?pin(a,"gp-pin--place",L(p.name)+" · today"):""}).join("")+
    (D.wall.geo.points||[]).map(function(p,i){return k[0]==="cp"&&+k[1]===i?"":pin(p.at,"gp-pin--cp"+(p.state==="off"?" is-off":""),L(p.what))}).join("")+
    // a Where today question's other spots (its bank)
    (k[0]==="spot"||k[0]==="add"?Object.keys((D.wall.questions[+k[1]]||{}).spots||{}).map(function(key){var sp=D.wall.questions[+k[1]].spots[key];return key===k[2]||!sp.at?"":pin(sp.at,"gp-pin--place",L(sp.name))}).join(""):"")+(cur?pin(cur,"gp-pin--cur",gpName(slot)):"");
  return'<div class="gp" data-gp="'+esc(slot)+'"><div class="gp-view" tabindex="0" role="application" data-gpview="'+esc(slot)+'" style="aspect-ratio:'+f.w+' / '+f.h+'" aria-label="'+esc((label||"Pick on the map")+": click a spot; the arrows nudge it (Shift: 10 m)")+'">'+
    '<div class="gp-in" style="width:'+(z*100)+'%;height:'+(z*100)+'%;left:'+ox.toFixed(2)+'%;top:'+oy.toFixed(2)+'%"><img alt="" draggable="false" src="'+mediaSrc("media:"+rec.id)+'">'+pins+'</div></div>'+
    '<div class="gp-bar"><span class="gp-words">'+esc(cur?(sn?sn+" · ":"")+cur.lat.toFixed(5)+", "+cur.lon.toFixed(5):k[0]==="add"?"Click where the new spot is":"No spot yet: click where it is")+'</span>'+
    '<button class="ubtn sm" type="button" data-gpwhole="1">'+(ui.gp.whole?"Closer":"Whole map")+'</button></div></div>'}
/* the picker's words after a pick: where it snapped */
function gpSnapWords(sn,alt){return alt?"free (Alt)":sn.kind==="corner"?"snapped to a building's corner":sn.kind==="street"?"snapped to "+(sn.name||"a street"):"no corner or street near: as clicked"}
/* keep the focus on a picker after the Editor redraws (the nudge goes on with the arrows) */
function gpRefocus(slot){var v=ed.querySelector('[data-gpview="'+(window.CSS&&CSS.escape?CSS.escape(slot):slot)+'"]');if(v)v.focus({preventScroll:true})}
/* a click on the map: the spot under it (the image's px back to lat / lon), snapped unless Alt, one Undo step */
ed.addEventListener("click",function(e){var w=e.target.closest&&e.target.closest("[data-gpwhole]");if(w){e.preventDefault();e.stopPropagation();ui.gp.whole=!ui.gp.whole;renderEditor();return}
  var v=e.target.closest&&e.target.closest("[data-gpview]");if(!v)return;e.preventDefault();e.stopPropagation();var slot=v.dataset.gpview,rec=gpRec(),inn=v.querySelector(".gp-in");if(!rec||!inn)return;
  var f=rec.format,b=f.bbox,r=inn.getBoundingClientRect(),fx=(e.clientX-r.left)/r.width,fy=(e.clientY-r.top)/r.height,at={lat:b[2]-fy*(b[2]-b[0]),lon:b[1]+fx*(b[3]-b[1])},
    mpp=geoDistance({lat:b[0],lon:b[1]},{lat:b[0],lon:b[3]})/r.width,sn=e.altKey?{at:at,kind:""}:geoSnap(at,GEO_PROPOSE.snap_px*mpp,typeof GEO_OSM_LAB!=="undefined"?GEO_OSM_LAB:null,geoCorners(typeof GEO_CORNERS_LAB!=="undefined"?GEO_CORNERS_LAB:null));
  // one Undo step: the Editor's own click step (editor/shell.js) holds D as it was before the click
  gpSet(slot,sn.at,sn);ui.gp.snap[slot]=gpSnapWords(sn,e.altKey);var k=gpParts(slot);if(k[0]==="add"){var q=D.wall.questions[+k[1]],keys=Object.keys(q.spots||{});slot="spot|"+k[1]+"|"+keys[keys.length-1];ui.gp.snap[slot]=gpSnapWords(sn,e.altKey)}
  emit("geo.picked",slot,sn);renderAll(true);worldKick();gpRefocus(slot)},true);

/* ----- the nudge: the arrows (Shift 10x) on a picker in focus, or on the selected control point's wall mark; a burst is one Undo step ----- */
function gpBurst(label){var B=ui.gp.burst;if(!B||B.label!==label){if(B)gpBurstEnd();B=ui.gp.burst={label:label,before:JSON.stringify(D)}}clearTimeout(B.t);B.t=setTimeout(gpBurstEnd,GP_RULES.burst_ms)}
function gpBurstEnd(){var B=ui.gp.burst;if(!B)return;clearTimeout(B.t);ui.gp.burst=null;undoSnap(B.before,B.label)}
var GP_KEYS={ArrowLeft:[-1,0],ArrowRight:[1,0],ArrowUp:[0,1],ArrowDown:[0,-1]};
document.addEventListener("keydown",function(e){var d=GP_KEYS[e.key];if(!d)return;var t=e.target,v=t&&t.closest&&t.closest("[data-gpview]");
  if(v){var slot=v.dataset.gpview,at=gpGet(slot);if(!at)return;e.preventDefault();e.stopPropagation();var m=GP_RULES.nudge_m[e.shiftKey?1:0],g=D.wall.geo,q=geoLocal(g,at.lat,at.lon),ll=geoLatLon(g,q[0]+d[0]*m,q[1]+d[1]*m);
    gpBurst("Nudge on the map: "+gpName(slot));gpSet(slot,ll,null);ui.gp.snap[slot]="nudged "+m+" m";emit("geo.nudged",slot);renderAll(true);worldKick();gpRefocus(slot);return}
  // the wall: the selected control point's mark (the Lab's wall shows the handles: Georeference open), never while typing
  if(!ui.gp.sel||!geoHandlesOn()||t&&/^(INPUT|TEXTAREA|SELECT)$/.test(t.tagName))return;var p=(D.wall.geo.points||[]).filter(function(c){return c.id===ui.gp.sel})[0];if(!p)return;e.preventDefault();e.stopPropagation();
  var u=GP_RULES.nudge_u[e.shiftKey?1:0];gpBurst("Nudge a control point: "+L(p.what));p.wall.x=Math.round((+p.wall.x+d[0]*u)*10)/10;p.wall.y=Math.round((+p.wall.y-d[1]*u)*10)/10;geoRebake();emit("geo.nudged","wall|"+p.id);renderAll(true);worldKick()},true);

/* ----- the proposals (3.1 › Georeference › Proposals) ----- */
/* now: Wikidata's by name and the point proposer's */
function gpProposals(){var g=D.wall.geo,F=geoNow();return{wd:geoWdProposals(g,D.wall.pois,typeof GEO_WIKIDATA_LAB!=="undefined"?GEO_WIKIDATA_LAB:null,function(p){return placePaintedSpot(p,F)},F),pp:geoPointProposals(g,F,D.wall.plane)}}
/* the words of a point proposer's proposal */
function gpPpName(pr){return pr.kind==="end"?(pr.f===0?T("The river at the painting's west end","O rio na ponta oeste da pintura"):T("The river at the painting's east end","O rio na ponta leste da pintura")):T("The river's edge, "+Math.round(pr.f*100)+" % along","A margem do rio, a "+Math.round(pr.f*100)+" %")}
function gpPropsHtml(){var P=gpProposals(),n=P.wd.length+P.pp.length,F=geoNow();
  return fo("geo:props",'Proposals <span class="sub">· '+n+' to accept or refuse: Wikidata by name, the painting\'s ends and its river</span>',null,function(){
    var btn=function(id,a){return'<button class="ubtn sm" type="button" data-gpprop="'+esc(id)+'|accept">Accept</button><button class="ubtn sm" type="button" data-gpprop="'+esc(id)+'|refuse">Refuse</button>'};
    return note("Half-automatic registration: each proposal is one click, Accept or Refuse (a refused one never comes back). While this foldout is open the painting's proposals stand on the Lab's wall as dashed rings.")+
      (P.wd.length?P.wd.map(function(pr){var c=pr.point?(D.wall.geo.points||[]).filter(function(x){return x.id===pr.point})[0]:null,p=pr.place?placeById(pr.place):null;
        return row(pr.kind==="new"?"New point":"Link",'<span class="sub">'+esc(pr.label)+' · Wikidata '+esc(pr.q)+' · '+pr.at.lat.toFixed(5)+', '+pr.at.lon.toFixed(5)+(pr.kind==="new"?" · "+esc(L(p.name))+"'s marker on the wall":" · "+pr.m+" m from "+esc(L(c.what))+"'s map spot")+'</span> '+btn(pr.id),
          pr.kind==="new"?"Wikidata's item of this place's name today, near its painted spot: Accept makes it a control point (its coordinates and label; its wall mark the place's marker, to drag onto the painted spot), confirmed.":
          "Wikidata's item of this point's name, near its map spot: Accept links the point to it (its id; the point keeps its map spot, from the buildings' footprints, more precise than Wikidata's coordinates).")}).join(""):rowRo("Wikidata","nothing to propose: every place and point with a name near the section is linked or refused","Wikidata (CC0), asked by each place's name today and each point's name; an item counts only within "+GEO_PROPOSE.wd_km+" km. The Lab's answers were asked once (world/geo-wikidata-lab.js); Unity's Editor asks live."))+
      (P.pp.length?P.pp.map(function(pr){return row(pr.kind==="end"?"The painting's end":"The river line",'<span class="sub">'+esc(L(gpPpName(pr)))+' · on the wall '+Math.round(pr.wall.x)+', '+Math.round(pr.wall.y)+' · today\'s shore '+pr.at.lat.toFixed(5)+', '+pr.at.lon.toFixed(5)+'</span> '+btn(pr.id),
          "The point proposer: the painting's ends and its river line every quarter, each paired with today's shore at the same place along the river. Drag its mark onto the painted water's edge (or nudge it), then Accept (a softer weight, "+GEO_PROPOSE.weight_river+"); where the shore moved since (landfill), Refuse.")}).join(""):rowRo("The painting's ends and river",F&&F.cams?"nothing to propose: each end and quarter has a mark":"not fitted yet","The point proposer needs a first fit (at least "+GEO_RULES.min_points+" confirmed points)."))},3)}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-gpprop]");if(!b)return;e.preventDefault();e.stopPropagation();var q=b.dataset.gpprop.split("|"),id=q.slice(0,-1).join("|"),act=q[q.length-1],g=D.wall.geo,P=gpProposals(),
    pr=P.wd.concat(P.pp).filter(function(x){return x.id===id})[0];if(!pr)return;g.refused=g.refused||[];
  if(act==="refuse")g.refused.push(id);
  else if(pr.kind==="link"){var c=g.points.filter(function(x){return x.id===pr.point})[0];if(c)c.wikidata=pr.q}
  else if(pr.kind==="new"){var p=placeById(pr.place),sd=geoSD(g,pr.at.lat,pr.at.lon);g.points.push({id:"cp_wd_"+pr.q.toLowerCase(),what:T(pr.label,pr.label),wall:{x:pr.wall.x,y:pr.wall.y},at:{lat:pr.at.lat,lon:pr.at.lon,z_m:Math.round(geoTerrain(g,sd.d))},from:"wikidata:"+pr.q,wikidata:pr.q,state:"confirmed",weight:1})}
  else{var nm=gpPpName(pr);g.points.push({id:"cp_pp_"+String(pr.f).replace(".","_"),what:nm,wall:{x:pr.wall.x,y:pr.wall.y},at:{lat:pr.at.lat,lon:pr.at.lon,z_m:2},from:"osm:coastline",wikidata:"",state:"confirmed",weight:GEO_PROPOSE.weight_river})}
  // one Undo step: the Editor's own click step
  geoRebake();emit("geo.proposal",id,act);renderAll(true);worldKick()},true);
/* the painting's proposals on the Lab's wall while the foldout is open (Lab only: the Editor's tool): dashed rings and their words */
on("world.drawOver",function(e){if(!geoHandlesOn()||!ui.op["geo:props"])return;var x=e.ctx,u=1/e.sc,ink=themeVar("--ts-on-scrim"),dk=themeVar("--ts-text-halo"),P=gpProposals();x.save();
  P.pp.concat(P.wd.filter(function(p){return p.wall})).forEach(function(pr){var w=pr.wall,r=9*u;x.lineWidth=2.5*u;x.strokeStyle=dk;x.beginPath();x.arc(w.x,w.y,r,0,Math.PI*2);x.stroke();x.setLineDash([3*u,2.5*u]);x.lineWidth=1.6*u;x.strokeStyle=ink;x.beginPath();x.arc(w.x,w.y,r,0,Math.PI*2);x.stroke();x.setLineDash([])});x.restore()});

/* ----- the Where today question's spots (3.1 › Questions, world/wall-questions.js draws it): each spot in place, + Add a spot (M16) ----- */
function gpSpotsHtml(q,qi){var keys=Object.keys(q.spots||{}),add="add|"+qi;
  return fo("wq:spots:"+q.id,'Its spots <span class="sub">· '+keys.length+' of today\'s city, each picked on the map</span> <button class="ubtn sm" type="button" data-gpadd="'+qi+'">+ Add a spot</button>',null,function(){
    return(ui.gp.open[add]?row("A new spot",gpMapHtml(add,"Add a spot"),"Click where it is today on the map: it is added to the bank, named after the nearest named place of the open map data (rename it below), its box on the wall where the georeference puts it."):"")+
      keys.map(function(k){var s=q.spots[k],sl="spot|"+qi+"|"+k;return fo("wqs:"+q.id+":"+k,esc(L(s.name))+' <span class="sub">· '+esc(s.from||"author")+'</span>',null,function(){
        return row("Its name",kWords(s.name,function(){return'data-wqspot="'+qi+'|'+esc(k)+'"'},{kind:"optional"}),"What it is called, in every language, with its own article (the guide names it in the question and the answer).")+
          row("Where it is today",gpMapHtml(sl,L(s.name)),"Click its spot on today's map (snapped to a building's corner or a street; Alt: free); the arrows nudge it (Shift: 10 m). One Undo step a pick.")},4)}).join("")},3)}
ed.addEventListener("click",function(e){var b=e.target.closest&&e.target.closest("[data-gpadd]");if(!b)return;e.preventDefault();e.stopPropagation();var q=D.wall.questions[+b.dataset.gpadd];if(!q)return;var k="add|"+b.dataset.gpadd;
  ui.gp.open[k]=!ui.gp.open[k];ui.op["wq:spots:"+q.id]=true;renderEditor();if(ui.gp.open[k])gpRefocus(k)},true);
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-wqspot]");if(!t)return;var k=t.dataset.wqspot.split("|"),q=D.wall.questions[+k[0]],s=q&&q.spots&&q.spots[k[1]];if(!s)return;s.name=s.name||T("","");kWordSet(s.name,kWordsLang(),t.value)},true);
