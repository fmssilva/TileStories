import numpy as np
from PIL import Image
wall = Image.open(r"C:/Users/franc/Desktop/TileStories/proj_guides/design_examples/glass_panels/v8_mock/wall.jpg").convert("RGB")
W = 1180 * wall.width / wall.height
ox, oy = (390 - W) * 0.36, (540 - 1180) * 0.46
scale = wall.height / 1180
def ground(x0, y0, x1, y1):
    box = (int((x0 - ox) * scale), int((y0 - oy) * scale), int((x1 - ox) * scale), int((y1 - oy) * scale))
    return np.asarray(wall.crop(box), dtype=float).reshape(-1, 3) / 255.0
lin = lambda c: np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4)
srgb = lambda c: np.where(c <= 0.0031308, c * 12.92, 1.055 * np.power(np.clip(c, 0, 1), 1 / 2.4) - 0.055)
def seen(face, a, g):
    F = np.array(face) / 255.0
    T = a * F + (1 - a) * g
    best = min((np.abs(srgb(b * lin(F) + (1 - b) * lin(g)) - T).mean(), b) for b in np.arange(0.30, 1.0001, 0.005))
    return round(best[1], 3), T, round(best[0] * 255, 2)
looks = {
 "premium_light": dict(panel=((251,250,247),.72), nested=((250,248,244),.90), disc=((251,250,247),.80), bar=((251,250,247),.62)),
 "premium_dark":  dict(panel=((26,27,30),.74), nested=((12,11,10),.80), disc=((30,31,35),.72), bar=((26,27,30),.70)),
 "playful_light": dict(panel=((251,250,247),.72), nested=((250,248,244),.90), disc=((251,250,247),.80), bar=((251,250,247),.62)),
 "playful_dark":  dict(panel=((38,46,107),.78), nested=((24,32,80),.82), disc=((38,46,107),.80), bar=((38,46,107),.76)),
}
for look, d in looks.items():
    g = ground(16, 24, 374, 438)
    pa, T, e1 = seen(*d["panel"], g)
    na, _, e2 = seen(*d["nested"], T)
    da, _, e3 = seen(*d["disc"], T)
    ba, _, e4 = seen(*d["bar"], g)
    print(look, "panel", d["panel"][1], "->", pa, "err", e1, "| nested", d["nested"][1], "->", na, e2, "| disc", d["disc"][1], "->", da, e3, "| bar", d["bar"][1], "->", ba, e4)
