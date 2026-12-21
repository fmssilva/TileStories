#!/usr/bin/env python3
"""Contrast between surface steps on Unity prints: WCAG ratio of a point inside each part vs a point just outside it (its parent or the wall).

Run: python tools/surface_contrast.py <prints dir> <out.md> [--pages p1,p2,...] [--ink]
  --ink  text and icon contrast instead (KIT-U3): every TsText/TsIcon on the page, read per word (default): the glyphs split into
         lines, words (gaps) and letters (columns); letter = its ink vs the median of the ground under it (glyphs + 1 px removed);
         a word passes if the median of its letters >= 5.0 and no letter < 3.0; icons: median >= 3.0. Worst word per item.
  --strict  with --ink: the old worst case, ink vs the 5th/95th percentile of the whole box's ground.
  <prints dir>  folder with <page>_<style>_<mode>_phone.png + .json (the gallery's rects, print pixels).
Pairs and sample points mirror kit_types/contrast_r3.js (data-in = fraction inside, data-out = fraction across, points above the top).
Needs Pillow.
"""
import argparse
import json
from pathlib import Path

from PIL import Image

LOOKS = [("premium", "light", "Premium claro"), ("premium", "dark", "Premium escuro"),
         ("playful", "light", "Playful claro"), ("playful", "dark", "Playful escuro")]
PAGES = {"demolevel1": "normal", "demolevel1dark": "interior", "demolevel4": "normal", "demolevel4dark": "interior"}
# name, label, inside (fx, fy), outside (fx, points above the top), target, edge
PAIRS = [
    ("panel", "panel n1 vs wall", (0.5, 0.03), (0.5, 5), 1.25, False),
    ("filters", "filters n2 vs panel n1", (0.5, 0.3), (0.5, 6), 1.25, False),
    ("segmented", "segmented sunk vs filters n2", (0.75, 0.5), (0.75, 5), 1.25, False),
    ("timeline", "timeline sunk vs filters n2", (0.5, 0.42), (0.5, 7), 1.25, False),
    ("timeline", "timeline sunk top edge vs filters n2", None, (0.5, 7), 1.6, True),
    ("day", "day n3 vs timeline sunk", (0.3, 0.25), (0.3, 8), 1.25, False),
    ("notice", "notice inverse vs wall", (0.5, 0.5), (0.5, 6), 1.25, False),
]
SCALE = 2


def lum(rgb):
    def ch(c):
        c = c / 255.0
        return c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4
    r, g, b = (ch(v) for v in rgb[:3])
    return 0.2126 * r + 0.7152 * g + 0.0722 * b


def ratio(a, b):
    la, lb = lum(a), lum(b)
    return (max(la, lb) + 0.05) / (min(la, lb) + 0.05)


def mean(im, x, y, r=3):
    px = [im.getpixel((min(im.width - 1, max(0, x + dx)), min(im.height - 1, max(0, y + dy)))) for dx in range(-r, r + 1) for dy in range(-r, r + 1)]
    return tuple(sum(p[i] for p in px) / len(px) for i in range(3))


def rect(rects, name):
    for e in rects:
        if e["name"] == name and e["type"] == "VisualElement":
            return e
    raise KeyError(name)


def measure(png, js):
    im = Image.open(png).convert("RGB")
    rects = json.loads(Path(js).read_text(encoding="utf8"))
    out = []
    for name, label, inside, outside, target, edge in PAIRS:
        e = rect(rects, name)
        ox = int(e["x"] + outside[0] * e["w"])
        out_c = mean(im, ox, int(e["y"] - outside[1] * SCALE))
        if edge:
            rows = [mean(im, ox, int(e["y"] + dy), 1) for dy in range(0, int(3 * SCALE))]
            in_c = min(rows, key=lum) if lum(out_c) > 0.18 else max(rows, key=lum)
        else:
            in_c = mean(im, int(e["x"] + inside[0] * e["w"]), int(e["y"] + inside[1] * e["h"]))
        out.append((label, target, ratio(in_c, out_c)))
    return out


