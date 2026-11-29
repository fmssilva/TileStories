// test14r (Node, about 2 s): node tests/test14r.js -> PASS/FAIL per check. Round 80 % · The map (calls 178, 199; study _4.10 M9-M11, M13,
// M14, §5.6): the pure rules of world/geo-way-plan.js and the card's story pick of world/story-shelf-plan.js, run as the page runs them
// (one context: core/state.js, core/effects.js, core/media.js, core/content.js, world/places.js, world/time-plan.js, world/geo-osm-lab.js,
// world/geo-plan.js, world/geo-way-plan.js, world/story-shelf-plan.js), on the Lab wall's real georeference and places.
// [bearing]  geoDistance / geoBearing against values worked out by hand with the spherical law of cosines (another formula): the museum to
//            the Igreja de São Paulo 3353 m at 235.8°, the Praça do Comércio's arch to the Belém tower 7145 m at 254.7°, the museum to the
//            São Pedro de Alcântara convent 2976 m at 248.3° (within 3 m and 0.2°);
// [facing]   a facing not verified hides the arrow (show false, its why); verified, the arrow turns by the bearing minus the facing, rounded
//            to 5°; a facing changed turns it by as much;
// [url]      the maps URL carries only the destination: Google's and Apple's have no origin and no other parameter than the destination
//            and the walking mode; five decimals; the app is Ask unless Settings picks Google or Apple;
// [words]    Fun's distance is a walk in minutes (and past 30 minutes "or a tram ride"), never km; Expert's the km and the compass word;
// [here]     You are here: the Lab's museum lies past the wall's right end, about 3 km from the shore's east end; a site inside the
//            plane is placed on the painting;
// [mappx]    a spot's pixel on a static map: the box's corners at the image's corners, its middle at the middle;
// [pick]     the card's Stories: the place's own first, then the ones passing through; unheard before heard; the nearest first; 3 shown,
//            the rest counted for More stories.
// MUTATE=1 (or a list: bearing, facing, url, words, here, mappx, pick): latitude and longitude swapped in the bearing; the verified check
//   off; the origin added to the URL; Fun reads km; the site's end ignored; the map's y not flipped; the pick unsorted. Each turns its
//   checks red.
const fs = require('fs'), path = require('path'), vm = require('vm');
let fails = 0; const ok = (name, cond, info) => { if (!cond) fails++; console.log((cond ? 'PASS ' : 'FAIL ') + name + (info !== undefined && !cond ? '  ' + JSON.stringify(info).slice(0, 900) : '')); };
const MUT = process.env.MUTATE ? (process.env.MUTATE === '1' ? ['bearing', 'facing', 'url', 'words', 'here', 'mappx', 'pick'] : process.env.MUTATE.split(',')) : [];
const SRC = path.join(__dirname, '..', 'src');
const mut = (k, s, a, b, why) => { if (!MUT.includes(k)) return s; if (s.indexOf(a) < 0) throw new Error('MUTATE ' + k + ': no ' + a); console.log('MUTATION: ' + why); return s.split(a).join(b) };
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {},
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
const load = (f, m) => { let s = fs.readFileSync(path.join(SRC, f), 'utf8'); if (m) s = m(s); vm.runInContext(s, cx, { filename: f }) };
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js', 'world/geo-osm-lab.js'].forEach(f => load(f));
load('world/geo-plan.js', s => mut('bearing', s, 'var r=Math.PI/180,y=Math.sin((b.lon-a.lon)*r)', 'var r=Math.PI/180,y=Math.sin((b.lat-a.lat)*r)', 'the bearing mixes latitude into the east'));
load('world/geo-way-plan.js', s => {
  s = mut('facing', s, 'ok=site.verified===true||site.verified==="true"', 'ok=true', 'the verified check off');
  s = mut('url', s, 'google:"https://www.google.com/maps/dir/?api=1&destination=', 'google:"https://www.google.com/maps/dir/?api=1&origin=My+Location&destination=', 'the origin added to the URL');
  s = mut('words', s, 'if(aud==="fun")return w.tram', 'if(aud==="nobody")return w.tram', 'Fun reads km');
  s = mut('here', s, 'if(v.inside)return{x:v.x,y:v.y,inside:true,end:"",past_m:0};', 'return{x:v.x,y:v.y,inside:true,end:"",past_m:0};', 'the site\'s end ignored');
  s = mut('mappx', s, 'y=(n-lat)/(n-s)*h', 'y=(lat-s)/(n-s)*h', 'the map\'s y not flipped');
  return s });
load('world/story-shelf-plan.js', s => mut('pick', s, 'L0.sort(function(a,b){return(a.own?0:1)-(b.own?0:1)||(a.heard?1:0)-(b.heard?1:0)||(+a.dx||0)-(+b.dx||0)});', '', 'the pick unsorted'));
const J = src => JSON.parse(vm.runInContext('JSON.stringify(' + src + ')', cx));

// ---------- [bearing] ----------
const pairs = J(`[[{lat:38.7249,lon:-9.1135},{lat:38.70796,lon:-9.14547}],[{lat:38.7086,lon:-9.1366},{lat:38.6916,lon:-9.2160}],[{lat:38.7249,lon:-9.1135},{lat:38.71501,lon:-9.14537}]].map(function(p){return[geoDistance(p[0],p[1]),geoBearing(p[0],p[1])]})`);
const want = [[3353, 235.8], [7145, 254.7], [2976, 248.3]];
ok('[bearing] distances and bearings match the hand-worked values (within 3 m and 0.2°): the museum to São Paulo 3353 m 235.8°, the arch to Belém 7145 m 254.7°, the museum to Alcântara 2976 m 248.3°',
  pairs.every((p, i) => Math.abs(p[0] - want[i][0]) <= 3 && Math.abs(p[1] - want[i][1]) <= 0.2), { pairs, want });

