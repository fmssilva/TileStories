/* The wall in the world, in the Editor and on the Lab's wall (round B2, calls 178, 184; study _4.10 §5.1, §5.3, §5.5; the rules:
   world/geo-plan.js):
   - Places › 3.1 The wall › Tracking › Georeference (part wall:geo), in place: the record beside the Immersal map (its id; "derived when
     the Immersal map is geo-aligned", a passive line), the wall's site and facing (Verified On or Off), the fit shown and never hidden
     ("Median 31 m · 90 % under 48 m · worst: …"), the control points as an accordion (each its error in metres and in tiles, Confirm · Off,
     its two marks, ▶), the bake (automatic: a new fit bakes the map layers again in the same Undo step);
   - the handles: while Georeference is open, the control points stand on the Lab's wall; a drag moves one (the fit follows, the worst
     point named), one Undo step at its release; the one pressed last is selected (its ring thicker) and the arrows nudge it (world/geo-pick.js);
     Unity: the Editor window's handles in the Scene view (Handles.FreeMoveHandle on the wall);
   - (80 → 100 % · The map, part 3) each control point's map spot picked on today's map (world/geo-pick.js gpMapHtml), the proposals
     (Wikidata's by name, the painting's ends and river: Accept · Refuse) and the strip camera's sections, passive;
   - Places › the place › 3.3.1 › What it is › Today › Where it stands today: its spot (and where it came from), the proposal from the open
     map data (Confirm), Pick on the wall (the next tap on the wall is where it stands today, through wallToGeo), Same as painted; its name
     today in every language;
   - 3.3.2 › Its painted spot (part pl:geo): where the painting puts it on today's map, read only, and its drift from where it stands today.
   Unity: the WallGeoreference inspector (its points as a ReorderableList, the fit line a HelpBox), TodaySpot on the POI's Identity. */
COMP["wall:geo"]=["Places","The wall · Georeference"];
/* a control point's name in the scope bar's language, by its id */
function geoPtName(id){var p=(D.wall.geo.points||[]).filter(function(q){return q.id===id})[0];return p?L(p.what):id}
/* are the handles on: Georeference open in the Editor, the Lab's wall on the phone */
function geoHandlesOn(){return ui.tab==="places"&&!!ui.op["wall:geo"]&&worldOn()}

