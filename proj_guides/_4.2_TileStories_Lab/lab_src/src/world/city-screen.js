/* Today's city, the map's second view (round 80 % · The map, calls 178, 199; study _4.10 M13; the rules: world/geo-way-plan.js geoMapPx):
   the search's map (Main AR) gains a switch, On the wall · Today's city (Marker Config › 2.6 › Wall mini-map › Today's city: A second view ·
   Off). Today's city is the screen "city": a static map of the wall's section (drawn from the open map data, its credit on it; dark mode
   its dark form; Fun the treasure map) with:
   - the painting's stretch of river as a band along the shore (the fit's along-river line: the wall's ends), its sections numbered as
     on the strip;
   - each place's spot today (its number as in Explore), You (the museum: an edge arrow while it lies off the map), the route's stops in
     order (a dashed line) while a route plays or is held;
   - a tap on a place: its summary (its name today, how far, Show me on the wall, Go see it); the selection is the strip's (ui.wstPick);
   - text L: the list first (each place, its spot's words), the map after it (the rows carry everything, _4.6.1 B5's rule).
   (80 → 100 % · The map, part 2, _4.10 M13's profiles) the map image carries no street names: Expert reads the main streets' names
   (csStreets, at most CS_RULES.names) and a scale bar (csScale); Fun three big names on the treasure map (its dark form at night) and the
   route as a treasure trail to an X; the search's filters (ui.findFilter) keep their places' pins and rows only, with a line saying so;
   Show me on the wall flies the wall to the place (motion "travel"), Calm and Reduce Motion cut; a spot past the map's edge is a pin
   held at that edge with an arrow.
   Never on the main AR screen: a second view behind the map's switch. Unity PROPOSED: CityMapView (UI Toolkit: the static image and its
   pins; Cesium for Unity in 2D mode later), CityMapRule (geoMapPx, the band). */
ui.cityPick=null;ui.citySaid=false;ui.cityFly="";
["city_m","city_filtered","city_scale"].forEach(function(k){scopeDeclare("D.words.tx."+k,"words")});
/* the fixed rules: Expert's street names at most, Fun's big ones; a name longer than fit times its stretch takes the short form of its
   kind; a stretch is straight within eps_px; a name follows its stretch's slope up to tilt_max degrees, else it lies level beside it (at a
   phone's width a street's straight stretch is shorter than its name); the scale bar's lengths (m), the shortest at least min_pct of the
   map's width */
var CS_RULES={names:8,names_fun:3,pin_px:20,fit:1.5,eps_px:5,tilt_max:30,scale_m:[100,200,250,500,1000,2000],min_pct:12,
  short:[[/^Avenida /,"Av. "],[/^Rua /,"R. "],[/^Calçada /,"Cç. "],[/^Travessa /,"Tv. "],[/^Largo /,"Lg. "],[/^Praça /,"Pç. "]]};
/* a street's name as it fits: whole, else with the map's usual short form of its kind (Av., R., Cç.) */
function csShort(n){var o=n;CS_RULES.short.forEach(function(r){o=o.replace(r[0],r[1])});return o}
/* the screen's map record (the look's form: dark, Fun's treasure map and its dark form) */
function csRec(){var fun=audienceNow()==="fun",dk=themeMode()==="dark";return mediaRec("media:map_city_lab"+(fun?"_treasure":"")+(dk?"_dark":""))}
function csOn(){return D.app.main.minimap.city!=="off"&&LAB.wall==="lisbon"}
/* a spot's place on the map image, in % of its width and height */
function csPct(f,q){var v=geoMapPx(f.bbox,f.w,f.h,q.lat,q.lon);return{x:v.x/f.w*100,y:v.y/f.h*100,px:v.x,py:v.y,inside:v.inside}}
/* the band: the painted stretch of river on today's map (the wall's x from 0 to its width, back along the river through the fit), and
   its sections' numbers in the water. -> {d (an SVG path in the image's pixels), secs [{n, x, y}]} */