def worst_bg(im, box, ink):
    """The text's worst ground: the 5th or 95th luminance percentile of the box's pixels off the glyphs (glyph mask grown by 1 px), the one nearer the ink."""
    from PIL import ImageFilter
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0, x1 + 1, y1 + 1))
    ls = [lum(c) for c in crop.getdata()]
    li = lum(ink)
    mid = sorted(ls)[len(ls) // 2]
    span = abs(li - mid) * 0.3
    mask = Image.new("L", crop.size)
    mask.putdata([255 if abs(l - mid) > span and (l - mid) * (li - mid) > 0 else 0 for l in ls])
    mask = mask.filter(ImageFilter.MaxFilter(3))
    bg = sorted(l for l, m in zip(ls, mask.getdata()) if m == 0) or sorted(ls)
    lo, hi = bg[len(bg) * 5 // 100], bg[min(len(bg) - 1, len(bg) * 95 // 100)]
    return hi if li > mid else lo


def glyph_mask(crop, ink):
    """Glyph pixels of a text box: off the box's median toward the ink by more than 30 % of the gap; returns (mask, lums)."""
    ls = [lum(c) for c in crop.getdata()]
    li, mid = lum(ink), sorted(ls)[len(ls) // 2]
    span = abs(li - mid) * 0.3
    mask = Image.new("L", crop.size)
    mask.putdata([255 if abs(l - mid) > span and (l - mid) * (li - mid) > 0 else 0 for l in ls])
    return mask, ls


def runs(flags, gap=1):
    """Index runs of True, split by at least `gap` False in a row."""
    out, start, off = [], None, 0
    for i, f in enumerate(list(flags) + [False] * gap):
        if f:
            start, off = (i if start is None else start), 0
        elif start is not None:
            off += 1
            if off >= gap:
                out.append((start, i - off + 1))
                start, off = None, 0
    return out


def word_ratio(im, box, ink, icon):
    """Reading contrast: the worst word's letter median (or the failing letter when one is under 3.0); icons: the median of all cells."""
    from PIL import ImageFilter
    x0, y0, x1, y1 = box
    crop = im.crop((x0, y0, x1 + 1, y1 + 1))
    w, h = crop.size
    mask, ls = glyph_mask(crop, ink)
    grown = list(mask.filter(ImageFilter.MaxFilter(3)).getdata())
    m = list(mask.getdata())
    li = lum(ink)

    def cell(cx0, cx1, cy0, cy1):
        bg = sorted(ls[y * w + x] for y in range(cy0, cy1) for x in range(cx0, cx1) if not grown[y * w + x])
        if not bg:
            return None
        b = bg[len(bg) // 2]
        return (max(li, b) + 0.05) / (min(li, b) + 0.05)

    words = []
    for ly0, ly1 in runs([any(m[y * w + x] for x in range(w)) for y in range(h)]):
        cols = [any(m[y * w + x] for y in range(ly0, ly1)) for x in range(w)]
        word_gap = max(2, (ly1 - ly0) // 3)
        for wx0, wx1 in runs(cols, word_gap):
            letters = [r for r in (cell(wx0 + a, wx0 + b, ly0, ly1) for a, b in runs(cols[wx0:wx1])) if r]
            if letters:
                letters.sort()
                words.append((letters[len(letters) // 2], letters[0]))
    if not words:
        r = cell(0, w, 0, h)
        return r if r else ratio(ink, ink)
    if icon:
        meds = sorted(med for med, _ in words)
        return meds[len(meds) // 2]
    return min(low if low < 3.0 else med for med, low in words)


FADE_STRIP = 28  # --ts-fade-strip (TsScroll.FadeStripToken): the strip at a scroll's foot where it fades what it cuts (U-KIT-CLEAN row 8)


def _inside(n, e):
    return n["x"] <= e["x"] and n["y"] <= e["y"] and n["x"] + n["w"] >= e["x"] + e["w"] and n["y"] + n["h"] >= e["y"] + e["h"]


def cut_by_scroll(e, rects):
    """A text a TsScroll cuts (in its foot's fade strip, or under its foot: clipped) is not read until scrolled: not measured.
    A text that belongs to an element below the foot (the item bar's count, a badge) is still measured; a text in the scroll above its strip too."""
    for s in rects:
        if s["type"] != "TsScroll":
            continue
        foot = s["y"] + s["h"]
        if s["x"] <= e["x"] < s["x"] + s["w"] and e["y"] >= s["y"] and e["y"] + e["h"] > foot - FADE_STRIP:
            return not any(n is not e and n["type"] not in ("TsText", "TsIcon") and n["y"] >= foot and _inside(n, e) for n in rects)
    return False


def ink_rows(png, js, worst=False, strict=None):
    """Per item (worst instance per label): (target, ratio). worst=True: reading metric per word, or the old worst case with strict=True."""
    im = Image.open(png).convert("RGB")
    rects = json.loads(Path(js).read_text(encoding="utf8"))
    named = [e for e in rects if e["name"] and e["type"] not in ("TsText", "TsIcon", "TsVolume", "TsGlint", "TsRoughFrame")]
    out = {}
    for e in rects:
        if e["type"] not in ("TsText", "TsIcon") or e["w"] < 4 or e["h"] < 4 or cut_by_scroll(e, rects):
            continue
        x0, y0, x1, y1 = int(e["x"]), int(e["y"]), int(e["x"] + e["w"]) - 1, int(e["y"] + e["h"]) - 1
        if "ts-celebrate__stamp" in e.get("classes", ""):  # a tilted plate (--ts-tilt-celebrate): its box corners hold the picture; read its centre
            dx, dy = (x1 - x0) // 5, (y1 - y0) // 4
            x0, y0, x1, y1 = x0 + dx, y0 + dy, x1 - dx, y1 - dy
        if x0 < 0 or y0 < 0 or x1 >= im.width or y1 >= im.height:
            continue
        ring = [im.getpixel((x, y)) for x in range(x0, x1 + 1) for y in (y0, y1)] + [im.getpixel((x, y)) for y in range(y0, y1 + 1) for x in (x0, x1)]
        ring.sort(key=lum)
        bg = ring[len(ring) // 2]
        lb = lum(bg)
        px = [im.getpixel((x, y)) for x in range(x0, x1 + 1) for y in range(y0, y1 + 1)]
        px.sort(key=lambda c: abs(lum(c) - lb), reverse=True)
        top = px[:max(1, len(px) // 50)]
        ink = tuple(sum(c[i] for c in top) / len(top) for i in range(3))
        host = min((n for n in named if n["x"] <= e["x"] and n["y"] <= e["y"] and n["x"] + n["w"] >= e["x"] + e["w"] and n["y"] + n["h"] >= e["y"] + e["h"]),
                   key=lambda n: n["w"] * n["h"], default=None)
        label = (host["name"] + " > " if host else "") + (e["name"] or e["type"])
        target = 3.0 if e["type"] == "TsIcon" else 5.0
        if not worst:
            r = ratio(ink, bg)
        elif strict:
            wb = worst_bg(im, (x0, y0, x1, y1), ink)
            r = (max(lum(ink), wb) + 0.05) / (min(lum(ink), wb) + 0.05)
        else:
            r = word_ratio(im, (x0, y0, x1, y1), ink, e["type"] == "TsIcon")
        if label not in out or r < out[label][1]:
            out[label] = (target, r)
    return out


def ink_main(folder, out, pages, strict=False):
    lines = ["# Text and icon contrast, measured on the Unity prints", "",
             "Generated by `tools/surface_contrast.py --ink` from `" + folder.as_posix() + "`: each TsText/TsIcon, " +
             ("its ink vs the 5th/95th percentile of the ground behind the glyphs (--strict)." if strict else
              "read per word: letter = ink vs the median ground under it; word = median of its letters, a letter under 3.0 fails it."),
             "Worst instance per label. Targets: text 5.0, icon 3.0 (KIT-FIX).", ""]
    red = 0
    for page in pages:
        cols = [ink_rows(folder / f"{page}_{s}_{m}_phone.png", folder / f"{page}_{s}_{m}_phone.json", True, strict) for s, m, _ in LOOKS]
        labels = sorted(set().union(*cols))
        lines += ["## Page: " + page, "", "| Text or icon | target | " + " | ".join(l[2] for l in LOOKS) + " |", "|---|---|" + "---|" * len(LOOKS)]
        for label in labels:
            target = next(c[label][0] for c in cols if label in c)
            cells = []
            for c in cols:
                if label not in c:
                    cells.append("-")
                    continue
                v = c[label][1]
                red += 0 if v >= target else 1
                cells.append(f"{v:.2f}" + ("" if v >= target else " **below**"))
            lines.append(f"| {label} | {target} | " + " | ".join(cells) + " |")
        lines.append("")
    lines.append(f"Below target: {red}.")
    Path(out).write_text("\n".join(lines) + "\n", encoding="utf8")
    print(f"{out}: {red} below target")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("prints")
    ap.add_argument("out")
    ap.add_argument("--pages", default=",".join(PAGES))
    ap.add_argument("--ink", action="store_true")
    ap.add_argument("--strict", action="store_true")
    a = ap.parse_args()
    folder = Path(a.prints)
    if a.ink:
        ink_main(folder, a.out, a.pages.split(","), a.strict)
        return
    lines = ["# U-CL-KIT-U1 · contrast between steps, measured on the Unity prints",
             "", "Generated by `tools/surface_contrast.py` from `" + folder.as_posix() + "` (WCAG ratio, 7x7 px means at 2x).", ""]
    red = 0
    for page in a.pages.split(","):
        lines += ["## Wall: " + PAGES.get(page, page), "", "| Pair | target | " + " | ".join(l[2] for l in LOOKS) + " |",
                  "|---|---|" + "---|" * len(LOOKS)]
        cols = [measure(folder / f"{page}_{s}_{m}_phone.png", folder / f"{page}_{s}_{m}_phone.json") for s, m, _ in LOOKS]
        for i, (label, target, _) in enumerate(cols[0]):
            cells = []
            for c in cols:
                v = c[i][2]
                ok = v >= target
                red += 0 if ok else 1
                cells.append(f"{v:.2f}" + ("" if ok else " **below**"))
            lines.append(f"| {label} | {target} | " + " | ".join(cells) + " |")
        lines.append("")
    lines.append(f"Below target: {red}.")
    Path(a.out).write_text("\n".join(lines) + "\n", encoding="utf8")
    print(f"{a.out}: {red} below target")


if __name__ == "__main__":
    main()
