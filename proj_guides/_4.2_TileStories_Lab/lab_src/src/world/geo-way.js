/* From the wall to the city (round 80 % · The map, calls 178, 199; study _4.10 M9, M10, M11, M14, §5.4, §5.6; the rules: world/geo-way-plan.js):
   - You are here (M9): the museum's spot from the wall's site (Places › 3.1 › Tracking › Georeference), never the phone's location. On the
     wall while Today's city shows: on the painting where the fit puts it, else a tag at the wall's end it lies past ("the museum, 3 km past
     this end"), held at the screen's edge while that end is out of view; Fun a sticker "You are here!" with the guide waving from it (Calm
     and Reduce Motion: still). On the wall strip: the museum's mark at that end.
   - This way, and how far (M10): a place tapped on the wall (the place in focus) shows a direction badge: the arrow through the room's
     walls (the bearing minus the wall's facing), only once the facing is Verified (until then the distance alone), and the distance in the
     visitor's words (Fun a walk, or a tram ride; Expert the km and the compass). Its Go see it.
   - Go see it (M11): from the card's Today Map (Directions), from the badge (the place tapped, as M2's spot) and from What next? (the card
     tour's end): the guide's warm line first, the place's name today and how far; the maps app (Settings › Maps app: Ask offers Google and
     Apple), a URL with only the destination, in a new tab; Save it for later (My list, and the visit card's To see in the city). Fun's
     button is addressed to the grown-up. Never offered during a tour step.
   - The card's Today Map made real (M14): the static map of the place (drawn from the open map data, its credit on it) with today's spot,
     the painted spot and You (the museum, an edge arrow when off the map); Show it on the wall (the wall flies to the place, its spot today
     lit with its leader); Directions is Go see it.
   Unity PROPOSED: YouAreHereView (a world-space sticker on the wall root, the guide's wave clip), DirectionBadgeView (UI Toolkit, its arrow
   rotated by GeoDirectionRule), MapsHandoffView (Application.OpenURL), TodayMapBlockView (the static image and its pins). */