function csBand(f){var F=geoNow(),g=D.wall.geo;if(!F||!F.cams)return null;var s0=geoAlongS(F,0),s1=geoAlongS(F,D.wall.plane.w),N=28,top=[],bot=[],pt=function(s,d){var ll=geoFromSD(g,s,d);return geoMapPx(f.bbox,f.w,f.h,ll.lat,ll.lon)};
  for(var i=0;i<=N;i++){var s=s0+(s1-s0)*i/N,a=pt(s,40),b=pt(s,-70);top.push(a.x.toFixed(1)+" "+a.y.toFixed(1));bot.unshift(b.x.toFixed(1)+" "+b.y.toFixed(1))}
  var secs=wallSections().map(function(z,k){var m=geoAlongS(F,(z.x0+z.x1)/2),q=pt(m,-130);return{n:k+1,x:q.x,y:q.y,name:L(z.z.name)}});
  return{d:"M"+top.join(" L")+" L"+bot.join(" L")+" Z",secs:secs}}
/* the places with a spot today, numbered as in Explore; the search's filters keep theirs only (all: every one, for the count) */
function csKept(){if(typeof findFilterOn!=="function"||!findFilterOn())return null;var f=findFilterNow();return findEntriesNow().filter(function(e){return e.kind==="place"&&facetFilter(e,f)}).map(function(e){return e.id})}
function csPlaces(all){var shown=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())}),keep=all?null:csKept();return shown.map(function(p){return{p:p,n:placeNumber(p),at:placeTodaySpot(p)}}).filter(function(x){return x.at&&(!keep||keep.indexOf(x.p.id)>=0)})}
/* the street names over the map (Expert's, Fun's big ones): each named street of the open map data along its longest stretch inside the
   map, the main classes first, never over another name; -> [{n, x, y (% of the map), ang (deg)}] */
function csStreets(f,max,big,pins){var src=typeof GEO_OSM_LAB!=="undefined"?GEO_OSM_LAB:null;if(!src||!max)return[];var W=Math.max(280,(ph.offsetWidth||390)-24),H=W*f.h/f.w,best={},out=[],fs=parseFloat(themeVar(big?"--ts-size-heading":"--ts-size-caption"))||(big?20:14),r0=CS_RULES.pin_px,
    // the pins (and You) are taken: a name never sits under one
    taken=(pins||[]).map(function(q){return{x0:q.x/100*W-r0,y0:q.y/100*H-r0,x1:q.x/100*W+r0,y1:q.y/100*H+r0}});
  // each way's runs inside the map, on the screen, simplified (2 px): its straight stretches; the longest one a name's
  src.streets.forEach(function(s){var run=[],flush=function(){var q=csSimplify(run,CS_RULES.eps_px);for(var i=0;i<q.length-1;i++){var c={n:s.n,c:s.c,ax:q[i][0],ay:q[i][1],bx:q[i+1][0],by:q[i+1][1]};c.L=Math.hypot(c.bx-c.ax,c.by-c.ay);
      var o=best[s.n];if(!o||c.c<o.c||c.c===o.c&&c.L>o.L)best[s.n]=c}run=[]};
    s.p.forEach(function(pt){var a=geoMapPx(f.bbox,f.w,f.h,pt[0],pt[1]);if(a.inside)run.push([a.x/f.w*W,a.y/f.h*H]);else flush()});flush()});
  Object.keys(best).map(function(k){return best[k]}).sort(function(p,q){return p.c-q.c||q.L-p.L}).forEach(function(c){if(out.length>=max)return;var tw=c.n.length*fs*0.56;if(tw>c.L*CS_RULES.fit){c.n=csShort(c.n);tw=c.n.length*fs*0.56}
    var ang=Math.atan2(c.by-c.ay,c.bx-c.ax)*180/Math.PI;if(ang>90)ang-=180;if(ang<-90)ang+=180;if(Math.abs(ang)>CS_RULES.tilt_max)ang=0;var mx=(c.ax+c.bx)/2,my=(c.ay+c.by)/2,r=ang*Math.PI/180,hw=Math.abs(Math.cos(r))*tw/2+Math.abs(Math.sin(r))*fs/2,hh=Math.abs(Math.sin(r))*tw/2+Math.abs(Math.cos(r))*fs/2,
      bx={x0:mx-hw,y0:my-hh,x1:mx+hw,y1:my+hh};if(bx.x0<4||bx.x1>W-4||bx.y0<4||bx.y1>H-4||taken.some(function(t){return bx.x0<t.x1&&bx.x1>t.x0&&bx.y0<t.y1&&bx.y1>t.y0}))return;
    taken.push(bx);out.push({n:c.n,x:mx/W*100,y:my/H*100,ang:Math.round(ang)})});return out}
