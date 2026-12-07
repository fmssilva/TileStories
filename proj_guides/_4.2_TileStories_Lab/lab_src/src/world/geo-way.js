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
 "gw_maps_line","gw_km_only","gw_close","tmap_onwall","tmap_painted","tmap_you","cap_city","gw_here_expert","gw_times","gw_geo","gw_ring","ask_today_line","gw_route_end_line"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the visit's places saved for later (To see in the city; the visit card reads it) and the Go see it sheet's state */
P.cityLater=[];ui.gw={go:null,url:"",dry:false,here:false,held:null,routeEnd:false};
/* the ring of Lisbon (3.1 › Georeference › All of Lisbon around you: On · Off) */
D.wall.geo.ring="on";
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
function gwArrow(deg){return uiIcon("navArrow","fill").replace('<svg class="ts-icon','<svg class="gw-arrow ts-icon').replace(' aria-hidden',' style="transform:rotate('+deg+'deg)" aria-hidden')}

/* ----- You are here (M9) ----- */
/* shown: the Lisbon wall on the phone, the main screen clear, while Today's city shows (or the Editor's and the screen's Show me) */
function gwHereOn(){return LAB.wall==="lisbon"&&worldOn()&&ui.view==="main"&&ui.stop==="closed"&&(ui.gw.here||gwWelcomeOn()||typeof mlShown==="function"&&mlShown()&&!!ui.city.shown)}
/* (80 → 100 % · The map) the wall's welcome: as the wall wakes and its doors show, You are here shows where the museum is */
function gwWelcomeOn(){return!!(ui.wl&&(ui.wl.phase==="wake"||ui.wl.phase==="doors"))}
/* You are here's line: on the painting the site's name, else past an end; Expert adds the building the museum stands in (gw_here_expert) */
function gwHereLine(SP){var b=SP.inside?L(D.wall.geo.site.name):fmt(TXT("gw_here_past"),gwPast(SP.past_m)),x=audienceNow()==="expert"?TXT("gw_here_expert"):"";return x?b+" · "+x:b}
/* its anchor on the screen: the site on the painting, or the wall's end it lies past (at the river's height), held inside the screen;
   (80 → 100 % · The map, part 3, call 223) it makes room for the edge arrow and its words (world/map-layers.js ML.edgeRect): over them,
   else under them. el: the sticker (its size) */
function gwHereAt(el){var SP=geoSitePlace(geoNow());if(!SP)return null;var pl=D.wall.plane,B=geoRebake(),sh=(B.shore[B.shore.length-1]||{pts:[]}).pts,y=SP.inside?SP.y:sh.length?sh[sh.length-1][1]:SP.y,
    s=worldToScreen(SP.inside?SP.x:SP.end==="left"?0:pl.w,y),W=ph.offsetWidth,m=12,x=Math.max(m,Math.min(W-m,s.x)),top=80,bot=ph.offsetHeight-140,yy=Math.max(top,Math.min(bot,s.y)),E=typeof ML!=="undefined"&&mlShown()?ML.edgeRect:null;
  if(E&&el){var w=el.offsetWidth,h=el.offsetHeight,end=SP.inside?"":SP.end,x0=end==="right"?x-w:end==="left"?x:x-w/2,g=8;
    if(x0<E.r&&x0+w>E.l&&yy-h/2<E.b&&yy+h/2>E.t){var up=E.t-g-h/2,dn=E.b+g+h/2;yy=up>=top?up:dn<=bot?dn:yy}}
  return{SP:SP,x:x,y:yy,held:s.x<m||s.x>W-m}}
