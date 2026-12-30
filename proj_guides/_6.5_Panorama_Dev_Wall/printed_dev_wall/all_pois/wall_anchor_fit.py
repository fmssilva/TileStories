#!/usr/bin/env python3
"""wall_anchor_fit.py: from a few hand-placed points on one printed poster to every POI's position.

Why: every POI already has its position on the poster (face cm, panorama_all_pois.json). What is unknown is WHERE the poster is
(in the Immersal map / Unity world). Place 3+ known points by hand (best: the poster's 4 corners), fit the poster's pose, and every
POI follows. The fit's residuals say how good the hand placement and the print are.

Needs only Python 3 + numpy (no scipy).

Input (anchors JSON):
{
  "face": "print_v2_a",
  "mode": "world",            # "world": points in Unity/map metres (x, y, z), e.g. read from the Editor on the map's point cloud
                               # "poster": tape measures on the poster in cm (x right, y down from the top-left corner), to check the print
  "points": [
    {"ref": "corner_tl", "x": 0.512, "y": 1.803, "z": 2.004},
    {"ref": "corner_tr", ...}, {"ref": "corner_bl", ...}, {"ref": "corner_br", ...},
    {"ref": "torre_de_belem", ...}            # optional check points: any POI id on that face
  ]
}
corner refs: corner_tl, corner_tr, corner_bl, corner_br (the printed image's corners, not the paper's).

Output: the fit (pose or 2D affine), residual per point (cm), and every POI on that face with its fitted position.
Usage:
  python wall_anchor_fit.py panorama_all_pois.json anchors.json [-o fitted.json]
"""
import json, sys, math, argparse
import numpy as np


def face_points(allp, face_id):
    face = next(f for f in allp["meta"]["faces"] if f["id"] == face_id)
    W, H = face["printed_w_cm"], face["h_cm"]
    ref = {"corner_tl": (0.0, 0.0), "corner_tr": (W, 0.0), "corner_bl": (0.0, H), "corner_br": (W, H)}
    pois = [p for p in allp["pois"] if p["face"] == face_id]
    for p in pois: ref[p["id"]] = (p["face_cm"]["cx"], p["face_cm"]["cy"])
    return face, ref, pois


def local_m(xy_cm):          # face cm -> the face's own metres (WallFaceRule: x along, y = -down, z = 0)
    x, y = xy_cm
    return np.array([x / 100.0, -y / 100.0, 0.0])


def umeyama(src, dst, with_scale=True):
    """Similarity dst ~ s R src + t (least squares; Umeyama 1991)."""
    mu_s, mu_d = src.mean(0), dst.mean(0)
    S, D = src - mu_s, dst - mu_d
    C = D.T @ S / len(src)
    U, sig, Vt = np.linalg.svd(C)
    E = np.eye(3)
    if np.linalg.det(U) * np.linalg.det(Vt) < 0: E[2, 2] = -1
    R = U @ E @ Vt
    var = (S ** 2).sum() / len(src)
    s = (sig * np.diag(E)).sum() / var if with_scale else 1.0
    t = mu_d - s * R @ mu_s
    return s, R, t


def quat(R):
    w = math.sqrt(max(0, 1 + R[0, 0] + R[1, 1] + R[2, 2])) / 2
    x = math.copysign(math.sqrt(max(0, 1 + R[0, 0] - R[1, 1] - R[2, 2])) / 2, R[2, 1] - R[1, 2])
    y = math.copysign(math.sqrt(max(0, 1 - R[0, 0] + R[1, 1] - R[2, 2])) / 2, R[0, 2] - R[2, 0])
    z = math.copysign(math.sqrt(max(0, 1 - R[0, 0] - R[1, 1] + R[2, 2])) / 2, R[1, 0] - R[0, 1])
    return [round(v, 6) for v in (x, y, z, w)]


