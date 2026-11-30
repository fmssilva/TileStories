/* From the wall to the city, the pure rules (round 80 % · The map, calls 178, 199; study _4.10 M9, M10, M11, M13, M14, §5.6): Node-testable
   (tests/test14r runs this file as the page runs it, after world/geo-plan.js). No drawing; the page's side is world/geo-way.js (You are
   here, the arrow, Go see it, the card's Today Map) and world/city-screen.js (Today's city screen).
   - You are here (M9): the wall's own site (D.wall.geo.site, the museum), never the phone's location: on the painting when the fit puts
     it inside the plane, else past one end ("the museum, 3 km past this end"), with the end it is past.
   - This way, and how far (M10): the arrow's turn on the phone is the bearing from the site to the place's spot today minus the wall's
     facing (the compass direction a visitor looks in when facing the tiles); hidden until the facing is Verified (a wrong value never
     shows, the scale's rule). Fun's words are a walk in minutes, and past a long walk "or a tram ride", never km alone; Expert's the km
     and the bearing in words.
   - Go see it (M11): a maps URL that carries only the destination (no origin, no location, no name of the visitor); the app it opens
     (Settings › Maps app: Ask · Google · Apple).
   - The static maps (M13, M14): a spot's pixel on a map image drawn from its bounding box (an equirectangular frame: a few km).
   Unity PROPOSED: YouAreHereRule, GeoDirectionRule (the same angle, from the AR camera's yaw relative to the tracked wall), MapsHandoffRule
   (Application.OpenURL with the platform's URL), StaticMapProjection (plain C#, EditMode-tested from this file's cases). */

/* the fixed rules (code): Fun's walk turns into "or a tram ride" past tram_min minutes; Expert's km to one decimal under ten; the maps
   apps' URL templates (only the destination; the travel mode walking); an arrow's turn rounded to step degrees (no jitter) */
/* (80 → 100 % · The map) transit: Expert's time by tram or bus, a door-to-door guess (the wait, then the ride's average speed), rounded to 5;
   hold_s: with Today's city on the wall, a place held in view this long (the nearest the screen's middle, the camera at rest) is in focus
   as a tapped one; hold_frac: how near the screen's middle (a share of its width); ring_max: the "all of Lisbon around you" ring's places */
var GEO_WAY_RULES={tram_min:30,km_dec_under:10,step_deg:5,apps:["ask","google","apple","geo"],transit:{wait_min:8,kmh:15},hold_s:1.5,hold_frac:0.35,ring_max:4,
  url:{google:"https://www.google.com/maps/dir/?api=1&destination={lat},{lon}&travelmode=walking",apple:"https://maps.apple.com/?daddr={lat},{lon}&dirflg=w",geo:"geo:{lat},{lon}?q={lat},{lon}",
    /* (round The developer's notes) See it in Street View: a link only (Unity: Application.OpenURL; the Google Maps app takes it when installed) */
    streetview:"https://www.google.com/maps/@?api=1&map_action=pano&viewpoint={lat},{lon}"}};

/* ----- You are here (M9) ----- */
/* the wall's site on the wall: {x, y, inside, end ("left" | "right" | ""), past_m (metres from that end's shore to the site)}; null
   without a fit. F the fit (geoNow), g the record */
function geoSitePlace(F,g){g=g||D.wall.geo;var s=g.site,v=geoToWall(s.lat,s.lon,null,F,g);if(!v)return null;var pl=D.wall.plane;if(v.inside)return{x:v.x,y:v.y,inside:true,end:"",past_m:0};
  var SH=g.shore,end=v.x>pl.w?"right":v.x<0?"left":"",tip=end==="left"?SH[0]:SH[SH.length-1];
  return{x:Math.max(0,Math.min(pl.w,v.x)),y:Math.max(0,Math.min(pl.h,v.y)),inside:false,end:end,past_m:Math.round(geoDistance({lat:tip[0],lon:tip[1]},s))}}

