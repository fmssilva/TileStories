// U-WC2-STUDY5 · the gallery-wall rule as a pure function (the spec for WorldArrangeRule v2, U-WC2-8f2). Study only, never src.
// Units: screen points; ppc = points per screen cm; k = screen cm per wall cm at the distance the set is composed.
// Pieces oldest -> newest: {a: aspect w/h, cm: real width (the author's size; a snapping piece: its place's)}.
// The hero (the first piece) stays where it is; every newer piece is added on the outside, alternating sides, so the ones
// already there never move unless the set gets tight (then, in this order: less air on top, more overlap, smaller small
// pieces, a smaller hero, and last the oldest non-hero piece goes back to the dock).
(function (root) {
  const P = {
    minCm: 3, cap: 10,                         // smallest piece on screen (long side) · at most
    ov0: 0.1, ovMax: 0.5, ovStep: 0.1,         // overlap, growing when tight
    tiers: [1, 0.8, 0.6],                      // hero · the second (second large) · the others: a share of its own real size, never above it
    frontCm: 10, layerCm: 5, layers: 3,        // the hero at 10 cm, the others at 15 / 20 cm, alternating
    gapPt: 8, airShare: 0.06,
    smallScales: [1, 0.85, 0.7, 0.55], heroScales: [1, 0.9, 0.8, 0.7],
  };
  const heroShare = n => n <= 1 ? 0.9 : n == 2 ? 0.62 : n == 3 ? 0.58 : n == 4 ? 0.55 : n <= 7 ? 0.5 : 0.45;

  function gallery(area, pieces, opt) {
    const o = Object.assign({}, P, opt || {});
    const all = pieces.map((p, i) => Object.assign({ i }, p));
    for (let n = Math.min(all.length, o.cap); n >= 1; n--) {
      // the newest n-1 others; a newcomer takes the freed slot of the piece that went back (slot = arrival mod room), so the rest stay put
      const others = all.slice(1).slice(-(n - 1) || all.length);
      const kept = n === 1 ? [all[0]] : [all[0]].concat(others.slice().sort((a, b) => (a.i - 1) % (n - 1) - (b.i - 1) % (n - 1)));
      for (const sh of o.heroScales)
        for (const pass of [[0.1, 0.2, 0.3], [0.4, 0.5]]) // up to 30 % before the small ones shrink; 40-50 % only when even the smallest don't fit
          for (const ss of o.smallScales)
            for (const ov of pass.filter(v => v >= o.ov0 - 1e-9 && v <= o.ovMax + 1e-9))
              for (const air of [o.airShare, 0]) {
              const L = compose(area, kept, { ov, air, sh, ss }, o);
              if (L) return Object.assign(L, { back: all.filter(p => !kept.includes(p)).map(p => p.i), overlap: Math.round(ov * 100), smallScale: ss, heroScale: sh });
            }
    }
    return null;
  }

  function compose(A, kept, s, o) {
    const n = kept.length, minPt = o.minCm * o.ppc, real = p => p.cm * o.k * o.ppc;
    const land = A.w > A.h * 1.1;
    // the hero: its real size × the hero step, at most its share of the area (height when upright, width when lying)
    const h0 = kept[0];
    let hw = real(h0) * s.sh, hh = hw / h0.a;
    const maxW = A.w * (land ? heroShare(n) : 0.9), maxH = A.h * (land ? 0.9 : heroShare(n));
    if (hw > maxW) { hw = maxW; hh = hw / h0.a; }
    if (hh > maxH) { hh = maxH; hw = hh * h0.a; }
    if (Math.max(hw, hh) < minPt) return null;
    const air = A.h * s.air;
    const cx = clamp((o.nearX ?? A.x + A.w / 2) - hw / 2, A.x, A.x + A.w - hw);
    // a snapped piece is the anchor: it is the hero, fixed on its place (the floats arrange round it)
    const hero = o.anchor ? Object.assign({ p: h0, tier: 0 }, o.anchor) : { p: h0, x: cx, y: A.y + air, w: hw, h: hh, tier: 0 };
    const out = [hero];
    // the others: wanted size, then placed outward row by row
    const want = (p, j) => {
      const tier = j === 0 ? o.tiers[1] : o.tiers[2];
      let w = real(p) * tier * s.ss;
      const long = q => Math.max(q, q / p.a);
      if (long(w) < minPt) w = p.a >= 1 ? minPt : minPt * p.a;   // the floor beats the shrink…
      if (w > real(p)) w = real(p);                               // …and the real size caps it (if even that is under the floor: too far, «come closer»)
      return { w, h: w / p.a, tier: j === 0 ? 1 : 2 };
    };
    const sats = kept.slice(1).map((p, j) => Object.assign({ p }, want(p, j)));
    if (sats.some(q => Math.max(q.w, q.h) < minPt - 0.5 && q.w >= real(q.p) - 0.5 && false)) return null;
    // no room on either side of a centred hero but room on one side if it moves over: it moves over (once, at the 2nd piece)
    if (!o.anchor && sats.length) {
      const w1 = sats[0].w, tuck = s.ov * w1;
      const l = hero.x - A.x + tuck, r = A.x + A.w - hero.x - hero.w + tuck;
      if (l < w1 && r < w1 && A.w - hero.w + tuck >= w1) hero.x = A.x + A.w - hero.w - (w1 - tuck) >= A.x ? A.x : hero.x;
    }
    // over the hero each side covers at most half the overlap share of the hero's width (both sides together: the share); over an anchor (a snapped piece) never past the base 10 %
    const heroTuck = w => Math.min(s.ov * w, (o.anchor ? o.ov0 : s.ov) * hero.w / 2);
    let y = hero.y, k = 0, guard = 0;
    while (k < sats.length && guard++ < 12) {
      const beside = y < hero.y + hero.h - 0.5 * minPt;
      const row = [];
      let L = beside ? hero.x : null, R = beside ? hero.x + hero.w : null, rowH = 0, side = 0;
      let prevL = beside ? hero : null, prevR = beside ? hero : null;
      while (k < sats.length) {
        const q = sats[k];
        let placed = null;
        if (!beside && row.length === 0) {
          // a full row: the first one centred under the hero's centre
          const yy = Math.max(y, hero.y + hero.h + o.gapPt - Math.min(s.ov * q.h, (o.anchor ? o.ov0 : s.ov) * hero.h));
          placed = { x: clamp(hero.x + hero.w / 2 - q.w / 2, A.x, A.x + A.w - q.w), y: yy };
          if (placed.x < A.x - 0.5 || placed.x + q.w > A.x + A.w + 0.5) placed = null;
          else { L = placed.x; R = placed.x + q.w; prevL = prevR = Object.assign({ w: q.w }, placed); }
        } else {
          // alternate sides; each one tucks over its inner neighbour by the overlap share of that neighbour's width (the hero: of its own)
          const yy = beside ? y : row[0].y;
          for (const sd of side % 2 === 0 ? [0, 1] : [1, 0]) {
            if (sd === 0) {
              const tuck = prevL === hero ? heroTuck(q.w) : s.ov * prevL.w;
              const x = L - q.w + tuck;
              if (x >= A.x - 0.5) { placed = { x, y: yy }; L = x; prevL = { w: q.w }; side = 1; break; }
            } else {
              const tuck = prevR === hero ? heroTuck(q.w) : s.ov * prevR.w;
              const x = R - tuck;
              if (x + q.w <= A.x + A.w + 0.5) { placed = { x, y: yy }; R = x + q.w; prevR = { w: q.w }; side = 0; break; }
            }
          }
        }
        if (!placed) break;
        const it = Object.assign({}, q, placed);
        row.push(it); out.push(it); rowH = Math.max(rowH, it.h); k++;
      }
      if (row.length === 0 && !beside) return null; // a full row with room for none
      y = (row.length ? Math.max(...row.map(r => r.y + r.h)) : hero.y + hero.h) + o.gapPt;
      if (beside && y < hero.y + hero.h) y = row.length ? y : hero.y + hero.h + o.gapPt;
    }
    if (k < sats.length) return null;
    if (out.some(r => r.y + r.h > A.y + A.h + 0.5)) return null;
    // what stays visible: a piece at the smallest size is never more than 30 % covered; a bigger one may go to 50 % (its uncovered long side >= 70 % of the smallest size)
    if (out.slice(1).some(r => Math.max(r.w, r.h) * (1 - s.ov) < 0.7 * minPt - 0.5)) return null;
    // the whole set centred in the area (toward its place across): it may glide as one block, never one piece against the others
    if (!o.anchor) {
      let x0 = Infinity, x1 = -Infinity, y0 = Infinity, y1 = -Infinity;
      for (const r of out) { x0 = Math.min(x0, r.x); x1 = Math.max(x1, r.x + r.w); y0 = Math.min(y0, r.y); y1 = Math.max(y1, r.y + r.h); }
      const near = o.nearX ?? A.x + A.w / 2;
      const dx = clamp(near - (x1 - x0) / 2, A.x, A.x + A.w - (x1 - x0)) - x0, dy = A.y + (A.h - (y1 - y0)) / 2 - y0;
      for (const r of out) { r.x += dx; r.y += dy; }
    }
    return {
      land, slots: out.map((r, j) => ({
        x: r.x, y: r.y, w: r.w, h: r.h, i: r.p.i, tier: r.tier,
        depthCm: j === 0 ? (o.anchor ? 1 : o.frontCm) : o.frontCm + o.layerCm * (1 + ((j - 1) % (o.layers - 1))),
        longCm: Math.max(r.w, r.h) / o.ppc, under: Math.max(r.w, r.h) < minPt - 0.5,
      })),
    };
  }

  const clamp = (v, lo, hi) => hi < lo ? lo : Math.max(lo, Math.min(hi, v));
  root.Gallery = { gallery, P, heroShare };
  if (typeof module !== 'undefined') module.exports = root.Gallery;
})(typeof window !== 'undefined' ? window : globalThis);