def fit_world(face, ref, pois, pts):
    known = [p for p in pts if p["ref"] in ref]
    if len(known) < 3: sys.exit("need at least 3 points with a known ref (corners or POI ids on this face)")
    src = np.array([local_m(ref[p["ref"]]) for p in known]); dst = np.array([[p["x"], p["y"], p["z"]] for p in known])
    s, R, t = umeyama(src, dst, True)
    res = [dict(ref=p["ref"], error_cm=round(float(np.linalg.norm(s * R @ a + t - b)) * 100, 2)) for p, a, b in zip(known, src, dst)]
    rms = math.sqrt(sum(r["error_cm"] ** 2 for r in res) / len(res))
    normal = R @ np.array([0, 0, 1.0])
    out = dict(face=face["id"], mode="world",
               pose=dict(top_left=[round(float(v), 4) for v in t], rotation_quat_xyzw=quat(R), rotation_matrix=np.round(R, 6).tolist(),
                         normal=[round(float(v), 4) for v in normal], scale=round(float(s), 4)),
               checks=dict(rms_cm=round(rms, 2), max_cm=max(r["error_cm"] for r in res), residuals=res,
                           scale_note="scale 1.000 = the poster is true to size; |scale-1| > 0.02 = the placement or the print is off"),
               pois=[dict(id=p["id"], name_pt=p["name_pt"], level_key=p["level_key"], category=p["category"],
                          world=[round(float(v), 4) for v in (s * R @ local_m(ref[p["id"]]) + t)]) for p in pois])
    return out


def fit_poster(face, ref, pois, pts):
    known = [p for p in pts if p["ref"] in ref]
    if len(known) < 3: sys.exit("need at least 3 points with a known ref")
    A = np.array([[*ref[p["ref"]], 1.0] for p in known]); B = np.array([[p["x"], p["y"]] for p in known])
    M, *_ = np.linalg.lstsq(A, B, rcond=None)              # 2D affine: printed cm -> measured cm
    pred = A @ M
    res = [dict(ref=p["ref"], error_cm=round(float(np.linalg.norm(a - b)), 2)) for p, a, b in zip(known, pred, B)]
    sx, sy = np.linalg.norm(M[0]), np.linalg.norm(M[1])
    shear = math.degrees(math.asin(max(-1, min(1, float(M[0] @ M[1]) / (sx * sy)))))
    return dict(face=face["id"], mode="poster",
                affine=dict(matrix=np.round(M, 6).tolist(), scale_x=round(sx, 4), scale_y=round(sy, 4), shear_deg=round(shear, 3)),
                checks=dict(rms_cm=round(math.sqrt(sum(r["error_cm"] ** 2 for r in res) / len(res)), 2), residuals=res,
                            note="scale_x/scale_y near 1.000 and shear near 0: the print is true; large residuals: a sheet is shifted"),
                pois=[dict(id=p["id"], measured_cm=[round(v, 1) for v in (np.array([*ref[p["id"]], 1.0]) @ M)]) for p in pois])


def main():
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("all_pois"); ap.add_argument("anchors"); ap.add_argument("-o", "--out")
    a = ap.parse_args()
    allp = json.load(open(a.all_pois, encoding="utf-8")); anc = json.load(open(a.anchors, encoding="utf-8"))
    face, ref, pois = face_points(allp, anc["face"])
    keys = ("x", "y", "z") if anc.get("mode", "world") == "world" else ("x", "y")
    anc["points"] = [p for p in anc["points"] if all(p.get(k) is not None for k in keys)]   # template rows not filled yet
    unknown = [p["ref"] for p in anc["points"] if p["ref"] not in ref]
    if unknown: print("ignored (not on this face):", unknown, file=sys.stderr)
    out = (fit_world if anc.get("mode", "world") == "world" else fit_poster)(face, ref, pois, anc["points"])
    txt = json.dumps(out, indent=1, ensure_ascii=False)
    if a.out: open(a.out, "w", encoding="utf-8").write(txt)
    c = out["checks"]
    print(f"{out['face']} ({out['mode']}): {len(out['pois'])} POIs placed | residual rms {c['rms_cm']} cm, max {max(r['error_cm'] for r in c['residuals'])} cm")
    if out["mode"] == "world": print(f"scale {out['pose']['scale']} | top-left {out['pose']['top_left']} | normal {out['pose']['normal']}")
    else: print(f"scale x {out['affine']['scale_x']}, y {out['affine']['scale_y']}, shear {out['affine']['shear_deg']} deg")
    if not a.out: print(txt)


if __name__ == "__main__":
    main()
