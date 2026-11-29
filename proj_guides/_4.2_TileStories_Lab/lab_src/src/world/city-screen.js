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
   Never on the main AR screen: a second view behind the map's switch. Unity PROPOSED: CityMapView (UI Toolkit: the static image and its
   pins; Cesium for Unity in 2D mode later), CityMapRule (geoMapPx, the band). */
ui.cityPick=null;ui.citySaid=false;
/* the screen's map record (the look's form: dark, Fun's treasure map) */
function csRec(){var fun=audienceNow()==="fun";return mediaRec("media:map_city_lab"+(fun?"_treasure":themeMode()==="dark"?"_dark":""))}
function csOn(){return D.app.main.minimap.city!=="off"&&LAB.wall==="lisbon"}
/* a spot's place on the map image, in % of its width and height */
function csPct(f,q){var v=geoMapPx(f.bbox,f.w,f.h,q.lat,q.lon);return{x:v.x/f.w*100,y:v.y/f.h*100,px:v.x,py:v.y,inside:v.inside}}
/* the band: the painted stretch of river on today's map (the wall's x from 0 to its width, back along the river through the fit), and
   its sections' numbers in the water. -> {d (an SVG path in the image's pixels), secs [{n, x, y}]} */
function csBand(f){var F=geoNow(),g=D.wall.geo;if(!F||!F.cams)return null;var s0=geoAlongS(F,0),s1=geoAlongS(F,D.wall.plane.w),N=28,top=[],bot=[],pt=function(s,d){var ll=geoFromSD(g,s,d);return geoMapPx(f.bbox,f.w,f.h,ll.lat,ll.lon)};
  for(var i=0;i<=N;i++){var s=s0+(s1-s0)*i/N,a=pt(s,40),b=pt(s,-70);top.push(a.x.toFixed(1)+" "+a.y.toFixed(1));bot.unshift(b.x.toFixed(1)+" "+b.y.toFixed(1))}
  var secs=wallSections().map(function(z,k){var m=geoAlongS(F,(z.x0+z.x1)/2),q=pt(m,-130);return{n:k+1,x:q.x,y:q.y,name:L(z.z.name)}});
  return{d:"M"+top.join(" L")+" L"+bot.join(" L")+" Z",secs:secs}}
/* the places with a spot today, numbered as in Explore */
function csPlaces(){var shown=D.wall.pois.filter(function(p){return scopeShown(p,scopeNow())});return shown.map(function(p,i){return{p:p,n:i+1,at:placeTodaySpot(p)}}).filter(function(x){return x.at})}
/* the route's stops in order (playing, or held), with a spot today */
function csStops(){var W=typeof rtWayState==="function"?rtWayState():null;if(!W||!W.R)return[];return(W.R.stops||[]).map(function(s){return placeById(s.place)}).filter(function(p){return p&&placeTodaySpot(p)})}
function csMapHtml(){var rec=csRec();if(!rec||!rec.format)return"";var f=rec.format,B=csBand(f),P=csPlaces(),st=csStops(),site=csPct(f,D.wall.geo.site),
    ang=Math.round(Math.atan2(site.py-f.h/2,site.px-f.w/2)*180/Math.PI),sx=Math.max(3,Math.min(97,site.x)),sy=Math.max(6,Math.min(94,site.y));
  var svg='<svg class="cs-svg" viewBox="0 0 '+f.w+' '+f.h+'" preserveAspectRatio="none" aria-hidden="true">'+(B?'<path class="cs-band" d="'+B.d+'"/>'+B.secs.map(function(q){return'<g class="cs-sec"><circle cx="'+q.x.toFixed(1)+'" cy="'+q.y.toFixed(1)+'" r="15"/><text x="'+q.x.toFixed(1)+'" y="'+(q.y+5).toFixed(1)+'">'+esc(fmtNum(q.n))+'</text></g>'}).join(""):"")+
    (st.length>1?'<polyline class="cs-route" points="'+st.map(function(p){var q=csPct(f,placeTodaySpot(p));return q.px.toFixed(1)+","+q.py.toFixed(1)}).join(" ")+'"/>':"")+'</svg>';
  return'<div class="cs-map" style="aspect-ratio:'+f.w+' / '+f.h+'"><img alt="" src="'+mediaSrc("media:"+rec.id)+'">'+svg+
    P.map(function(x){var q=csPct(f,x.at),si=st.indexOf(x.p);return'<button type="button" class="cs-pin cs-pin--'+esc(placeToday(x.p)||"standing")+(ui.cityPick===x.p.id?" is-on":"")+'" data-cspin="'+esc(x.p.id)+'" style="left:'+q.x.toFixed(1)+'%;top:'+q.y.toFixed(1)+'%" aria-label="'+esc(fmtNum(x.n)+". "+L(x.p.name)+" · "+gwName(x.p))+'">'+esc(fmtNum(si>=0?si+1:x.n))+'</button>'}).join("")+
    '<span class="cs-you'+(site.inside?"":" is-edge")+'" style="left:'+sx.toFixed(1)+'%;top:'+sy.toFixed(1)+'%">'+(site.inside?"":'<i style="rotate:'+ang+'deg">›</i>')+'<b>'+TXH("gw_here")+'</b></span>'+
    (B?'<span class="cs-band-tag">'+TXH("city_band")+'</span>':"")+'</div>'}