["gw_here","gw_here_past","gw_strip","gw_walk","gw_walk_tram","gw_km","gw_go","gw_go_line","gw_grownup","gw_save","gw_saved","gw_open","gw_google","gw_apple","gw_arrow",
 "gw_c_north","gw_c_north_east","gw_c_east","gw_c_south_east","gw_c_south","gw_c_south_west","gw_c_west","gw_c_north_west","gw_here_line","gw_arrow_line","gw_save_line","gw_maps","gw_maps_ask",
 "gw_maps_line","gw_km_only","gw_close","tmap_onwall","tmap_painted","tmap_you","cap_city"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the visit's places saved for later (To see in the city; the visit card reads it) and the Go see it sheet's state */
P.cityLater=[];ui.gw={go:null,url:"",dry:false,here:false};
/* the open map record of a place's static map (core/media.js map_today_<place>), and the section's (map_city_lab) */
function gwMapRec(id){return typeof mediaRec==="function"?mediaRec("media:"+id):null}

/* ----- words ----- */
/* a place's distance in the visitor's words (geoWayWords: Fun a walk or a tram ride, Expert km and the compass word) */
function gwWords(w){var k=geoWayWords(w,audienceNow());if(!k)return"";return k.key==="gw_km"?fmt(TXT("gw_km"),fmtNum(k.args[0]),TXT("gw_c_"+k.args[1].replace("-","_"))):fmt(TXT(k.key),fmtNum(k.args[0]))}
function gwWay(p){var at=placeTodaySpot(p);return at?geoWay(D.wall.geo.site,at,{aud:audienceNow()}):null}
/* a place's name today, capitalised as a title (its today's name, else its own) */
function gwName(p){var n=L((p.today||{}).name||T("",""))||L(p.name);return n.charAt(0).toUpperCase()+n.slice(1)}
/* the museum's distance past the wall's end, in words ("3 km") */
function gwPast(m){return fmt(TXT("gw_km_only"),fmtNum(m<10000?Math.round(m/100)/10:Math.round(m/1000)))}
/* the arrow: a plain chevron rotated (the badge's own colour) */
function gwArrow(deg){return'<svg class="gw-arrow" viewBox="0 0 24 24" aria-hidden="true" style="transform:rotate('+deg+'deg)"><path d="M12 3l6.5 15.5L12 15l-6.5 3.5z" fill="currentColor"/></svg>'}

/* ----- You are here (M9) ----- */
/* shown: the Lisbon wall on the phone, the main screen clear, while Today's city shows (or the Editor's and the screen's Show me) */
function gwHereOn(){return LAB.wall==="lisbon"&&worldOn()&&ui.view==="main"&&ui.stop==="closed"&&(ui.gw.here||typeof mlShown==="function"&&mlShown()&&!!ui.city.shown)}
/* its anchor on the screen: the site on the painting, or the wall's end it lies past (at the river's height), held inside the screen */
function gwHereAt(){var SP=geoSitePlace(geoNow());if(!SP)return null;var pl=D.wall.plane,B=geoRebake(),sh=(B.shore[B.shore.length-1]||{pts:[]}).pts,y=SP.inside?SP.y:sh.length?sh[sh.length-1][1]:SP.y,
    s=worldToScreen(SP.inside?SP.x:SP.end==="left"?0:pl.w,y),W=ph.offsetWidth,m=12;return{SP:SP,x:Math.max(m,Math.min(W-m,s.x)),y:Math.max(80,Math.min(ph.offsetHeight-140,s.y)),held:s.x<m||s.x>W-m}}
function gwHerePaint(){var el=ph.querySelector(".gw-here");if(!gwHereOn()){if(el)el.remove();return}var A=gwHereAt();if(!A){if(el)el.remove();return}
  var fun=audienceNow()==="fun",SP=A.SP,line=SP.inside?L(D.wall.geo.site.name):fmt(TXT("gw_here_past"),gwPast(SP.past_m)),end=SP.inside?"":SP.end,
    still=motionOf("ambient loop")!=="play",h=(fun?'<span class="gw-here__guide'+(still?"":" is-waving")+'">'+mascotStill()+'</span>':"")+'<span class="gw-here__t"><b>'+TXH("gw_here")+'</b><small>'+esc(line)+'</small></span>'+(end?'<i class="gw-here__end" aria-hidden="true">'+(end==="right"?"›":"‹")+'</i>':"");
  if(!el){el=document.createElement("div");ph.appendChild(el)}
  el.className="gw-here"+(fun?" gw-here--fun":"")+(end?" gw-here--"+end:"")+(A.held?" is-held":"");el.setAttribute("role","note");el.setAttribute("aria-label",TXT("gw_here")+": "+line);
  if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h}el.style.left=A.x+"px";el.style.top=A.y+"px"}