// ---------- [facing] ----------
const f = J(`(function(){var s={lat:38.7249,lon:-9.1135,facing_deg:205,verified:false},at={lat:38.70796,lon:-9.14547},a=geoWay(s,at,{aud:"expert"});s.verified=true;var b=geoWay(s,at,{aud:"expert"});s.facing_deg=185;var c=geoWay(s,at,{aud:"expert"});s.verified="true";var d=geoWay(s,at,{aud:"expert"});return{a:a,b:b,c:c,d:d}})()`);
ok('[facing] a facing not verified hides the arrow (show false, its why); verified it turns by the bearing minus the facing (236 − 205 → 30°), rounded to 5°; a facing 20° less turns it 20° more',
  f.a.show === false && /not verified/.test(f.a.why) && f.b.show === true && f.b.angle === 30 && f.c.angle === 50 && f.d.show === true && f.a.m === 3353, f);

// ---------- [url] ----------
const u = J(`{g:geoMapsUrl("google",{lat:38.707541234,lon:-9.1468}),a:geoMapsUrl("apple",{lat:38.70754,lon:-9.1468}),x:geoMapsUrl("waze",{lat:1,lon:2}),apps:[geoMapsApp(undefined),geoMapsApp("google"),geoMapsApp("apple"),geoMapsApp("bing")]}`);
const qs = s => s.split('?')[1].split('&').map(x => x.split('=')[0]).sort().join();
ok('[url] only the destination: Google\'s parameters api, destination, travelmode (no origin); Apple\'s daddr and dirflg; five decimals; Ask unless Settings picks Google or Apple',
  qs(u.g) === 'api,destination,travelmode' && /destination=38\.70754,-9\.1468&/.test(u.g) && qs(u.a) === 'daddr,dirflg' && !/origin|saddr|ll=/.test(u.g + u.a) && /google\.com/.test(u.x) && u.apps.join() === 'ask,google,apple,ask', u);

// ---------- [words] ----------
const w = J(`(function(){var s={lat:38.7249,lon:-9.1135,facing_deg:205,verified:true},near={lat:38.7230,lon:-9.1160},far={lat:38.70796,lon:-9.14547},n=geoWay(s,near),fr=geoWay(s,far);
  return{fn:geoWayWords(n,"fun"),ff:geoWayWords(fr,"fun"),ef:geoWayWords(fr,"expert"),n:n,f:fr}})()`);
ok('[words] Fun: a walk in minutes (a short one: gw_walk; past 30 minutes: gw_walk_tram), never km; Expert: the km (3.4) and the compass word (south-west)',
  w.fn.key === 'gw_walk' && w.n.walk <= 30 && w.ff.key === 'gw_walk_tram' && w.ff.args[0] === w.f.walk && w.f.walk > 30 && w.ef.key === 'gw_km' && w.ef.args[0] === 3.4 && w.ef.args[1] === 'south-west', w);

// ---------- [here] ----------
const h = J(`(function(){var F=geoNow(),a=geoSitePlace(F),g=JSON.parse(JSON.stringify(D.wall.geo)),p=D.wall.geo.points[0];g.site.lat=p.at.lat;g.site.lon=p.at.lon;var b=geoSitePlace(F,g);return{a:a,b:b}})()`);
ok('[here] the Lab\'s museum lies past the wall\'s right end (about 3 km from the shore\'s east end), held at the plane\'s edge; a site on a control point is placed on the painting',
  h.a.inside === false && h.a.end === 'right' && h.a.past_m > 2500 && h.a.past_m < 3500 && h.a.x === 640 && h.b.inside === true && h.b.end === '', h);

// ---------- [mappx] ----------
const m = J(`(function(){var b=[38.7,-9.2,38.8,-9.1];return[geoMapPx(b,1000,800,38.8,-9.2),geoMapPx(b,1000,800,38.7,-9.1),geoMapPx(b,1000,800,38.75,-9.15),geoMapPx(b,1000,800,38.9,-9.15)]})()`);
const near = (a, b) => Math.abs(a - b) < 1e-6;
ok('[mappx] the box\'s north-west corner at (0, 0), its south-east at (w, h), its middle at the middle; a spot north of the box is outside',
  near(m[0].x, 0) && near(m[0].y, 0) && near(m[1].x, 1000) && near(m[1].y, 800) && near(m[2].x, 500) && near(m[2].y, 400) && m[3].inside === false, m);

// ---------- [pick] ----------
const pk = J(`storyCardPick([{id:"pass_far",own:false,dx:300,heard:false},{id:"own_heard",own:true,dx:0,heard:true},{id:"pass_near",own:false,dx:20,heard:false},{id:"own_new",own:true,dx:0,heard:false},{id:"pass_heard",own:false,dx:5,heard:true}])`);
ok('[pick] the card\'s Stories: the place\'s own first (unheard before heard), then the ones passing through, the nearest first; 3 shown, 2 left for More stories',
  pk.ids.join() === 'own_new,own_heard,pass_near' && pk.more === 2, pk);

MUT.forEach(k => console.log('MUTATION: ' + k));
console.log(fails ? 'FAILED ' + fails : 'ALL PASS');
process.exit(fails ? 1 : 0);