/* the list: each place, its name today and how far (text L: first) */
function csListHtml(){return compHtml("list",{rows:csPlaces().map(function(x){var w=gwWay(x.p);return{lead:{icon:"pin"},title:fmtNum(x.n)+". "+L(x.p.name),line:gwName(x.p)+" · "+gwWords(w),trail:{chev:1},attrs:' data-cspin="'+esc(x.p.id)+'" tabindex="0"'+(ui.cityPick===x.p.id?' aria-current="true"':"")}})})}
/* the picked place's summary: its name today, how far, Show me on the wall, Go see it */
function csPickHtml(){var p=ui.cityPick&&placeById(ui.cityPick);if(!p)return"";var w=gwWay(p);
  return compHtml("panel",{kind:"solid",hook:"cs-pick",eyebrow:L(p.name),title:gwName(p),body:gwWords(w),html:'<div class="cs-pick__btns">'+compHtml("button",{label:TXT("city_show"),icon:"frame",kind:"main",size:"s",attrs:' data-csshow="'+esc(p.id)+'"'})+
    (gwInStep()?"":compHtml("button",{label:TXT("gw_go"),icon:"map",kind:"soft",size:"s",attrs:' data-gwgo="'+esc(p.id)+'|city"'}))+'</div>'})}
function csSwitch(on){return'<div class="cs-switch">'+compHtml("segmented",{label:TXT("city_today"),items:[TXT("city_wall"),TXT("city_today")],cur:on==="wall"?0:1,attrs:[' data-csswitch="wall"',' data-csswitch="city"']})+'</div>'}
function cityScreen(){var fun=audienceNow()==="fun",big=["l","xl"].indexOf(profileNow().text)>=0,map=csMapHtml(),list='<section class="cs-list"><b class="'+compCls("type",["eyebrow"])+'">'+TXH("city_list")+'</b>'+csListHtml()+'</section>';
  return'<div class="cs'+(fun?" cs--treasure":"")+(big?" cs--big":"")+'"><div class="cs-h">'+compHtml("iconButton",{icon:"back",aria:TXT("city_wall"),attrs:' data-csback="1"'})+'<b class="'+compCls("type",["display"])+'">'+TXH("city_title")+'</b></div>'+
    csSwitch("city")+(big?list+map:map)+'<small class="cs-credit">'+TXH("city_credit")+'</small>'+csPickHtml()+(big?"":list)+'</div>'}
screenDef("city",{name:"Today's city",draw:cityScreen});
/* the door: the search's map (Main AR) gains the switch On the wall · Today's city */
on("find.map",function(h){if(!csOn())return h;return csSwitch("wall")+h});
function cityOpen(){findReset();goScreen("city",{stop:"closed"});renderPhone(false);if(!ui.citySaid){ui.citySaid=true;say(TXT("city_line"),function(){},function(){})}emit("city.opened")}
function cityBack(){goScreen("main",{stop:"closed"});renderPhone(false)}
/* a place picked: its summary; the strip shares the pick */
function cityPick(id){ui.cityPick=ui.cityPick===id?null:id;ui.wstPick=ui.cityPick;renderPhone(false);var c=ph.querySelector(".cs-pick");if(c)c.scrollIntoView({block:"nearest"});emit("city.pick",ui.cityPick)}
/* Show me on the wall: the wall flies to the place, its On tap opens */
function cityShow(id){var p=placeById(id);if(!p)return;goScreen("main",{stop:"closed"});renderPhone(false);mainLookAt(p.pos.x/D.wall.plane.w,p.pos.y/D.wall.plane.h);tapOpen(id);emit("city.show",id)}
ph.addEventListener("click",function(e){var t=e.target.closest&&e.target.closest("[data-cspin],[data-csshow],[data-csback],[data-csswitch]");if(!t)return;e.preventDefault();e.stopPropagation();feedback("tap");
  if(t.dataset.cspin){cityPick(t.dataset.cspin);return}if(t.dataset.csshow){cityShow(t.dataset.csshow);return}if(t.dataset.csback){cityBack();return}
  var k=t.dataset.csswitch;if(k==="city"&&ui.view!=="city")cityOpen();else if(k==="wall"&&ui.view==="city"){cityBack();mainOpenSearch()}},true);
on("voice.lines",function(V){V.auds(function(a){V.add("world/city-screen","Today's city · the screen opens ("+(AUDN[a]||a)+")",V.tx("city_line"))})});
/* the Editor: Marker Config › 2.6 › Wall mini-map › Today's city's ▸ opens the screen */
rowDemos(function(key){if(key==="D.app.main.minimap.city"||/^tx:city_/.test(key))return{wall:true,wait:0,act:function(){if(csOn())cityOpen()},ring:".cs-map|.cs"}});
