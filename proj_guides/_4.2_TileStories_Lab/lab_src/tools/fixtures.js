// The hosts' fixtures (round P9.3, study _4.4 §9.5): node tools/fixtures.js -> assets/fixtures/ (committed, small). Lab only: each Wall
// Life host is tested with a small file made here from the wall's own photo, so the hosts never wait on the hero assets. Drawn in the
// installed Edge over the Lab's server (tests/pw.js; the photo read back from a canvas needs http), one heavy run (take the lock first).
//   quay_living_2s.mp4      a 2 s stacked-alpha H.264 MP4 (colour on top, matte below, 420 x 124 each half, 24 fps): the quay crop
//                           (photo x 380-800, y 760-883) whose water ripples and returns, frame 0 the wall; recorded by the browser's
//                           H.264 encoder (MediaRecorder, video/mp4;codecs=avc1): this computer has no ffmpeg with H.264
//   palace_far.png, palace_near.png   two depth layers of the palace front crop (photo x 560-1000, y 560-780): the far one whole,
//                           the near one the quay and its figures below 55 %, feathered
//   carriage_cycle.png      a 3-frame wobble of the carriage at the left (photo x 40-140, y 660-705), side by side, feathered
//   carriage_cover.png      the carriage's cover patch (round P9.4): its place (photo x 40-140, y 660-705) with the figure taken out,
//                           the plain quay tile just right of it (x 160-260) laid over it under the cycle's own feather, so the
//                           painted carriage is never seen twice while the cycle travels
//   arch_fall.glb           the framework's arch (assets/media/azulejo_arch.glb) with an animation clip "fall" (2.5 s: it drops, tips and
//                           sinks), written by three.js's GLTFExporter
const fs = require('fs'), path = require('path');
const { chromium, labUrl } = require('../tests/pw');
const OUT = path.join(__dirname, '..', 'assets', 'fixtures');
// node tools/fixtures.js [name ...]: only the fixtures named (quay_living_2s, palace_layers, carriage_cycle, carriage_cover, arch_fall)
const ONLY = process.argv.slice(2), want = n => !ONLY.length || ONLY.includes(n);
(async () => {
  fs.mkdirSync(OUT, { recursive: true });
  const b = await chromium.launch({ executablePath: 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe' });
  const p = await b.newPage();
  await p.goto(labUrl('').replace('tilestories-lab.html', 'assets/wall/lisbon_1755.jpg'));
  const put = (name, b64) => { fs.writeFileSync(path.join(OUT, name), Buffer.from(b64, 'base64')); console.log(name, fs.statSync(path.join(OUT, name)).size, 'bytes'); };
  // the photo, same origin
  await p.evaluate(() => new Promise(res => { window.IMG = new Image(); IMG.onload = res; IMG.src = location.href; }));
  // ----- the living panel: 2 s, 24 fps, stacked alpha -----
  if (want('quay_living_2s')) { const mp4 = await p.evaluate(() => new Promise((res, rej) => {
    const W = 420, H = 124, sx = 380, sy = 760, cv = document.createElement('canvas'); cv.width = W; cv.height = H * 2;
    const x = cv.getContext('2d'), src = document.createElement('canvas'); src.width = W; src.height = H; src.getContext('2d').drawImage(IMG, sx, sy, W, H, 0, 0, W, H);
    const draw = t => { // t 0..2 s: the water (below 40 %) ripples sideways and returns; frame 0 and the last frame are the wall
      const k = Math.sin(Math.PI * t / 2), y0 = Math.round(H * 0.4);
      x.clearRect(0, 0, W, H * 2); x.drawImage(src, 0, 0, W, y0, 0, 0, W, y0);
      for (let y = y0; y < H; y++) { const d = 2.2 * k * Math.sin(2 * Math.PI * (y / 9 + t / 2)); x.drawImage(src, 0, y, W, 1, d, y, W, 1); }
      // the matte below: white where it moves (the water), feathered at its top and its sides
      for (let y = 0; y < H; y++) { const a = Math.max(0, Math.min(1, (y - y0 + 6) / 12)); const g = x.createLinearGradient(0, 0, W, 0);
        g.addColorStop(0, 'rgba(255,255,255,0)'); g.addColorStop(0.06, `rgba(255,255,255,${a})`); g.addColorStop(0.94, `rgba(255,255,255,${a})`); g.addColorStop(1, 'rgba(255,255,255,0)');
        x.fillStyle = '#000'; x.fillRect(0, H + y, W, 1); x.fillStyle = g; x.fillRect(0, H + y, W, 1); } };
    draw(0);
    const st = cv.captureStream(24), mr = new MediaRecorder(st, { mimeType: 'video/mp4;codecs=avc1.42E01E', videoBitsPerSecond: 1500000 }), parts = [];
    mr.ondataavailable = e => parts.push(e.data); mr.onerror = rej;
    mr.onstop = () => { const fr = new FileReader(); fr.onload = () => res(fr.result.split(',')[1]); fr.readAsDataURL(new Blob(parts, { type: 'video/mp4' })); };
    const t0 = performance.now(); mr.start();
    (function f() { const t = (performance.now() - t0) / 1000; draw(Math.min(2, t)); if (t < 2.05) requestAnimationFrame(f); else setTimeout(() => mr.stop(), 60); })();
  }));
  put('quay_living_2s.mp4', mp4); }
  // ----- the depth layers -----
  if (want('palace_layers')) { const layers = await p.evaluate(() => {
    const W = 440, H = 220, cv = document.createElement('canvas'); cv.width = W; cv.height = H; const x = cv.getContext('2d'), out = [];
    x.drawImage(IMG, 560, 560, W, H, 0, 0, W, H); out.push(cv.toDataURL('image/png').split(',')[1]);
    x.clearRect(0, 0, W, H); x.drawImage(IMG, 560, 560, W, H, 0, 0, W, H); x.globalCompositeOperation = 'destination-in';
    const g = x.createLinearGradient(0, 0, 0, H); g.addColorStop(0, 'rgba(0,0,0,0)'); g.addColorStop(0.5, 'rgba(0,0,0,0)'); g.addColorStop(0.6, 'rgba(0,0,0,1)'); g.addColorStop(1, 'rgba(0,0,0,1)');
    x.fillStyle = g; x.fillRect(0, 0, W, H); out.push(cv.toDataURL('image/png').split(',')[1]); return out;
  });
  put('palace_far.png', layers[0]); put('palace_near.png', layers[1]); }
  // ----- the carriage's 3-frame wobble -----
  if (want('carriage_cycle')) { const sheet = await p.evaluate(() => {
    const w = 100, h = 45, cv = document.createElement('canvas'); cv.width = w * 3; cv.height = h; const x = cv.getContext('2d');
    [[0, 0, 0], [0, -1.5, 0.04], [0, -0.5, -0.03]].forEach((f, i) => { const o = document.createElement('canvas'); o.width = w; o.height = h; const y = o.getContext('2d');
      y.translate(w / 2, h); y.transform(1, 0, f[2], 1, 0, 0); y.translate(-w / 2, -h + f[1]); y.drawImage(IMG, 40, 660, w, h, 0, 0, w, h);
      y.setTransform(1, 0, 0, 1, 0, 0); y.globalCompositeOperation = 'destination-in'; const g = y.createRadialGradient(w / 2, h * 0.6, h * 0.25, w / 2, h * 0.6, w * 0.52);
      g.addColorStop(0, 'rgba(0,0,0,1)'); g.addColorStop(1, 'rgba(0,0,0,0)'); y.fillStyle = g; y.fillRect(0, 0, w, h); x.drawImage(o, i * w, 0); });
    return cv.toDataURL('image/png').split(',')[1];
  });
  put('carriage_cycle.png', sheet); }
  // ----- the carriage's cover patch: the plain quay beside its place laid over it, under the cycle's feather -----
  if (want('carriage_cover')) { const cover = await p.evaluate(() => {
    const w = 100, h = 45, cv = document.createElement('canvas'); cv.width = w; cv.height = h; const x = cv.getContext('2d');
    // the place itself, then the plain quay tile just right of it (photo x 160-260, the same rows) laid over it, its seam softened
    x.drawImage(IMG, 40, 660, w, h, 0, 0, w, h);
    const o = document.createElement('canvas'); o.width = w; o.height = h; const y = o.getContext('2d'); y.filter = 'blur(0.6px)'; y.drawImage(IMG, 160, 660, w, h, 0, 0, w, h); y.filter = 'none';
    y.globalCompositeOperation = 'destination-in'; const g = y.createRadialGradient(w / 2, h * 0.6, h * 0.6, w / 2, h * 0.6, w * 0.62);
    g.addColorStop(0, 'rgba(0,0,0,1)'); g.addColorStop(1, 'rgba(0,0,0,0)'); y.fillStyle = g; y.fillRect(0, 0, w, h); x.drawImage(o, 0, 0);
    return cv.toDataURL('image/png').split(',')[1];
  });
  put('carriage_cover.png', cover); }
  // ----- the arch with a clip -----
  if (want('arch_fall')) { const glb = await p.evaluate(async () => {
    const T = await import('https://cdn.jsdelivr.net/npm/three@0.160.0/+esm'), G = (await import('https://cdn.jsdelivr.net/npm/three@0.160.0/examples/jsm/loaders/GLTFLoader.js/+esm')).GLTFLoader,
      E = (await import('https://cdn.jsdelivr.net/npm/three@0.160.0/examples/jsm/exporters/GLTFExporter.js/+esm')).GLTFExporter;
    const buf = await (await fetch(location.href.replace('assets/wall/lisbon_1755.jpg', 'assets/media/azulejo_arch.glb'))).arrayBuffer();
    const g = await new Promise((res, rej) => new G().parse(buf, '', res, rej)), root = new T.Group(); root.name = 'fall_root'; const m = g.scene; m.name = 'arch'; root.add(m);
    const box = new T.Box3().setFromObject(m), h = box.getSize(new T.Vector3()).y, ts = [0, 0.5, 1, 1.5, 2, 2.5];
    const p0 = m.position.clone(), q0 = m.quaternion.clone(), pos = []; ts.forEach(t => { const k = Math.min(1, t / 2); pos.push(p0.x, p0.y - k * k * h * 0.9, p0.z); });
    const rot = []; ts.forEach(t => { const k = Math.min(1, t / 2), q = q0.clone().multiply(new T.Quaternion().setFromEuler(new T.Euler(0, 0, -0.35 * k * k))); rot.push(q.x, q.y, q.z, q.w); });
    const clip = new T.AnimationClip('fall', 2.5, [new T.VectorKeyframeTrack('arch.position', ts, pos), new T.QuaternionKeyframeTrack('arch.quaternion', ts, rot)]);
    const out = await new Promise((res, rej) => new E().parse(root, res, rej, { binary: true, animations: [clip] }));
    let s = ''; const u = new Uint8Array(out); for (let i = 0; i < u.length; i += 32768) s += String.fromCharCode.apply(null, u.subarray(i, i + 32768)); return btoa(s);
  });
  put('arch_fall.glb', glb); }
  await b.close();
})().catch(e => { console.log('FAILED', e.message); process.exit(1); });
