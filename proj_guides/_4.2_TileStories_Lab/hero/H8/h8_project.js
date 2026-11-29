// H8 step 3: the massing's corners through the painter's eye: each corner (latitude, longitude, its height above the ground) projected by
// the wall's own georeference (lab_src/src/world/geo-plan.js geoToWall: the along-river line, the strip camera, the warp), as the page runs
// it, into the wall's units (x, y on the plane) and its distance inland d (the depth order: a corner nearer the river hides one behind it).
// This is the strip camera as a vertex transform (Unity: StripCameraProjection, the same math in a Shader Graph custom function).
//   node h8_project.js   (reads source/massing_geo.json, writes source/massing_wall.json)
const fs = require('fs'), path = require('path'), vm = require('vm');
const SRC = path.join(__dirname, '..', '..', 'lab_src', 'src');
const cx = { console, on() {}, emit() {}, pipe(n, v) { return v }, T(en, pt) { return { en, pt } }, G: {},
  TAud(by) { const w = {}; Object.keys(by).forEach(a => Object.keys(by[a]).forEach(l => { w[l + '|' + a] = by[a][l] })); return w } };
cx.UI = new Proxy({}, { get: (o, k) => ({ en: String(k), pt: String(k) }) });
vm.createContext(cx);
['core/state.js', 'core/effects.js', 'core/media.js', 'core/content.js', 'world/places.js', 'world/wall-moments.js', 'world/moment-plan.js', 'world/time-plan.js',
 'world/geo-osm-lab.js', 'world/geo-plan.js'].forEach(f => vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), cx, { filename: f }));
const M = JSON.parse(fs.readFileSync(path.join(__dirname, 'source', 'massing_geo.json'), 'utf8'));
cx.M = M;
const out = vm.runInContext(`(function(){var F=geoNow(),g=D.wall.geo;return M.verts.map(function(v){var sd=geoSD(g,v[0],v[1]),z=geoTerrain(g,sd.d)+v[2],w=geoToWall(v[0],v[1],z,F);
  return[Math.round(w.x*100)/100,Math.round(w.y*100)/100,Math.round(sd.d*10)/10]})})()`, cx);
const plane = vm.runInContext('D.wall.plane', cx), fit = vm.runInContext('geoNow().median_m', cx);
fs.writeFileSync(path.join(__dirname, 'source', 'massing_wall.json'), JSON.stringify({ source: M.source, plane, fit_median_m: fit, verts: out, faces: M.faces }));
const inside = out.filter(v => v[0] >= 0 && v[0] <= plane.w && v[1] >= 0 && v[1] <= plane.h).length;
console.log('[H8] ' + out.length + ' corners projected, ' + inside + ' inside the plane ' + plane.w + ' x ' + plane.h + ' (the fit: median ' + fit + ' m)');