/* the strip's museum mark: at the end the site lies past (the strip's own You stays where the visitor stands) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest(".gw-here");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");say(TXT("gw_here_line"),function(){},function(){})},true);
function gwStripPaint(){var st=ph.querySelector(".wstrip");if(!st||LAB.wall!=="lisbon")return;var SP=geoSitePlace(geoNow());if(!SP)return;var host=st.querySelector(".ws-band")||st.querySelector(".ws-bar");if(!host||host.querySelector(".ws-museum"))return;
  var pct=SP.inside?SP.x/D.wall.plane.w*100:SP.end==="left"?0:100,lab=TXT("gw_strip");host.insertAdjacentHTML("beforeend",'<span class="ws-museum'+(SP.inside?"":" ws-museum--"+SP.end)+'" style="left:'+pct.toFixed(1)+'%" aria-label="'+esc(TXT("gw_here")+": "+(SP.inside?L(D.wall.geo.site.name):fmt(TXT("gw_here_past"),gwPast(SP.past_m))))+'"><b>'+esc(lab)+'</b></span>')}

/* ----- This way, and how far (M10): the badge of the place in focus ----- */
/* a tour step is playing: no hand-off then (the visitor stays with the wall) */
function gwInStep(){return!!G.on||!!(ui.route&&ui.route.phase==="stop")}
function gwDirOn(){return LAB.wall==="lisbon"&&worldOn()&&ui.view==="main"&&ui.stop==="closed"&&!!ui.tap&&!G.on&&!!placeTodaySpot(placeById(ui.tap.id))}
function gwDirPaint(){var el=ph.querySelector(".gw-dir");if(!gwDirOn()){if(el)el.remove();return}var p=placeById(ui.tap.id),w=gwWay(p),big=["l","xl"].indexOf(profileNow().text)>=0,
    h=(w.show?'<span class="gw-dir__arrow" aria-label="'+esc(fmt(TXT("gw_arrow"),gwWords(w)))+'" data-angle="'+w.angle+'">'+gwArrow(w.angle)+'</span>':"")+'<span class="gw-dir__t"><small>'+esc(gwName(p))+'</small><b>'+esc(gwWords(w))+'</b></span>'+
      (gwInStep()?"":compHtml("button",{label:TXT("gw_go"),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|badge"'}));
  if(!el){el=document.createElement("div");el.setAttribute("role","group");ph.appendChild(el)}el.className="gw-dir"+(big?" gw-dir--big":"");el.setAttribute("aria-label",gwName(p));
  if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h}var top=ph.querySelector(".ml-bar"),sr=ph.querySelector(".mainc .mn-top");
  el.style.top=(top?top.offsetTop+top.offsetHeight+8:sr&&sr.getClientRects().length?sr.offsetTop+sr.offsetHeight+8:16)+"px";
  if(w.show&&!ui.gw.saidArrow){ui.gw.saidArrow=true;say(fmt(TXT("gw_arrow_line"),gwWords(w)),function(){},function(){})}}

/* ----- Go see it (M11) ----- */
/* the sheet opened for a place (by: card, badge, end); refused during a tour step */
function gwGoOpen(id,by){var p=placeById(id);if(!p||!placeTodaySpot(p)||gwInStep())return false;ui.gw.go={id:id,by:by||""};gwGoPaint();emit("gw.go",id);
  say(nameIn(TXT("gw_go_line"),"{place}",L((p.today||{}).name||p.name)),function(){},function(){});return true}
function gwGoClose(){ui.gw.go=null;var el=ph.querySelector(".gw-go");if(el)el.remove()}
function gwGoPaint(){var el=ph.querySelector(".gw-go"),G0=ui.gw.go;if(!G0){if(el)el.remove();return}var p=placeById(G0.id),w=gwWay(p),fun=audienceNow()==="fun",app=geoMapsApp(prefOf("maps")),saved=P.cityLater.indexOf(p.id)>=0,
    go=app==="ask"?compHtml("button",{label:TXT("gw_google"),kind:"main",size:"l",width:"full",attrs:' data-gwopen="google"'})+compHtml("button",{label:TXT("gw_apple"),kind:"main",size:"l",width:"full",attrs:' data-gwopen="apple"'}):
      compHtml("button",{label:TXT("gw_open"),icon:"map",kind:"main",size:"l",width:"full",attrs:' data-gwopen="'+app+'"'}),
    body='<div class="gw-go__btns">'+go+compHtml("button",{label:TXT(saved?"gw_saved":"gw_save"),icon:saved?"check":"pin",kind:"soft",size:"l",width:"full",attrs:' data-gwsave="'+esc(p.id)+'" aria-pressed="'+saved+'"'})+'</div>';
  if(!el){el=document.createElement("div");el.className="gw-go";ph.appendChild(el)}
  el.innerHTML='<div class="gw-go__scrim" data-gwclose="1"></div>'+compHtml("panel",{kind:"solid",hook:"gw-go__panel",attrs:' role="dialog" aria-modal="true" aria-label="'+esc(TXT("gw_go"))+'"',lead:'<span class="gw-go__face">'+mascotStill()+'</span>',
    eyebrow:fun?TXT("gw_grownup"):TXT("gw_go"),title:gwName(p),body:gwWords(w),html:body+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("gw_close"),attrs:' data-gwclose="1"'})})}