function gwHerePaint(){var el=ph.querySelector(".gw-here");if(!gwHereOn()){if(el)el.remove();return}var A=gwHereAt(el);if(!A){if(el)el.remove();return}
  var fun=audienceNow()==="fun",SP=A.SP,line=SP.inside?L(D.wall.geo.site.name):fmt(TXT("gw_here_past"),gwPast(SP.past_m)),end=SP.inside?"":SP.end,
    still=motionOf("ambient loop")!=="play";line=gwHereLine(SP);var h=(fun?'<span class="gw-here__guide'+(still?"":" is-waving")+'">'+mascotStill()+'</span>':"")+'<span class="gw-here__t"><b>'+TXH("gw_here")+'</b><small>'+esc(line)+'</small></span>'+(end?'<i class="gw-here__end" aria-hidden="true">'+(end==="right"?"›":"‹")+'</i>':"");
  if(!el){el=document.createElement("div");ph.appendChild(el)}
  el.className="gw-here"+(fun?" gw-here--fun":"")+(end?" gw-here--"+end:"")+(A.held?" is-held":"");el.setAttribute("role","note");el.setAttribute("aria-label",TXT("gw_here")+": "+line);
  if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h}el.style.left=A.x+"px";el.style.top=A.y+"px"}
/* the strip's museum mark: at the end the site lies past (the strip's own You stays where the visitor stands) */
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest(".gw-here");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");say(TXT("gw_here_line"),function(){},function(){})},true);
function gwStripPaint(){var st=ph.querySelector(".wstrip");if(!st||LAB.wall!=="lisbon")return;var SP=geoSitePlace(geoNow());if(!SP)return;var host=st.querySelector(".ws-band")||st.querySelector(".ws-bar");if(!host||host.querySelector(".ws-museum"))return;
  var pct=SP.inside?SP.x/D.wall.plane.w*100:SP.end==="left"?0:100,lab=TXT("gw_strip");host.insertAdjacentHTML("beforeend",'<span class="ws-museum'+(SP.inside?"":" ws-museum--"+SP.end)+'" style="left:'+pct.toFixed(1)+'%" aria-label="'+esc(TXT("gw_here")+": "+(SP.inside?L(D.wall.geo.site.name):fmt(TXT("gw_here_past"),gwPast(SP.past_m))))+'"><b>'+esc(lab)+'</b></span>')}

/* (80 → 100 % · The map) the card's Wall Locator: the museum's mark at the wall's end it lies past (or on the painting), You are here */
on("wloc.marks",function(h){if(LAB.wall!=="lisbon")return h;var SP=geoSitePlace(geoNow());if(!SP)return h;var pct=SP.inside?SP.x/D.wall.plane.w*100:SP.end==="left"?0:100,line=gwHereLine(SP);
  return h+'<span class="wloc__museum'+(SP.inside?"":" wloc__museum--"+SP.end)+'" data-wloc="museum" style="left:'+pct.toFixed(1)+'%" role="note" aria-label="'+esc(TXT("gw_here")+": "+line)+'"><b>'+TXH("gw_strip")+'</b><small>'+esc(line)+'</small></span>'});

/* ----- This way, and how far (M10): the badge of the place in focus ----- */
/* (80 → 100 % · The map) the place in focus: a tapped one, else, while Today's city is on the wall, one held in view (the nearest the
   screen's middle, the camera at rest hold_s): the visitor looking at today's city needs no tap to see the way */
/* round V2c (the developer, V2): never On tap's place (its "2.8 km · Go see it" left On tap; the links live in the card's Visit block) */
function gwFocusId(){return!ui.tap&&ui.gw.held&&ui.gw.held.on?ui.gw.held.id:null}
function gwHeldNow(){if(LAB.wall!=="lisbon"||!worldOn()||ui.view!=="main"||ui.stop!=="closed"||ui.tap||G.on||!(typeof mlShown==="function"&&mlShown()))return null;var W=ph.offsetWidth,H=ph.offsetHeight,best=null;
  (D.wall.pois||[]).forEach(function(p){if(!placeTodaySpot(p))return;var s=worldToScreen(p.pos.x,p.pos.y),d=Math.hypot(s.x-W/2,s.y-H/2);if(d<=W*GEO_WAY_RULES.hold_frac&&(!best||d<best.d))best={id:p.id,d:d}});return best&&best.id}