/* ----- Editor: Places › 3.1 › Tracking › Georeference ----- */
edPart("wall:geo",function(){var g=D.wall.geo,F=geoNow(),B=geoRebake(),fitW=geoWords(F,geoPtName);return fo("wall:geo",'Georeference <span class="sub">· the wall in the world: its site, its control points and the fit</span>',null,function(){
  return rowRo("Immersal map",(g.map_id||"none in the Lab")+" · "+(g.aligned?"geo-aligned: the site comes from it":"derived when the Immersal map is geo-aligned; until then, the site and the points below"),
      "Immersal gives the phone's pose in the wall's frame; this record ties that frame to the world (the site, the facing) and the painting to geography (the painter's eye: the control points and the fit). One record per wall, beside its map. Unity: WallGeoreference.")+
    (g.demo?rowRo("Demo","The Lab's section: the riverfront round the Igreja de São Paulo, Santos to the Corpo Santo; its points are on real features of that section, marked demo","Call 178 c: the Lab's geography is a demo until the real wall's content. The streets and the shore line up for real (OpenStreetMap), so the design can be judged."):"")+
    row("The site",'<span class="tm-when">'+kField('data-geosite="lat" value="'+esc(String(g.site.lat))+'" aria-label="The site: latitude"')+" "+kField('data-geosite="lon" value="'+esc(String(g.site.lon))+'" aria-label="The site: longitude"')+'</span>',
      "Where the wall stands (the museum): distances and, later, \"you are here\" and the arrow come from it, never from the phone's location. "+L(g.site.name)+".")+
    row("Facing",pslider("D.wall.geo.site.facing_deg",0,359,1),"The compass direction a visitor looks in when facing the tiles (degrees). The arrow to a place (This way, and how far) turns by the place's bearing from the site minus this. Until it is verified on site no arrow shows.")+
    row("Facing verified",pseg("D.wall.geo.site.verified",["true","false"],["On","Off"]),"Set On once the facing is checked at the wall (a compass on site). Off: the places' distances still show, never the arrow (a wrong value never shows).")+
    row("All of Lisbon around you",pseg("D.wall.geo.ring",["on","off"],["On","Off"]),"With Today's city on the wall, the wall's main places at the screen's edge, each where its arrow points (through the museum's walls). Only once Facing verified is On; never at Calm nor at text L.")+
    rowRo("You are here",(function(){var SP=typeof geoSitePlace==="function"?geoSitePlace(F):null;return!SP?"not fitted":SP.inside?"on the painting at "+Math.round(SP.x)+", "+Math.round(SP.y):"past the wall's "+SP.end+" end, "+fmtNum(Math.round(SP.past_m/100)/10)+" km"})(),
      "Passive (round 80 % · The map, M9): where the site lies from the painting, read by You are here (on the wall with Today's city, on the strip, on Today's city screen). Never the phone's location.")+
    rowRo("The way to the places",(g.site.verified===true||g.site.verified==="true")?"the arrow and the distance show on a tapped place":"Facing not verified: directions hidden (the distance alone shows)",
      "Passive (M10): a place tapped on the wall shows its direction badge; the arrow only once the facing is verified.")+
    rowRo("The fit",fitW,"Passive: how far each confirmed point is from where the painter's eye puts it (metres on the ground). The median and the worst are the honesty line Expert hears (\"drawn to about "+(geoHonestM(F)||"?")+" m\"). A fold names the two points that disagree.")+
    rowRo("The sections",geoSectionsWords(F),"Passive (the strip camera, _4.10 §5.1): each section of the wall its own scale along the river (one straight stretch a section, joined at their ends: the 22 m panel's scale changes from stretch to stretch) and its own eye, blended between the sections' middles so the eye glides. Data D.wall.geo.camera.sections; the Lab's photo is one section.")+
    (typeof oldRowsHtml==="function"?oldRowsHtml():"")+
    rowRo("On the wall","While this foldout is open, the points stand on the Lab's wall: drag one and the fit follows (one Undo step); the one pressed last is selected and the arrows nudge it (Shift: 10 units)","Each point is a ring where it is marked and a dot where the fit puts it; the worst is named; the selected one's ring is thicker.")+
    fo("geo:points",'Control points <span class="sub">· '+(g.points||[]).length+' points, '+(g.points||[]).filter(function(p){return p.state==="confirmed"}).length+' confirmed</span>',null,function(){
      return(g.points||[]).filter(function(p){return p.state!=="proposed"}).map(function(p){var i=g.points.indexOf(p),b="D.wall.geo.points."+i,e=F.points&&F.points[p.id],worst=F.worst&&F.worst.id===p.id;
        return fo("gp:"+p.id,'<b>'+esc(L(p.what))+'</b> <span class="sub">· '+(e?e.m+" m · "+geoTiles(e.tiles):p.state==="off"?"off":"not fitted")+(worst?" · the worst":"")+(p.state==="off"?"":" · confirmed")+(p.demo?" · demo":"")+'</span> <button class="ubtn sm" type="button" data-geogo="'+esc(p.id)+'" title="Show it on the wall">▶</button>',null,function(){
          return row("State",pseg(b+".state",["confirmed","off"],["Confirm","Off"]),"Confirmed points make the fit; Off keeps a doubtful one out (its error still shows).")+
            row("On the wall",'<span class="tm-when">'+kField('data-geopt="'+i+'|x" value="'+esc(String(p.wall.x))+'" aria-label="On the wall: x"')+" "+kField('data-geopt="'+i+'|y" value="'+esc(String(p.wall.y))+'" aria-label="On the wall: y"')+'</span>',"Its spot on the painting (the plane's units). Drag it on the Lab's wall, or type it.")+
            row("On today's map",'<span class="tm-when">'+kField('data-geopt="'+i+'|lat" value="'+esc(String(p.at.lat))+'" aria-label="Latitude"')+" "+kField('data-geopt="'+i+'|lon" value="'+esc(String(p.at.lon))+'" aria-label="Longitude"')+" "+kField('data-geopt="'+i+'|z" value="'+esc(String(p.at.z_m))+'" aria-label="Height in metres"')+'</span>',
              "Where it is today, and its height (its ground plus what the painter drew: a tower's top, a door).")+
            row("Pick on the map",gpMapHtml("cp|"+i,L(p.what)),"Click its spot on today's map (the pins: the places' spots today, the other points): it snaps to a building's corner or a street's line nearby (Alt: free); the arrows nudge it a metre (Shift: 10 m). One Undo step a pick or a burst of nudges.")+
            rowRo("Its source",p.from+(p.wikidata?" · Wikidata "+p.wikidata:""),"Open data only (OpenStreetMap, Wikidata) or the author's own; never Google's.")+
            rowRo("Its error",e?e.m+" m on the ground · "+e.tiles+" tiles on the wall ("+geoTiles(e.tiles)+")":"not in the fit","How far the painting's mark is from where the painter's eye puts it; the warp takes the rest, so the layers pass through it.")},4)}).join("")},3)+
    gpPropsHtml()+
    rowRo("The bake","Automatic: "+B.streets.length+" street stretches, "+B.shore.length+" shoreline, "+B.spots.length+" spots in the wall's units (Library › All media: geo_streets, geo_shore, geo_spots)",
      "A new fit bakes today's city again, in the same Undo step. The phone needs no map engine, no network and no key. Sources: OpenStreetMap (ODbL, credited while a layer shows); Google is never a source (the build refuses it).")},2)});