/* ----- This way, and how far (M10) ----- */
/* the way from the wall's site to a spot today: o {aud: "fun" | "expert"}. -> {show (the arrow: only with a Verified facing), angle (deg
   on the phone, clockwise from straight ahead into the wall, 0-359, rounded to the step), bearing, m, walk (min), tram (Fun's "or a tram
   ride"), km, compass (Expert's words), why (when hidden)} */
function geoWay(site,at,o){o=o||{};if(!site||!at)return null;var m=geoDistance(site,at),b=geoBearing(site,at),ok=site.verified===true||site.verified==="true",st=GEO_WAY_RULES.step_deg,
    ang=((Math.round(((b-(+site.facing_deg||0))%360+360)%360/st)*st)%360),walk=geoWalkMin(m),km=m/1000;
  return{show:ok,angle:ang,bearing:Math.round(b),m:Math.round(m),walk:walk,tram:walk>GEO_WAY_RULES.tram_min,km:km<GEO_WAY_RULES.km_dec_under?Math.round(km*10)/10:Math.round(km),compass:geoCompass(b),
    why:ok?"":"the wall's facing is not verified: no arrow (Places › The wall › Tracking › Georeference)"}}
/* the distance in a visitor's words, as word keys and their values (the page fills them): Fun a walk (and the tram past a long one),
   never km alone; Expert the km and the compass word. -> {key, args} */
function geoWayWords(w,aud){if(!w)return null;if(aud==="fun")return w.tram?{key:"gw_walk_tram",args:[w.walk]}:{key:"gw_walk",args:[w.walk]};return{key:"gw_km",args:[w.km,w.compass]}}

/* (80 → 100 % · The map) Expert's time by tram or bus (minutes, rounded to 5): the wait plus the ride at the network's average speed */
function geoTransitMin(m){var R=GEO_WAY_RULES.transit;return Math.max(5,Math.round((R.wait_min+m/1000/R.kmh*60)/5)*5)}
/* the ring: the places to point at (each its arrow's angle on the phone), the wall's most important first (its level), then the nearest;
   never without a Verified facing. places [{id, rank (its level's), at}] -> [{id, angle}] */
function geoRing(site,places,max){var ok=site&&(site.verified===true||site.verified==="true");if(!ok)return[];
  return(places||[]).filter(function(p){return p.at}).map(function(p){return{id:p.id,rank:+p.rank||0,m:geoDistance(site,p.at),angle:geoWay(site,p.at).angle}}).sort(function(a,b){return a.rank-b.rank||a.m-b.m}).slice(0,max||GEO_WAY_RULES.ring_max).map(function(x){return{id:x.id,angle:x.angle}})}

/* ----- Go see it (M11) ----- */
/* the visitor's maps app: Settings' choice (ask, google, apple); Ask leaves the pick to the visitor (the sheet offers both) */
function geoMapsApp(pref){return GEO_WAY_RULES.apps.indexOf(pref)>=0?pref:"ask"}
/* the hand-off's URL: only the destination (five decimals, about a metre); app google | apple | geo. Never an origin, never the visitor's
   location (§5.6 rule 3) */
function geoMapsUrl(app,at){var t=GEO_WAY_RULES.url[app]||GEO_WAY_RULES.url.google,r=function(v){return String(Math.round(+v*1e5)/1e5)};return t.split("{lat}").join(r(at.lat)).split("{lon}").join(r(at.lon))}

/* ----- the static maps (M13, M14) ----- */
/* a spot's pixel on a map image: bbox [south, west, north, east], the image's w and h. -> {x, y, inside} */
function geoMapPx(bbox,w,h,lat,lon){var s=bbox[0],wv=bbox[1],n=bbox[2],e=bbox[3],x=(lon-wv)/(e-wv)*w,y=(n-lat)/(n-s)*h;return{x:x,y:y,inside:x>=0&&x<=w&&y>=0&&y<=h}}