function gwHeldTrack(){var id=gwHeldNow(),H=ui.gw.held;if(!id){if(H){ui.gw.held=null;gwDirPaint()}return}if(H&&H.id===id)return;ui.gw.held={id:id,t0:performance.now(),on:false};clearTimeout(ui.gw.heldT);
  ui.gw.heldT=setTimeout(function(){var h=ui.gw.held;if(h&&h.id===id&&gwHeldNow()===id){h.on=true;gwDirPaint();emit("gw.held",id)}},GEO_WAY_RULES.hold_s*1000)}
/* a tour step is playing: no hand-off then (the visitor stays with the wall) */
function gwInStep(){return!!G.on||!!(ui.route&&ui.route.phase==="stop")}
/* the badge at the foot: a landscape screen, On tap open */
function gwDirFoot(){return!!ui.tap&&ph.offsetWidth>ph.offsetHeight}
function gwDirOn(){var id=gwFocusId();return LAB.wall==="lisbon"&&worldOn()&&ui.view==="main"&&ui.stop==="closed"&&!!id&&!G.on&&!!placeTodaySpot(placeById(id))}
function gwDirPaint(){var el=ph.querySelector(".gw-dir");if(!gwDirOn()){if(el){el.remove();gwPtrUnder(null)}gwRingPaint();return}var p=placeById(gwFocusId()),w=gwWay(p),big=["l","xl"].indexOf(profileNow().text)>=0,
    fa=el&&el.querySelector(".gw-dir__arrow"),from=fa?+(fa.dataset.angle||0):0,
    h=(w.show?'<span class="gw-dir__arrow" aria-label="'+esc(fmt(TXT("gw_arrow"),gwWords(w)))+'" data-angle="'+w.angle+'">'+gwArrow(from)+'</span>':"")+'<span class="gw-dir__t"><small>'+esc(gwName(p))+'</small><b>'+esc(gwWords(w))+'</b></span>'+
      (gwInStep()?"":compHtml("button",{label:TXT("gw_go"),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|badge"'}));
  if(!el){el=document.createElement("div");el.setAttribute("role","group");ph.appendChild(el)}el.className="gw-dir"+(big?" gw-dir--big":"");el.setAttribute("aria-label",gwName(p));
  // the arrow swings from where it pointed (or straight ahead) to its angle; Reduce Motion: no swing (geo-way.css, the resolved class)
  if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h;var ar=el.querySelector(".gw-arrow");if(ar&&w.show)requestAnimationFrame(function(){ar.style.transform="rotate("+w.angle+"deg)"})}var top=ph.querySelector(".ml-bar"),sr=ph.querySelector(".mainc .mn-top");
  /* round L3e: on a landscape screen with On tap open the badge stands at the foot's free corner (right), so the float has the screen's
     height (world/on-tap.js tapBand) */
  var foot=gwDirFoot();el.classList.toggle("gw-dir--foot",foot);
  el.style.top=foot?"auto":(top?top.offsetTop+top.offsetHeight+8:sr&&sr.getClientRects().length?sr.offsetTop+sr.offsetHeight+8:16)+"px";
  if(w.show&&!ui.gw.saidArrow){ui.gw.saidArrow=true;say(fmt(TXT("gw_arrow_line"),gwWords(w)),function(){},function(){})}gwRingPaint();gwPtrUnder(el)}
/* (80 → 100 % · The map, part 3, item 222) a pointer to a place off the screen that the badge covers waits hidden under it, back when the
   badge goes (el: the badge, or none) */
function gwPtrUnder(el){var br=el&&el.getBoundingClientRect();[].forEach.call(ph.querySelectorAll(".mn-ptr"),function(m){var r=m.getBoundingClientRect(),o=!!br&&r.left<br.right&&r.right>br.left&&r.top<br.bottom&&r.bottom>br.top;m.style.visibility=o?"hidden":""})}
/* (80 → 100 % · The map, M10) the ring: "all of Lisbon around you", the wall's main places at the screen's edge, each where its arrow
   points (straight ahead the top edge, behind the visitor the bottom). With Today's city on the wall and a Verified facing; never at Calm
   nor at text L (the badge's words only), nor with 3.1's ring Off */
function gwRingOn(){var big=["l","xl"].indexOf(profileNow().text)>=0;return D.wall.geo.ring!=="off"&&!big&&!motionNow().calm&&LAB.wall==="lisbon"&&worldOn()&&ui.view==="main"&&ui.stop==="closed"&&!G.on&&typeof mlShown==="function"&&mlShown()&&!!ui.city.shown}
function gwRingPaint(){var el=ph.querySelector(".gw-ring"),R=gwRingOn()?geoRing(D.wall.geo.site,(D.wall.pois||[]).map(function(p){return{id:p.id,rank:levelRank(p,D.wall.levels||[]),at:placeTodaySpot(p)}})):[];
  // the ring's frame: the free wall between the top bars (the search, Today's city's bar, the badge) and the bottom bar, the gutter in
  var W=ph.offsetWidth,H=ph.offsetHeight,m=parseFloat(themeVar("--ts-space-4"))||16,ch=parseFloat(themeVar("--ts-touch-target"))*0.7||30,top=0,bot=H;
  [".mn-top",".ml-bar",".gw-dir"].forEach(function(s){var e=ph.querySelector(s);if(e&&e.getClientRects().length)top=Math.max(top,e.offsetTop+e.offsetHeight)});var nav=ph.querySelector(".mainc .mn-bar");bot=nav&&nav.getClientRects().length?nav.offsetTop:H-ch*3;top+=m+ch/2;bot-=m+ch/2;
  // each where its arrow meets the frame; then, along an edge, never two on one spot (pushed down by a chip's height, the order kept)
  var P=R.map(function(r){var a=r.angle*Math.PI/180,dx=Math.sin(a),dy=-Math.cos(a),cx=W/2,cy=(top+bot)/2,kx=dx?((dx>0?W-m:m)-cx)/dx:Infinity,ky=dy?((dy>0?bot:top)-cy)/dy:Infinity,k=Math.min(kx,ky);
    return{r:r,x:cx+dx*k,y:cy+dy*k,side:kx<ky?(dx>0?"right":"left"):dy>0?"bottom":"top"}}).sort(function(a,b){return a.y-b.y});
  P.forEach(function(q,i){P.slice(0,i).forEach(function(o){if(Math.abs(o.y-q.y)<ch+4&&Math.abs(o.x-q.x)<W*0.4)q.y=o.y+ch+4})});
  var h=P.map(function(q){var p=placeById(q.r.id);return'<span class="gw-ring__p gw-ring__p--'+q.side+'" data-ring="'+esc(q.r.id)+'" style="left:'+q.x.toFixed(0)+'px;top:'+q.y.toFixed(0)+'px">'+gwArrow(q.r.angle)+'<b>'+esc(gwName(p))+'</b></span>'}).join("");
  if(!el){el=document.createElement("div");el.className="gw-ring";el.setAttribute("role","note");ph.appendChild(el)}el.setAttribute("aria-label",TXT("gw_ring"));if(el.dataset.h!==h){el.innerHTML=h;el.dataset.h=h;
    // a chip never leaves the phone: measured once drawn, held inside the gutter
    [].forEach.call(el.children,function(c){var w=c.offsetWidth,x=parseFloat(c.style.left),k=c.classList.contains("gw-ring__p--right")?1:c.classList.contains("gw-ring__p--left")?0:0.5;c.style.left=Math.max(m+w*k,Math.min(W-m-w*(1-k),x)).toFixed(0)+"px"})}}

/* ----- Go see it (M11) ----- */
/* the sheet opened for a place (by: card, badge, end); refused during a tour step */
function gwGoOpen(id,by){var p=placeById(id);if(!p||!placeTodaySpot(p)||gwInStep())return false;ui.gw.go={id:id,by:by||""};gwGoPaint();emit("gw.go",id);
  say(nameIn(TXT("gw_go_line"),"{place}",L((p.today||{}).name||p.name)),function(){},function(){});return true}
function gwGoClose(){ui.gw.go=null;var el=ph.querySelector(".gw-go");if(el)el.remove()}
function gwGoPaint(){var el=ph.querySelector(".gw-go"),G0=ui.gw.go;if(!G0){if(el)el.remove();return}var p=placeById(G0.id),w=gwWay(p),fun=audienceNow()==="fun",app=geoMapsApp(prefOf("maps")),saved=P.cityLater.indexOf(p.id)>=0,
    // Fun: one "Let's go!" for the grown-up (the phone's own map app when Settings asks); Ask: Google, Apple and the phone's own (geo:)
    go=fun?compHtml("button",{label:TXT("gw_go"),icon:"map",kind:"main",size:"l",width:"full",attrs:' data-gwopen="'+(app==="ask"?"geo":app)+'"'}):app==="ask"?compHtml("button",{label:TXT("gw_google"),kind:"main",size:"l",width:"full",attrs:' data-gwopen="google"'})+compHtml("button",{label:TXT("gw_apple"),kind:"main",size:"l",width:"full",attrs:' data-gwopen="apple"'})+compHtml("button",{label:TXT("gw_geo"),kind:"soft",size:"l",width:"full",attrs:' data-gwopen="geo"'}):
      compHtml("button",{label:TXT("gw_open"),icon:"map",kind:"main",size:"l",width:"full",attrs:' data-gwopen="'+app+'"'}),
    body='<div class="gw-go__btns">'+go+compHtml("button",{label:TXT("gw_streetview"),icon:"eye",kind:"soft",size:"l",width:"full",attrs:' data-gwopen="streetview"'})+compHtml("button",{label:TXT(saved?"gw_saved":"gw_save"),icon:saved?"check":"pin",kind:"soft",size:"l",width:"full",attrs:' data-gwsave="'+esc(p.id)+'" aria-pressed="'+saved+'"'})+'</div>';
  if(!el){el=document.createElement("div");el.className="gw-go";ph.appendChild(el)}
  el.innerHTML='<div class="gw-go__scrim" data-gwclose="1"></div>'+compHtml("panel",{kind:"solid",hook:"gw-go__panel",attrs:' role="dialog" aria-modal="true" aria-label="'+esc(TXT("gw_go"))+'"',lead:'<span class="gw-go__face">'+mascotStill()+'</span>',
    eyebrow:fun?TXT("gw_grownup"):TXT("gw_go"),title:gwName(p),body:gwWords(w)+(audienceNow()==="expert"?" · "+fmt(TXT("gw_times"),fmtNum(w.walk),fmtNum(geoTransitMin(w.m)))+gwOpenLine(p):""),html:body+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("gw_close"),attrs:' data-gwclose="1"'})})}
