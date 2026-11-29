// The places' spots for the static maps (round 80 % · The map, M13, M14): each Lab place's spot today and its painted spot, from the
// Lab's own modules run as the page runs them (the georeference's fit). node hero/scripts/m13_spots.js -> JSON on stdout.
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', '..', 'lab_src', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {},
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js',
 'world/geo-osm-lab.js', 'world/geo-plan.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
console.log(vm.runInContext(`JSON.stringify({site:D.wall.geo.site,places:D.wall.pois.map(function(p){var t=placeTodaySpot(p);return t?{id:p.id,today:t,painted:placePaintedSpot(p)}:null}).filter(Boolean)})`, cx));