/* a field typed: the site, a point's marks (one Undo step for the field's edit); the fit and the bake follow at once */
ed.addEventListener("input",function(e){var t=e.target;if(!t.dataset||!(t.dataset.geosite||t.dataset.geopt))return;e.stopImmediatePropagation();var v=parseFloat(t.value),g=D.wall.geo;if(!isFinite(v))return;
  if(t.dataset.geosite)g.site[t.dataset.geosite]=v;else{var q=t.dataset.geopt.split("|"),p=g.points[+q[0]];if(!p)return;if(q[1]==="x"||q[1]==="y")p.wall[q[1]]=v;else if(q[1]==="z")p.at.z_m=v;else p.at[q[1]]=v}
  geoRebake();clearTimeout(ui.geoT);ui.geoT=setTimeout(function(){worldKick()},200)},true);
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-geogo]");if(!t)return;e.preventDefault();e.stopPropagation();if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});
  ui.geoFlash={id:t.dataset.geogo,t0:performance.now()/1000};ui.gp.sel=t.dataset.geogo;var p=D.wall.geo.points.filter(function(q){return q.id===t.dataset.geogo})[0];if(p&&typeof camLookAt==="function")camLookAt(p.wall.x,p.wall.y);worldKick()},true);

/* ----- the handles on the Lab's wall (LAB ONLY: the Editor's tool, never the visitor's) ----- */
/* Lab only (the Editor's tool) */
on("world.drawOver",function(e,now){if(!geoHandlesOn())return;var F=geoNow(),x=e.ctx,u=1/e.sc,ink=themeVar("--ts-on-scrim"),hi=themeVar("--ts-time-highlight"),dk=themeVar("--ts-text-halo"),fl=ui.geoFlash;
  x.save();(D.wall.geo.points||[]).forEach(function(p){var E=F.points&&F.points[p.id],worst=F.worst&&F.worst.id===p.id,off=p.state==="off",col=worst?hi:ink,r=8*u,sel=ui.gp.sel===p.id;
    if(E){x.strokeStyle=col;x.lineWidth=1.5*u;x.beginPath();x.moveTo(p.wall.x,p.wall.y);x.lineTo(E.model.x,E.model.y);x.stroke();x.fillStyle=col;x.beginPath();x.arc(E.model.x,E.model.y,2.5*u,0,Math.PI*2);x.fill()}
    x.lineWidth=(sel?4.5:2.5)*u;x.strokeStyle=dk;x.beginPath();x.arc(p.wall.x,p.wall.y,r,0,Math.PI*2);x.stroke();x.lineWidth=(sel?3:1.6)*u;x.strokeStyle=col;if(off)x.setLineDash([3*u,3*u]);x.beginPath();x.arc(p.wall.x,p.wall.y,r,0,Math.PI*2);x.stroke();x.setLineDash([]);
    if(fl&&fl.id===p.id&&now-fl.t0<2){WORLD.busy=true;x.globalAlpha=1-(now-fl.t0)/2;x.beginPath();x.arc(p.wall.x,p.wall.y,r*(1+2*(now-fl.t0)),0,Math.PI*2);x.stroke();x.globalAlpha=1}
    x.font="600 "+(wallLabelPt({label_pt:13})*u)+"px "+themeVar("--ts-font-body");x.textBaseline="middle";var t=L(p.what)+(E?" · "+E.m+" m":"");x.lineWidth=3*u;x.strokeStyle=dk;x.lineJoin="round";x.strokeText(t,p.wall.x+r+4*u,p.wall.y);x.fillStyle=col;x.fillText(t,p.wall.x+r+4*u,p.wall.y)});
  x.restore()});