/* a polyline simplified (Douglas-Peucker, eps px): its straight stretches */
function csSimplify(P,eps){if(P.length<3)return P.slice();var A=P[0],B=P[P.length-1],dx=B[0]-A[0],dy=B[1]-A[1],L=Math.hypot(dx,dy)||1,best=0,bi=0;
  for(var i=1;i<P.length-1;i++){var d=Math.abs((P[i][0]-A[0])*dy-(P[i][1]-A[1])*dx)/L;if(d>best){best=d;bi=i}}if(best<eps)return[A,B];return csSimplify(P.slice(0,bi+1),eps).slice(0,-1).concat(csSimplify(P.slice(bi),eps))}
/* Expert's scale bar: the first of the rule's lengths that spans at least min_pct of the map's width -> {m, pct, words} */
function csScale(f){var b=f.bbox,lat=(b[0]+b[2])/2,wm=(b[3]-b[1])*GEO_RULES.R*Math.PI/180*Math.cos(lat*Math.PI/180),m=CS_RULES.scale_m.filter(function(v){return v/wm*100>=CS_RULES.min_pct})[0]||CS_RULES.scale_m[CS_RULES.scale_m.length-1];
  return{m:m,pct:m/wm*100,words:m>=1000?fmt(TXT("gw_km_only"),fmtNum(m/1000)):fmt(TXT("city_m"),fmtNum(m))}}
/* the route's stops in order (playing, or held), with a spot today */
function csStops(){var W=typeof rtWayState==="function"?rtWayState():null;if(!W||!W.R)return[];return(W.R.stops||[]).map(function(s){return placeById(s.place)}).filter(function(p){return p&&placeTodaySpot(p)})}
function csMapHtml(){var rec=csRec();if(!rec||!rec.format)return"";var f=rec.format,B=csBand(f),P=csPlaces(),st=csStops(),site=csPct(f,D.wall.geo.site),aud=audienceNow(),fun=aud==="fun",
    ang=Math.round(Math.atan2(site.py-f.h/2,site.px-f.w/2)*180/Math.PI),sx=Math.max(3,Math.min(97,site.x)),sy=Math.max(6,Math.min(94,site.y)),
    names=csStreets(f,aud==="expert"?CS_RULES.names:fun?CS_RULES.names_fun:0,fun,P.map(function(x){var q=csPct(f,x.at);return{x:q.x,y:q.y}}).concat([{x:sx,y:sy},{x:sx-8,y:sy}])),sc=aud==="expert"?csScale(f):null,
    rt=st.length>1?st.map(function(p){var q=csPct(f,placeTodaySpot(p));return q.px.toFixed(1)+","+q.py.toFixed(1)}).join(" "):"",rx=st.length>1?csPct(f,placeTodaySpot(st[st.length-1])):null;
  /* not an icon (the city map and route line, data-driven): drawn here, Unity Painter2D */
  var svg='<svg class="cs-svg" viewBox="0 0 '+f.w+' '+f.h+'" preserveAspectRatio="none" aria-hidden="true">'+(B?'<path class="cs-band" d="'+B.d+'"/>'+B.secs.map(function(q){return'<g class="cs-sec"><circle cx="'+q.x.toFixed(1)+'" cy="'+q.y.toFixed(1)+'" r="15"/><text x="'+q.x.toFixed(1)+'" y="'+(q.y+5).toFixed(1)+'">'+esc(fmtNum(q.n))+'</text></g>'}).join(""):"")+
    // the route's line: over a casing, the stops in order; Fun's treasure trail (dashed) to an X past the last stop
    (rt?'<polyline class="cs-route-cas" points="'+rt+'"/><polyline class="cs-route'+(fun?" cs-route--trail":"")+'" points="'+rt+'"/>'+(fun?'<path class="cs-route-x" d="M'+(rx.px-14).toFixed(1)+" "+(rx.py+20).toFixed(1)+" l28 28 m0 -28 l-28 28"+'"/>':""):"")+'</svg>';
  return'<div class="cs-map" style="aspect-ratio:'+f.w+' / '+f.h+'"><img alt="" src="'+mediaSrc("media:"+rec.id)+'">'+svg+
    names.map(function(n){return'<span class="cs-street'+(fun?" cs-street--big":"")+'" style="left:'+n.x.toFixed(1)+'%;top:'+n.y.toFixed(1)+'%;rotate:'+n.ang+'deg">'+esc(n.n)+'</span>'}).join("")+
    // a spot past the map's edge: its pin held at that edge, an arrow pointing on
    P.map(function(x){var q=csPct(f,x.at),si=st.indexOf(x.p),ex=Math.max(3,Math.min(97,q.x)),ey=Math.max(6,Math.min(94,q.y)),out=!q.inside,a=Math.round(Math.atan2(q.y-ey,q.x-ex)*180/Math.PI);
      var cs=conditionStep(x.p.status);
      return'<button type="button" class="cs-pin'+(ui.cityPick===x.p.id?" is-on":"")+(out?" is-edge":"")+'" data-cspin="'+esc(x.p.id)+'"'+(cs?' data-cond="'+esc(cs.row.key)+'"':"")+' style="left:'+ex.toFixed(1)+'%;top:'+ey.toFixed(1)+'%" aria-label="'+esc(fmtNum(x.n)+". "+L(x.p.name)+" · "+gwName(x.p)+(cs?" · "+L(cs.row.name):""))+'">'+esc(fmtNum(si>=0?si+1:x.n))+csBadge(cs)+(out?'<i class="cs-pin__arrow" style="rotate:'+a+'deg" aria-hidden="true">›</i>':"")+'</button>'}).join("")+
    (sc?'<span class="cs-scale" data-scale="'+sc.m+'" style="width:'+sc.pct.toFixed(1)+'%" aria-label="'+esc(fmt(TXT("city_scale"),sc.words))+'"><i></i><b>'+esc(sc.words)+'</b></span>':"")+
    '<span class="cs-you'+(site.inside?"":" is-edge")+'" style="left:'+sx.toFixed(1)+'%;top:'+sy.toFixed(1)+'%">'+(site.inside?"":'<i style="rotate:'+ang+'deg">›</i>')+'<b>'+TXH("gw_here")+'</b></span>'+
    (B?'<span class="cs-band-tag">'+TXH("city_band")+'</span>':"")+'</div>'}