/* the hand-off: the URL with only the destination, in a new tab (the dry run records it: the scenes) */
function gwOpenMaps(app){var G0=ui.gw.go,p=G0&&placeById(G0.id),at=p&&placeTodaySpot(p);if(!at)return"";var url=geoMapsUrl(app,at);ui.gw.url=url;emit("gw.opened",url);
  if(!ui.gw.dry){try{window.open(url,"_blank","noopener")}catch(e){}}return url}
/* Save it for later: My list (P.favourites) and the visit's To see in the city */
function gwSave(id){if(!favOn(id))favToggle(id);if(P.cityLater.indexOf(id)<0)P.cityLater.push(id);say(TXT("gw_save_line"),function(){},function(){});emit("city.later",id)}
function gwLaterNames(){return P.cityLater.map(function(id){var p=placeById(id);return p?{id:id,name:gwName(p)}:null}).filter(Boolean)}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-gwgo],[data-gwopen],[data-gwsave],[data-gwclose],[data-tmapwall]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");
  if(t.dataset.gwgo){var q=t.dataset.gwgo.split("|");gwGoOpen(q[0],q[1]);return}
  if(t.dataset.gwopen){gwOpenMaps(t.dataset.gwopen);return}
  if(t.dataset.gwsave){gwSave(t.dataset.gwsave);gwGoPaint();return}
  if(t.dataset.gwclose){gwGoClose();return}
  if(t.dataset.tmapwall){tmapShowOnWall(t.dataset.tmapwall)}},true);
on("screenChanged",function(){if(ui.gw.go&&ui.view!=="main"&&ui.view!=="story")gwGoClose()});

/* ----- the card's Today Map made real (M14) ----- */
/* the open card's place (its card or point), the reference card's palace by default */
function tmapPlace(){var pt=(typeof inDemoCard!=="undefined"&&inDemoCard)?"painting":ui.m&&ui.m.poi||"painting";var P0=D.wall.pois||[];return P0.filter(function(p){return p.point===pt})[0]||P0.filter(function(p){return p.card===pt})[0]||placeById("ribeira_palace")}
/* its map: the static image and, over it, today's spot, the painted spot and You (an edge arrow when off the map); the credit is on the image */
function tmapMapHtml(){var p=tmapPlace(),rec=p&&gwMapRec("map_today_"+p.id),at=p&&placeTodaySpot(p);if(!rec||!at||!rec.format)return renderEl("map",defStyle("map"),{},0,true);var f=rec.format,b=f.bbox,
    pc=function(q){var v=geoMapPx(b,f.w,f.h,q.lat,q.lon);return{x:v.x/f.w*100,y:v.y/f.h*100,inside:v.inside}},t=pc(at),ps=placePaintedSpot(p),pp=ps?pc(ps):null,s=pc(D.wall.geo.site),
    yx=Math.max(4,Math.min(96,s.x)),yy=Math.max(8,Math.min(92,s.y)),ang=Math.round(Math.atan2(s.y-t.y,s.x-t.x)*180/Math.PI);
  return'<div class="tmap-real" data-tmap="'+esc(p.id)+'"><img alt="" src="'+mediaSrc("media:"+rec.id+(themeMode()==="dark"?"_dark":""))+'">'+
    (pp&&pp.inside?'<i class="tmap-real__painted" style="left:'+pp.x.toFixed(1)+'%;top:'+pp.y.toFixed(1)+'%" title="'+TXH("tmap_painted")+'"></i>':"")+
    '<i class="tmap-real__pin" style="left:'+t.x.toFixed(1)+'%;top:'+t.y.toFixed(1)+'%">'+uiIcon("pin")+'</i>'+
    '<span class="tmap-real__you'+(s.inside?"":" is-edge")+'" style="left:'+yx.toFixed(1)+'%;top:'+yy.toFixed(1)+'%">'+(s.inside?"":'<i style="transform:rotate('+ang+'deg)">›</i>')+'<b>'+TXH("tmap_you")+'</b></span></div>'}