/* (80 → 100 % · The map) Expert's opening line: the place's card's Practical Info row its author marked as the opening (its open), else none */
function gwOpenLine(p){var pt=p&&(p.point||p.card);if(!pt||typeof pointOf!=="function"||typeof POINTS==="undefined"||!POINTS[pt])return"";var b=(pointOf(pt).card||[]).filter(function(x){return x.kind==="practical_info"})[0];if(!b)return"";
  var w=kindWords(b,"practical_info"),r=w.open!=null&&(w.rows||[])[+w.open];return r?" · "+L(r[0])+": "+L(r[1]):""}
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
/* (80 → 100 % · The map) its name today: the place's own (Places › 3.3.1 › Today › Its name today), the one source Today's city reads too */
function tmapTodayName(){var p=tmapPlace();return p&&L((p.today||{}).name||T("",""))?gwName(p):""}
/* its map: the static image and, over it, today's spot, the painted spot and You (an edge arrow when off the map); the credit is on the image */
function tmapMapHtml(){var p=tmapPlace(),rec=p&&gwMapRec("map_today_"+p.id),at=p&&placeTodaySpot(p);if(!rec||!at||!rec.format)return renderEl("map",defStyle("map"),{},0,true);var f=rec.format,b=f.bbox,
    pc=function(q){var v=geoMapPx(b,f.w,f.h,q.lat,q.lon);return{x:v.x/f.w*100,y:v.y/f.h*100,inside:v.inside}},t=pc(at),ps=placePaintedSpot(p),pp=ps?pc(ps):null,s=pc(D.wall.geo.site),
    yx=Math.max(4,Math.min(96,s.x)),yy=Math.max(8,Math.min(92,s.y)),ang=Math.round(Math.atan2(s.y-t.y,s.x-t.x)*180/Math.PI);
  // (80 → 100 % · The map, part 3) the map is a block picture: drawn by the Media frame (its corner, its dim in dark), the pins over it
  return compHtml("media",{cls:"tmap-real",wide:true,attrs:' data-tmap="'+esc(p.id)+'"',pic:'<img alt="" src="'+mediaSrc("media:"+rec.id+(themeMode()==="dark"?"_dark":""))+'">',over:
    (pp&&pp.inside?'<i class="tmap-real__painted" style="left:'+pp.x.toFixed(1)+'%;top:'+pp.y.toFixed(1)+'%" title="'+TXH("tmap_painted")+'"></i>':"")+
    '<i class="tmap-real__pin" style="left:'+t.x.toFixed(1)+'%;top:'+t.y.toFixed(1)+'%">'+uiIcon("pin")+'</i>'+
    '<span class="tmap-real__you'+(s.inside?"":" is-edge")+'" style="left:'+yx.toFixed(1)+'%;top:'+yy.toFixed(1)+'%">'+(s.inside?"":'<i style="transform:rotate('+ang+'deg)">›</i>')+'<b>'+TXH("tmap_you")+'</b></span>'})}