/* the list: each place, its name today and how far (text L: first) */
function csListHtml(){return compHtml("list",{rows:csPlaces().map(function(x){var w=gwWay(x.p),cs=conditionStep(x.p.status);return{lead:{icon:cs?cs.row.badge:"pin"},title:fmtNum(x.n)+". "+L(x.p.name),line:(cs?L(cs.row.name)+" · ":"")+gwName(x.p)+" · "+gwWords(w),trail:{chev:1},
    attrs:' data-cspin="'+esc(x.p.id)+'" tabindex="0"'+(cs?' data-cond="'+esc(cs.row.key)+'" style="--cond:var('+cs.colour+')"':"")+(ui.cityPick===x.p.id?' aria-current="true"':"")}})})}
/* the picked place's summary: its name today, how far, Show me on the wall, Go see it */
function csPickHtml(){var p=ui.cityPick&&placeById(ui.cityPick);if(!p)return"";var w=gwWay(p);
  return compHtml("panel",{kind:"solid",hook:"cs-pick",eyebrow:L(p.name),title:gwName(p),body:gwWords(w),html:'<div class="cs-pick__btns">'+compHtml("button",{label:TXT("city_show"),icon:"frame",kind:"main",size:"s",attrs:' data-csshow="'+esc(p.id)+'"'})+
    (gwInStep()?"":compHtml("button",{label:TXT("gw_go"),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|city"'}))+'</div>'})}
function csSwitch(on){return'<div class="cs-switch">'+compHtml("segmented",{label:TXT("city_today"),items:[TXT("city_wall"),TXT("city_today")],cur:on==="wall"?0:1,attrs:[' data-csswitch="wall"',' data-csswitch="city"']})+'</div>'}
function cityScreen(){var fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0,map=csMapHtml(),list='<section class="cs-list"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("city_list")+'</b>'+csListHtml()+'</section>',
    kept=csKept(),flt=kept?'<small class="cs-filtered" role="status">'+esc(fmt(TXT("city_filtered"),fmtNum(csPlaces().length),fmtNum(csPlaces(true).length)))+'</small>':"";
  return'<div class="cs'+(fun?" cs--treasure":"")+(big?" cs--big":"")+'"><div class="cs-h">'+compHtml("iconButton",{icon:"back",aria:TXT("city_wall"),attrs:' data-csback="1"'})+'<b class="'+compCls("type",["display"])+'">'+TXH("city_title")+'</b></div>'+
    csSwitch("city")+flt+(big?list+map:map)+csLegend()+'<small class="cs-credit">'+TXH("city_credit")+'</small>'+csPickHtml()+(big?"":list)+'</div>'}
/* (decision pass, call 229 (1): one look system for a place's state) a place's state on the map is the wall's one condition scale (Marker
   Config › 2.4 › Condition, conditionStep): each pin carries the badge the wall's marker carries (the step's symbol on a disc in its
   colour role), the list's rows lead with it, and the legend under the map is drawn from the scale (each step a pin shows, in the scale's
   order: its badge, its word, how many). Unity: CityMapView's pin and the marker's badge sprite (one ConditionScale) */
function csBadge(cs){return cs?'<span class="cs-badge" data-badge="'+esc(cs.row.badge)+'" style="--cond:var('+cs.colour+')" aria-hidden="true">'+uiIcon(cs.row.badge)+'</span>':""}
function csLegend(){var n={};csPlaces().forEach(function(x){var cs=conditionStep(x.p.status);if(cs)n[cs.row.key]=(n[cs.row.key]||0)+1});
  var used=D.wall.conditions.filter(function(c){return n[c.key]});if(!used.length)return"";
  return'<div class="cs-legend" role="list" aria-label="'+TXH("city_legend")+'">'+used.map(function(c){return'<span role="listitem" class="cs-legend__i" data-cond="'+esc(c.key)+'">'+csBadge(conditionStep(c.key))+esc(L(c.name))+' · '+esc(fmtNum(n[c.key]))+'</span>'}).join("")+'</div>'}
screenDef("city",{name:"Today's city",draw:cityScreen});
/* the door: the search's map (Main AR) gains the switch On the wall · Today's city */
on("find.map",function(h){if(!csOn())return h;return csSwitch("wall")+h});
function cityOpen(){findReset();goScreen("city",{stop:"closed"});renderPhone(false);if(!ui.citySaid){ui.citySaid=true;say(TXT("city_line"),function(){},function(){})}emit("city.opened")}
function cityBack(){goScreen("main",{stop:"closed"});renderPhone(false)}
/* a place picked: its summary; the strip shares the pick */
function cityPick(id){ui.cityPick=ui.cityPick===id?null:id;ui.wstPick=ui.cityPick;renderPhone(false);var c=ph.querySelector(".cs-pick");if(c)c.scrollIntoView({block:"nearest"});emit("city.pick",ui.cityPick)}
/* Show me on the wall: the wall flies to the place (motion "travel"; Calm and Reduce Motion: a cut), then its On tap opens */
function cityShow(id){var p=placeById(id);if(!p)return;goScreen("main",{stop:"closed"});renderPhone(false);var fx=p.pos.x/D.wall.plane.w,fy=p.pos.y/D.wall.plane.h,
    fly=motionOf("travel")==="play"&&!motionNow().calm,g=camGeom(),x0=g.dw?(g.W/2-ui.camX*(g.W-g.dw))/g.dw:fx,y0=g.dh?(g.H/2-ui.camY*(g.H-g.dh))/g.dh:fy,ms=motionMs("slow"),t0=performance.now();
  ui.cityFly=fly?"fly":"cut";var end=function(){mainLookAt(fx,fy);tapOpen(id);emit("city.show",id,ui.cityFly)};if(!fly||!(ms>0)){end();return}
  // the eye glides (ease in and out) from where the wall was looked at to the place
  (function step(){if(ui.view!=="main")return;var k=Math.min(1,(performance.now()-t0)/ms),e=k<0.5?2*k*k:1-Math.pow(-2*k+2,2)/2;if(k>=1){end();return}mainLookAt(x0+(fx-x0)*e,y0+(fy-y0)*e);requestAnimationFrame(step)})()}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cspin],[data-csshow],[data-csback],[data-csswitch]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");
  if(t.dataset.cspin){cityPick(t.dataset.cspin);return}if(t.dataset.csshow){cityShow(t.dataset.csshow);return}if(t.dataset.csback){cityBack();return}
  var k=t.dataset.csswitch;if(k==="city"&&ui.view!=="city")cityOpen();else if(k==="wall"&&ui.view==="city"){cityBack();mainOpenSearch()}},true);
on("voice.lines",function(V){V.auds(function(a){V.add("world/city-screen","Today's city · the screen opens ("+(AUDN[a]||a)+")",V.tx("city_line"))})});
/* the Editor: Marker Config › 2.6 › Wall mini-map › Today's city's ▸ opens the screen (the pins' state: 2.4 › Condition, no row here) */
rowDemos(function(key){if(key==="D.app.main.minimap.city"||/^tx:city_/.test(key))return{wall:true,wait:0,act:function(){if(csOn())cityOpen()},ring:".cs-map|.cs"}});
