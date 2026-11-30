"""Rebuild each printed zone at 22 px/cm (7920 / 6160 / 7040 x 2508 px) from the developer's crop PNG, with the rectification of
SourceMedia/Panorama/wall_photos/TileStories_impressao/v2/rectify.py (same algorithm, re-typed here: the panel is 114 cm tall in
every column), cropped to the printed range of v3/make_a3_v3.py (offsets 10 / 20 / 66 cm, 9 / 7 / 8 columns of 40 cm).
Checked against the v3 PDFs (tools/stitch_pdf.py): mean difference 0.5-0.6 grey levels, no shift.
Writes zone_<n>.png (lossless) and xmap_<n>.json (section-local cm -> strip cm) into <out_dir>; the kit keeps only previews.
Needs numpy, scipy, Pillow (Anaconda's base Python on this computer). Usage: make_zone_images.py <out_dir> [1 2 3]"""
import sys, json, numpy as np
from PIL import Image
from scipy.ndimage import map_coordinates, median_filter, uniform_filter1d
Image.MAX_IMAGE_PIXELS = None

WP = "C:/Users/franc/Desktop/TileStories/TileStories/SourceMedia/Panorama/wall_photos/"
PANEL_H, OUT_PXCM, STRIP_PXCM = 114.0, 22.0, 22.92
ZONES = {  # zone: crop file, crop start px and cm on the full strip, print offset cm, columns
    "1": ("tilestories_v3_zona1_x1580-2040cm_px36213-46756.png", 36213, 1580, 10.0, 9),
    "2": ("tilestories_v3_zona2_x170-550cm_px3896-12606.png", 3896, 170, 20.0, 7),
    "3": ("tilestories_v3_zona3_x850-1280cm_px19482-29337.png", 19482, 850, 66.0, 8),
}


def edges(a):
    W = a.shape[1]
    top = np.empty(W); bot = np.empty(W)
    for x in range(0, W, 8):
        s = a[:, max(0, x - 8):x + 8].mean(1) > 40
        top[x:x + 8] = np.argmax(s); bot[x:x + 8] = len(s) - np.argmax(s[::-1])
    k = 401
    top = uniform_filter1d(median_filter(top, k, mode="nearest"), k, mode="nearest")
    bot = uniform_filter1d(median_filter(bot, k, mode="nearest"), k, mode="nearest")
    return top, bot


def run(z, out):
    f, px0, cm0, off, cols = ZONES[z]
    rgb = np.asarray(Image.open(WP + f).convert("RGB"))
    top, bot = edges(rgb.mean(2))
    pxcm = (bot - top) / PANEL_H
    xcm = np.concatenate([[0], np.cumsum(1 / pxcm[:-1])])
    Wcm = float(xcm[-1])
    wcm = cols * 40.0
    assert off >= 0.2 and off + wcm + 0.2 <= Wcm, (z, off, wcm, Wcm)
    ow, oh = int(round(wcm * OUT_PXCM)), int(round(PANEL_H * OUT_PXCM))
    u = off + (np.arange(ow) + .5) / OUT_PXCM
    sx = np.interp(u, xcm, np.arange(len(xcm)))
    t = np.interp(sx, np.arange(len(top)), top); b = np.interp(sx, np.arange(len(bot)), bot)
    o = np.empty((oh, ow, 3), np.uint8)
    for y0 in range(0, oh, 256):
        v = (np.arange(y0, min(oh, y0 + 256)) + .5) / OUT_PXCM / PANEL_H
        SY = t[None, :] + v[:, None] * (b - t)[None, :]
        SX = np.broadcast_to(sx[None, :], SY.shape)
        for ch in range(3):
            o[y0:y0 + len(v), :, ch] = np.clip(map_coordinates(rgb[..., ch], [SY, SX], order=3, mode="nearest"), 0, 255)
    Image.fromarray(o).save(f"{out}/zone_{z}.png", optimize=True)
    # local cm (0..wcm, the print's frame = the CSV's frame) -> global cm on the full strip
    lx = np.arange(0, wcm + 0.001, 1.0)
    gpx = px0 + np.interp(off + lx, xcm, np.arange(len(xcm)))
    gcm = gpx / STRIP_PXCM
    meta = dict(zone=z, source=WP + f, crop_px0=px0, crop_cm0=cm0, print_offset_cm=off, cols=cols,
                width_cm=wcm, height_cm=PANEL_H, rect_width_cm=round(Wcm, 2), out_px=[ow, oh],
                pxcm_src_min=round(float(pxcm.min()), 3), pxcm_src_max=round(float(pxcm.max()), 3),
                top_px=[round(float(top.min()), 1), round(float(top.max()), 1)],
                bot_px=[round(float(bot.min()), 1), round(float(bot.max()), 1)],
                global_x_cm_at_local=[round(float(g), 2) for g in gcm])
    json.dump(meta, open(f"{out}/xmap_{z}.json", "w"), indent=1)
    print(z, {k: v for k, v in meta.items() if k != "global_x_cm_at_local"},
          "global", round(float(gcm[0]), 2), "->", round(float(gcm[-1]), 2), flush=True)


if __name__ == "__main__":
    for z in (sys.argv[2:] or ["1", "2", "3"]):
        run(z, sys.argv[1])