/* a drag on a handle (the document's capture: before the wall's own pan): the point follows; at its release the fit and the bake, one Undo step */
function geoPhonePt(ev){var r=ph.getBoundingClientRect(),q=r.width/(ph.offsetWidth||1);return{x:(ev.clientX-r.left)/q,y:(ev.clientY-r.top)/q}}
document.addEventListener("pointerdown",function(e){if(!ph.contains(e.target)||e.target.closest(".tc,.ml-bar,.mainc .mn-top,.mainc .mn-bar,#ptool"))return;
  if(ui.geoPick){var w=worldFromScreen(geoPhonePt(e).x,geoPhonePt(e).y);e.preventDefault();e.stopPropagation();geoPickAt(w);return}
  if(!geoHandlesOn())return;var P=geoPhonePt(e),best=null;(D.wall.geo.points||[]).forEach(function(p,i){var s=worldToScreen(p.wall.x,p.wall.y),d=Math.hypot(s.x-P.x,s.y-P.y);if(d<24&&(!best||d<best.d))best={i:i,d:d}});if(!best)return;
  e.preventDefault();e.stopPropagation();var before=JSON.stringify(D),p=D.wall.geo.points[best.i];ui.gp.sel=p.id;var mv=function(ev){var w=worldFromScreen(geoPhonePt(ev).x,geoPhonePt(ev).y);p.wall.x=Math.round(w.x*10)/10;p.wall.y=Math.round(w.y*10)/10;worldKick()},
    up=function(){document.removeEventListener("pointermove",mv,true);document.removeEventListener("pointerup",up,true);ui.geoPressAt=performance.now();geoRebake();undoSnap(before,"Move a control point: "+L(p.what));emit("configChanged");renderAll(true);worldKick()};
  document.addEventListener("pointermove",mv,true);document.addEventListener("pointerup",up,true)},true);

/* (80 → 100 % · The map, part 3) the click that ends a handle's press is the handle's: it never taps the place under it */
document.addEventListener("click",function(e){if(ui.geoPressAt&&performance.now()-ui.geoPressAt<400&&ph.contains(e.target)){ui.geoPressAt=0;e.preventDefault();e.stopPropagation()}},true);

/* ----- Editor: 3.3.1 › What it is › Today › Where it stands today (world-rows.js draws it after Today) ----- */
function geoTodayRows(p,i){var T0=p.today||{},at=placeTodaySpot(p),F=geoNow(),pr=geoProposal(p,typeof GEO_OSM_LAB!=="undefined"?GEO_OSM_LAB:null,F),site=D.wall.geo.site,
    from={painted:"the painted spot",author:"the author"}[T0.from]||(T0.from||"");
  return row("Where it stands today",'<span class="sub">'+esc(at?(T0.name&&L(T0.name)?L(T0.name)+" · ":"")+(Math.round(geoDistance(site,at)/100)/10)+" km from the wall's site · from "+from+(T0.demo?" · demo":""):"No spot yet")+'</span> '+
      (pr&&!(T0.from==="osm:"+pr.id.replace(/^osm:/,"")||T0.from===pr.id)?'<button class="ubtn sm" type="button" data-geotoday="'+i+'|confirm">Confirm '+esc(pr.name)+'</button>':"")+
      '<button class="ubtn sm" type="button" data-geotoday="'+i+'|map">'+(ui.gp.open["today|"+i]?"Close the map":"Pick on the map")+'</button><button class="ubtn sm" type="button" data-geotoday="'+i+'|pick">'+(ui.geoPick===p.id?"Tap the wall…":"Pick on the wall")+'</button><button class="ubtn sm" type="button" data-geotoday="'+i+'|painted">Same as painted</button>',
      "Its spot today: the building, or the site where it stood. Proposed from the open map data near its painted spot ("+(pr?pr.name+", "+pr.m+" m away":"nothing within 400 m")+"); Pick on the map: click it on today's map (snapped to a building's corner or a street; the arrows nudge it); Pick on the wall: tap where it stands today on the painting; Same as painted: the painted spot itself. The map layers draw it (Today's city), the distance comes from it; a visitor never reads coordinates.")+
    (ui.gp.open["today|"+i]?row("On today's map",gpMapHtml("today|"+i,L(p.name)),"Click where it stands today (Alt: free of the snapping); the arrows nudge it a metre (Shift: 10 m). One Undo step a pick."):"")+
    row("Its name today",kWords(T0.name||T("",""),function(){return'data-geotname="'+i+'"'},{kind:"optional"}),"What it is called today, in every language, with its own article (the Praça do Comércio).")}