/* the block's buttons under the map: Show it on the wall (when the block's option is On, with the camera) and Directions (Go see it) */
function tmapButtons(){var p=tmapPlace();if(!p||!placeTodaySpot(p))return"";var wall=kopt("today_map","wall")!=="off"&&cameraOn();
  return'<div class="tmap-real__btns">'+(wall?compHtml("button",{label:TXT("tmap_onwall"),icon:"frame",kind:"soft",size:"s",attrs:' data-tmapwall="'+esc(p.id)+'"'}):"")+
    (gwInStep()?"":compHtml("button",{label:TXT("today_map_directions"),icon:"map",kind:"main",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|card"'}))+'</div>'}
/* Show it on the wall: the card closes, the wall flies to the place, Today's city shows its spot today (the places' layer alone) with the
   leader lit and the place in focus */
function tmapShowOnWall(id){var p=placeById(id);if(!p)return;gwGoClose();goScreen("main",{stop:"closed"});renderPhone(false);ui.city.layers={streets:false,shore:false,spots:true};if(typeof mlOpen==="function")mlOpen("card");
  var B=geoRebake(),s=B.spots.filter(function(q){return q.id===id})[0];mainLookAt(((s?s.x:p.pos.x)+p.pos.x)/2/D.wall.plane.w,((s?s.y:p.pos.y)+p.pos.y)/2/D.wall.plane.h);tapOpen(id);emit("tmap.onwall",id)}

/* ----- What next? (the card tour's end): Go see it, a section of its own (App › 1.3 › What next? › Go see it) ----- */
on("te.city",function(h,poi){var P0=D.wall.pois||[],p=P0.filter(function(q){return q.point===poi})[0]||P0.filter(function(q){return q.card===poi})[0];if(!p||!placeTodaySpot(p))return h;var w=gwWay(p);
  return h+'<div class="te-city te-sc">'+compHtml("button",{label:TXT("gw_go")+" · "+gwName(p),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|end"'})+'<small>'+esc(gwWords(w))+'</small></div>'});

/* ----- Settings › Maps app (the visitor's: Ask · Google · Apple) ----- */
SETTINGS_PREF_WORDS.push("maps");
on("settingsSlot.visit",function(h){return h+settingsSeg(TXT("gw_maps"),"vmaps","vpref","maps",[["ask",TXT("gw_maps_ask")],["google",TXT("gw_google")],["apple",TXT("gw_apple")]],geoMapsApp(prefOf("maps")))+'<small class="vsub">'+TXH("gw_maps_line")+'</small>'});

/* ----- the layer's paint ----- */
function gwPaint(){gwHerePaint();gwDirPaint();gwStripPaint()}
on("renderPhone.after",gwPaint);on("camPaint.after",gwPaint);on("world.drawOver",function(){if(ui.city&&ui.city.on||ui.gw.here)gwHerePaint()});on("tap.opened",function(){ui.gw.saidArrow=false;gwPaint()});on("tap.closed",gwPaint);on("ml.opened",gwPaint);on("ml.closed",gwPaint);on("profileChanged",function(){var el=ph.querySelector(".gw-here,.gw-dir");if(el)el.dataset.h="";gwPaint();if(ui.gw.go)gwGoPaint()});

/* ----- the voice registry: You are here, the arrow, Go see it, Save it for later ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["gw_here_line","You are here"],["gw_arrow_line","the arrow's words"],["gw_go_line","Go see it"],["gw_save_line","Save it for later"]].forEach(function(x){V.add("world/geo-way","From the wall to the city · "+x[1]+who,V.tx(x[0]))})})});
/* the Editor: the words' ▸ (gw_*, tmap_*): the badge on a tapped place, or the card's Today Map */
rowDemos(function(key){if(/^tx:gw_/.test(key))return{wall:true,wait:0,act:function(){mainLookAt(0.6,0.75);tapOpen("twin_tower_church")},ring:".gw-dir"};if(/^tx:tmap_/.test(key))return{page:"today_map",ring:".tmap-real"}});