/* the block's buttons under the map: Show it on the wall (when the block's option is On, with the camera) and Directions (Go see it) */
function tmapButtons(){var p=tmapPlace();if(!p||!placeTodaySpot(p))return"";var wall=kopt("today_map","wall")!=="off"&&cameraOn();
  return'<div class="tmap-real__btns">'+(wall?compHtml("button",{label:TXT("tmap_onwall"),icon:"frame",kind:"soft",size:"s",attrs:' data-tmapwall="'+esc(p.id)+'"'}):"")+
    (gwInStep()?"":compHtml("button",{label:TXT("today_map_directions"),icon:"map",kind:"main",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|card"'}))+'</div>'}
/* Show it on the wall: the card closes, the wall flies to the place, Today's city shows its spot today (the places' layer alone) with the
   leader lit and the place in focus */
function tmapShowOnWall(id){var p=placeById(id);if(!p)return;gwGoClose();goScreen("main",{stop:"closed"});renderPhone(false);ui.city.layers={streets:false,shore:false,spots:true};if(typeof mlOpen==="function")mlOpen("card");
  // the spot past the painting: its edge (call 220), never a false spot
  var B=geoRebake(),s=B.spots.filter(function(q){return q.id===id})[0],sp=s&&!s.inside&&s.edge?s.edge:s;mainLookAt(((sp?sp.x:p.pos.x)+p.pos.x)/2/D.wall.plane.w,((sp?sp.y:p.pos.y)+p.pos.y)/2/D.wall.plane.h);tapOpen(id);emit("tmap.onwall",id)}

/* ----- What next? (the card tour's end): Go see it, a section of its own (App › 1.3 › What next? › Go see it) ----- */
on("te.city",function(h,poi){var P0=D.wall.pois||[],p=P0.filter(function(q){return q.point===poi})[0]||P0.filter(function(q){return q.card===poi})[0];if(!p||!placeTodaySpot(p))return h;var w=gwWay(p);
  return h+'<div class="te-city te-sc">'+compHtml("button",{label:TXT("gw_go")+" · "+gwName(p),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|end"'})+'<small>'+esc(gwWords(w))+'</small></div>'});

/* ----- Settings › Maps app (the visitor's: Ask · Google · Apple) ----- */
SETTINGS_PREF_WORDS.push("maps");
on("settingsSlot.visit",function(h){return h+settingsSeg(TXT("gw_maps"),"vmaps","vpref","maps",[["ask",TXT("gw_maps_ask")],["google",TXT("gw_google")],["apple",TXT("gw_apple")],["geo",TXT("gw_geo")]],geoMapsApp(prefOf("maps")))+'<small class="vsub">'+TXH("gw_maps_line")+'</small>'});

/* ----- the layer's paint ----- */
function gwPaint(){gwHerePaint();gwDirPaint();gwStripPaint()}
on("renderPhone.after",gwPaint);on("camPaint.after",function(){gwHeldTrack();gwPaint()});on("world.drawOver",function(){if(ui.city&&ui.city.on||ui.gw.here||gwWelcomeOn())gwHerePaint();if(ui.city&&ui.city.on){gwHeldTrack();gwRingPaint()}});on("tap.opened",function(){ui.gw.saidArrow=false;gwPaint()});on("tap.closed",gwPaint);on("ml.opened",gwPaint);on("ml.closed",gwPaint);on("profileChanged",function(){var el=ph.querySelector(".gw-here,.gw-dir");if(el)el.dataset.h="";gwPaint();if(ui.gw.go)gwGoPaint()});

/* ----- (80 → 100 % · The map, _4.10 §5.4) a tour step's today form: the places' layer, the place's spot lit; it goes with the step ----- */
function gwStepToday(p){if(!p||!placeTodaySpot(p)||LAB.wall!=="lisbon"||typeof mlOpen!=="function")return false;ui.city.layers={streets:false,shore:false,spots:true};mlOpen("step");WORLD.focus=p.id;ui.gw.stepToday=p.id;emit("gw.stepToday",p.id);return true}
function gwStepTodayEnd(){if(!ui.gw.stepToday)return;ui.gw.stepToday=null;if(ui.city.on&&ui.city.by==="step")mlClose()}
on("tourStep.ended",gwStepTodayEnd);on("stopTour.before",gwStepTodayEnd);

/* ----- Ask's show_today (Guide › 7.5 › Ask's tools): where a place stands today, on the wall, and the guide's line ----- */
function askTodayGo(p){if(!p||!placeTodaySpot(p))return"";tmapShowOnWall(p.id);ui.askTodayLast=p.id;var w=gwWay(p),far=audienceNow()==="fun"?gwWords(w):fmt(TXT("gw_km_only"),fmtNum(w.km));
  return fmt(nameIn(nameIn(TXT("ask_today_line"),"{0}",L(p.name)),"{1}",L((p.today||{}).name||p.name)),"","",far)}
/* the live agent's tool (agent/tools.js asks): the places with a spot today its enum */
function askTodayTool(add){var ids=(D.wall.pois||[]).filter(function(p){return placeTodaySpot(p)}).map(function(p){return p.id});if(!ids.length)return;
  add("show_today","Shows where a place of the wall stands in today's city: the wall draws its spot today, lit, and its distance from the museum ("+ids.map(function(id){return id+": "+L(placeById(id).name)}).join("; ")+"). Use it when the visitor asks where a place is today (\"where is the palace today?\").",
    {type:"object",properties:{place:{type:"string",enum:ids}},required:["place"]},function(a){return ids.indexOf(a.place)<0?"unknown place "+a.place:""},
    function(a){return askTodayGo(placeById(a.place))||"no spot today"},function(){return TXT("ml_title")})}
/* without the live agent: "where is … today" (or "onde fica … hoje") naming a place of the wall */
function askTodayOffline(q){if(typeof agLive==="function"&&agLive())return;var s=String(q||"").toLowerCase();if(!/\b(today|now|hoje|agora)\b/.test(s)||!/\b(where|onde)\b/.test(s))return;
  var p=(D.wall.pois||[]).filter(function(x){if(!placeTodaySpot(x))return false;var n=L(x.name).toLowerCase().replace(/^(the|o|a|os|as) /,"");return n&&s.indexOf(n)>=0||s.indexOf(String(x.id).split("_")[0])>=0&&String(x.id).split("_")[0].length>3})[0];return p?askTodayGo(p):undefined}
on("ask.answer",function(q){var w=askTodayOffline(q);if(!w)return;askAnswerNow(q,w);emit("ask.today",ui.askTodayLast);return true});

/* ----- the route's end (M11, _4.10 §5.4): once a visit, a route walked to its end offers today's city, or Go see it for its last stop ----- */
on("route.ended",function(why,R){if(why!=="end"||!R||R.abandon||!R.state||!(R.state.done||[]).length||LAB.wall!=="lisbon"||ui.gw.routeEnd)return;var last=R.stops&&R.stops[R.stops.length-1],p=last&&placeById(last.place);
  ui.gw.routeEnd={place:p&&placeTodaySpot(p)?p.id:""};setTimeout(gwEndPaint,0);say(TXT("gw_route_end_line"),function(){},function(){});emit("gw.routeEnd",ui.gw.routeEnd.place)});
function gwEndPaint(){var el=ph.querySelector(".gw-end"),E=ui.gw.routeEnd;if(!E||E.done||ui.view!=="main"){if(el)el.remove();return}var p=E.place&&placeById(E.place);
  if(!el){el=document.createElement("div");el.className="gw-end";ph.appendChild(el)}
  el.innerHTML=compHtml("panel",{kind:"solid",hook:"gw-end__panel",attrs:' role="dialog" aria-label="'+esc(TXT("ml_title"))+'"',lead:'<span class="gw-go__face">'+mascotStill()+'</span>',title:TXT("ml_title"),body:TXT("ml_menu_line"),
    html:'<div class="gw-end__btns">'+compHtml("button",{label:TXT("ml_see"),icon:"map",kind:"main",size:"s",attrs:' data-gwend="city"'})+(p?compHtml("button",{label:TXT("gw_go")+" · "+gwName(p),icon:"map",kind:"soft",size:"s",attrs:' data-gwend="go"'}):"")+'</div>'+compHtml("iconButton",{icon:"close",size:"s",kind:"plain",aria:TXT("gw_close"),attrs:' data-gwend="close"'})})}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-gwend]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");var E=ui.gw.routeEnd,k=t.dataset.gwend;if(!E)return;E.done=true;gwEndPaint();
  if(k==="city"){goScreen("main",{stop:"closed"});renderPhone(false);if(typeof mlOpen==="function")mlOpen("route")}else if(k==="go"&&E.place)gwGoOpen(E.place,"end")},true);

/* the self-test: 3.1's ring row changes what shows with Today's city on the wall and a Verified facing (the Lab's facing is not verified:
   no arrow, no ring), not the still phone it compares (behaviour) */
BEHAVIOUR=new RegExp(BEHAVIOUR.source.replace("^@?(","^@?(D\\.wall\\.geo\\.ring|"));
/* ----- the voice registry: You are here, the arrow, Go see it, Save it for later ----- */
on("voice.lines",function(V){V.auds(function(a){var who=" ("+(AUDN[a]||a)+")";[["gw_here_line","You are here"],["gw_arrow_line","the arrow's words"],["gw_go_line","Go see it"],["gw_save_line","Save it for later"],["gw_route_end_line","the route's end"]].forEach(function(x){V.add("world/geo-way","From the wall to the city · "+x[1]+who,V.tx(x[0]))});
  V.add("world/geo-way","Ask · where it is today"+who,fmt(V.tx("ask_today_line"),"the Ribeira Palace","the Praça do Comércio","2.8 km"))})});
/* the Editor: the words' ▸ (gw_*, tmap_*): the badge on a tapped place, or the card's Today Map */
rowDemos(function(key){if(/^tx:gw_/.test(key))return{wall:true,wait:0,act:function(){mainLookAt(0.6,0.75);tapOpen("twin_tower_church")},ring:".gw-dir"};if(/^tx:tmap_/.test(key))return{page:"today_map",ring:".tmap-real"}});