ed.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-geotoday]");if(!t)return;e.preventDefault();e.stopPropagation();var q=t.dataset.geotoday.split("|"),p=D.wall.pois[+q[0]];if(!p)return;
  placeTodayMigrate();var F=geoNow();
  if(q[1]==="map"){ui.gp.open["today|"+q[0]]=!ui.gp.open["today|"+q[0]];renderEditor();if(ui.gp.open["today|"+q[0]])gpRefocus("today|"+q[0]);return}
  if(q[1]==="pick"){ui.geoPick=ui.geoPick===p.id?"":p.id;ui.geoPickBefore=JSON.stringify(D);if(ui.view!=="main"||ui.stop!=="closed")goScreen("main",{stop:"closed"});renderAll(false);geoPickNote();return}
  // Confirm and Same as painted: one Undo step each (the Editor's own click step)
  if(q[1]==="confirm"){var pr=geoProposal(p,GEO_OSM_LAB,F);if(!pr)return;p.today.at=pr.at;p.today.from=pr.id;p.today.wikidata=pr.wikidata;if(!L(p.today.name||T("","")))p.today.name=T(pr.name,pr.name)}
  else{var ps=placePaintedSpot(p,F);if(!ps)return;p.today.at=ps;p.today.from="painted"}
  geoRebake();renderAll(true);worldKick()},true);
ed.addEventListener("input",function(e){var t=e.target.closest&&e.target.closest("[data-geotname]");if(!t)return;var p=D.wall.pois[+t.dataset.geotname];if(!p)return;p.today.name=p.today.name||T("","");kWordSet(p.today.name,kWordsLang(),t.value);worldKick()},true);
/* Pick on the wall: the next tap on the wall (the plane's spot, through wallToGeo) is where it stands today; one Undo step */
function geoPickAt(w){var p=placeById(ui.geoPick),g=wallToGeo(w.x,w.y);ui.geoPick="";geoPickNote();if(!p||!g)return;var before=ui.geoPickBefore||JSON.stringify(D);
  p.today.at={lat:Math.round(g.lat*1e5)/1e5,lon:Math.round(g.lon*1e5)/1e5};p.today.from="author";geoRebake();undoSnap(before,"Where "+L(p.name)+" stands today");emit("configChanged");renderAll(true);worldKick()}
/* Lab only (the Editor's tool) */
function geoPickNote(){var n=ph.querySelector(".geo-pick");if(!ui.geoPick){if(n)n.remove();return}if(!n){n=document.createElement("div");n.className="geo-pick";ph.appendChild(n)}var p=placeById(ui.geoPick);n.textContent="Tap the wall where "+(p?L(p.name):"it")+" stands today"}

/* ----- Editor: 3.3.2 › Its painted spot (derived, read only) ----- */
edPart("pl:geo",function(){var p=placeEdited();if(!p)return note("This point does not stand on the wall's panorama yet: its painted spot comes with it.");var F=geoNow(),ps=placePaintedSpot(p,F),at=placeTodaySpot(p);
  return fo("pl:geo",'Its painted spot <span class="sub">· where the painting puts it on today\'s map</span>',null,function(){
    return rowRo("Painted spot",ps?ps.lat.toFixed(5)+", "+ps.lon.toFixed(5)+(at?" · painted "+Math.round(geoDistance(at,ps))+" m "+geoCompass(geoBearing(at,ps))+" of where it stands today":" · no spot today yet"):"no fit (Places › The wall › Tracking › Georeference)",
      "Derived from its position on the wall through the wall's georeference (wallToGeo, at its outline's foot): never typed. The drift from its spot today is honest: the painter moved and enlarged buildings.")},2)});
