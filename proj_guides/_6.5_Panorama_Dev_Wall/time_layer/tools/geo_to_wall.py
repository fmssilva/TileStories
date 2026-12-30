"""Geo (lon, lat) -> panel frame (x, y cm) for the Grande Panorama, fitted on wall POIs matched to Wikidata.

The painting is not a map (_4.10): x follows the order along the river, y mixes distance inland and height.
So: x = monotone PCHIP of s (metres along today's riverfront from Algés), y = linear in log(distance inland).
Places beyond the fit go to bands outside the panel instead of being forced onto it:
  sky   : more than DEEP_M inland  -> above the panel top (y < 0), ordered by distance
  river : on the water or the south bank (d < 0)  -> below the panel bottom (y > 114)
  edge  : beyond the wall's west or east end      -> pinned at the end, with the distance in km
"""
import json, sys
import numpy as np
from scipy.interpolate import PchipInterpolator
sys.path.insert(0, "/home/claude/scripts")
from match_wall_wikidata import along, SHORE, CUM, to_xy   # same shoreline polyline
SH_LON = np.array([p[0] for p in SHORE])   # increasing west -> east (checked below)
assert np.all(np.diff(SH_LON) > 0)

H_CM = 114.0
DEEP_M = 1500.0          # ASSUNÇÃO: deeper than this, the painting shows no ground (only the skyline)
REJECT_FIT = {122, 189}  # reviewed: today's Mercado da Ribeira is not the 1700 market; the Pombeiro palace matched is another building


def load_pairs():
    O = json.load(open("/home/claude/time/wall_wd_match.json"))
    P = [o for o in O if o["match"] and o["site_id"] not in REJECT_FIT and "successor" not in o["match_rule"]]
    return P


def isotonic(y, w=None):
    """Pool-adjacent-violators, increasing."""
    y = list(map(float, y)); w = [1.0] * len(y) if w is None else list(w)
    blocks = [[y[i], w[i], 1] for i in range(len(y))]
    i = 0
    while i < len(blocks) - 1:
        if blocks[i][0] > blocks[i + 1][0]:
            a, b = blocks[i], blocks[i + 1]
            blocks[i] = [(a[0] * a[1] + b[0] * b[1]) / (a[1] + b[1]), a[1] + b[1], a[2] + b[2]]; del blocks[i + 1]; i = max(i - 1, 0)
        else:
            i += 1
    out = []
    for v, _, n in blocks: out += [v] * n
    return np.array(out)


class Fit:
    def __init__(self, pairs):
        s = np.array([p["match"]["s"] for p in pairs]); x = np.array([p["panel_x"] for p in pairs])
        d = np.array([p["match"]["d"] for p in pairs]); y = np.array([p["panel_y"] for p in pairs])
        o = np.argsort(x); s, x, d, y = s[o], x[o], d[o], y[o]
        s_iso = isotonic(s)                       # s must grow with x
        ks, kx = [], []
        for v in np.unique(s_iso):                # one knot per pooled block
            m = s_iso == v; ks.append(v); kx.append(x[m].mean())
        self.ks, self.kx = np.array(ks), np.array(kx)
        self.fx = PchipInterpolator(self.ks, self.kx, extrapolate=False)
        L = np.log(np.clip(d, 30, None)); A = np.vstack([L, np.ones_like(L)]).T
        self.cy, *_ = np.linalg.lstsq(A, y, rcond=None)
        self.s_min, self.s_max = self.ks[0], self.ks[-1]

    def project(self, lon, lat):
        s, d = along(lon, lat); s, d = float(s), float(d)
        if d > DEEP_M or d < -150:   # deep inland or across the water: place it on the same meridian (straight north / south of the shore)
            if lon > SH_LON[-1]:
                ex, ey = to_xy(*SHORE[-1]); px, py = to_xy(lon, lat)
                return dict(band="edge_east", x=None, y=H_CM / 2, km_beyond=round(float(np.hypot(px - ex, py - ey)) / 1000, 1), s=s, d=d)
            s = float(np.interp(lon, SH_LON, CUM))
        if s < self.s_min - 300: return dict(band="edge_west", x=0.0, y=H_CM / 2, km_beyond=round((self.s_min - s) / 1000, 1), s=s, d=d)
        if s > self.s_max + 300: return dict(band="edge_east", x=None, y=H_CM / 2, km_beyond=round((s - self.s_max) / 1000, 1), s=s, d=d)
        x = float(self.fx(np.clip(s, self.s_min, self.s_max)))
        if d < -150: return dict(band="river", x=x, y=H_CM + min(30.0, 5 + abs(d) / 200), s=s, d=d)   # south bank / water: below the panel
        if d > DEEP_M: return dict(band="sky", x=x, y=-min(40.0, 5 + 10 * np.log2(d / DEEP_M)), s=s, d=d)
        y = float(np.clip(self.cy[0] * np.log(max(d, 30)) + self.cy[1], 2, H_CM - 2))
        return dict(band="wall", x=x, y=y, s=s, d=d)


def loo(pairs):
    rx, ry = [], []
    for i in range(len(pairs)):
        f = Fit(pairs[:i] + pairs[i + 1:]); p = pairs[i]
        r = f.project(p["match"]["lon"], p["match"]["lat"])
        if r["band"] == "wall": rx.append(r["x"] - p["panel_x"]); ry.append(r["y"] - p["panel_y"])
    return np.array(rx), np.array(ry)


if __name__ == "__main__":
    P = load_pairs(); f = Fit(P)
    rx, ry = loo(P)
    print("pairs", len(P), "knots", len(f.ks), "y = %.2f*ln(d)+%.1f" % tuple(f.cy))
    print("LOO x: median |r| %.0f cm, p90 %.0f, max %.0f (n=%d)" % (np.median(abs(rx)), np.percentile(abs(rx), 90), abs(rx).max(), len(rx)))
    print("LOO y: median |r| %.0f cm, p90 %.0f, max %.0f" % (np.median(abs(ry)), np.percentile(abs(ry), 90), abs(ry).max()))
    print("panel width 2393 cm -> x error as share of width: median %.1f%%" % float(100 * np.median(abs(rx)) / 2393))
