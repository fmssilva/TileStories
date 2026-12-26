#!/usr/bin/env python3
"""Side-by-side sheets: mockup | Unity, one per screen, plus an empty diff-list table (markdown).

Run: python tools/sheet.py <screens.json | domains/<d>/_<d>.md> [--unity-dir DIR] [--out DIR] [--only id,id]
     python tools/sheet.py --skin <skin.json>   option sheets (U-WC2-7b): per part, rows = options, columns = mockup | 4 looks,
  a close-up row under each; skin_<id>.jpg + skin.jpg + index.html; red when two options' close-ups differ by < MIN_DIFF in their most-changed region (REGIONS).
  screens.json  design_review/<d>/screens/screens.json (paths are repo-root relative; see its "_about").
  --unity-dir   folder with fresh Unity prints named <screen id>.png|jpg; wins over the json "unity" path.
  --out         output folder (default: ./sheets_out; use a scratch folder, never commit it).
Writes <out>/<id>.jpg and <out>/diff_list.md. A screen with no Unity print gets a grey "no Unity print" half.
Diff-list classes (Refresh §2.7): igual / ainda não feito <bloco> / errado -> corrigido antes do commit.
Needs Pillow (pip install pillow).
"""
import argparse
import json
import re
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFont, ImageStat

ROOT = Path(__file__).resolve().parent.parent
H = 1100           # print box height
W = 620            # print box width
BAR = 84           # label band height
GAP = 24


def font(size):
    for name in ("arial.ttf", "DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            pass
    return ImageFont.load_default()


def load(path, label_missing, crop_looks=False):
    if path and (ROOT / path).is_file():
        im = Image.open(ROOT / path).convert("RGB")
        if crop_looks and im.width > 1.6 * im.height:  # a 4-look strip: judge the Premium light quarter
            im = im.crop((0, 0, im.width // 4, im.height))
        k = min(H / im.height, W / im.width)  # fit a box: a head strip stays readable
        return im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
    im = Image.new("RGB", (int(H * 0.46), H), (200, 200, 200))
    ImageDraw.Draw(im).text((24, H // 2), label_missing, fill=(60, 60, 60), font=font(34))
    return im


def find_unity(sc, unity_dir):
    if unity_dir:
        for ext in ("png", "jpg", "jpeg"):
            p = Path(unity_dir) / f"{sc['id']}.{ext}"
            if p.is_file():
                try:
                    return str(p.resolve().relative_to(ROOT))
                except ValueError:
                    return str(p.resolve())
    return sc.get("unity")


def make(sc, unity_dir, out):
    left = load(sc.get("mockup"), "no mockup print", crop_looks=True)
    upath = find_unity(sc, unity_dir)
    right = load(upath, "no Unity print")
    w = left.width + right.width + GAP * 3
    sheet = Image.new("RGB", (w, max(left.height, right.height) + BAR + GAP), (245, 245, 245))
    d = ImageDraw.Draw(sheet)
    f = font(28)
    rx = left.width + GAP * 2
    d.text((GAP, 8), "maqueta", fill=(20, 20, 20), font=f)
    d.text((GAP, 44), sc["id"], fill=(90, 90, 90), font=font(22))
    d.text((rx, 8), "Unity", fill=(20, 20, 20), font=f)
    d.text((rx, 44), Path(upath).name if upath else "-", fill=(90, 90, 90), font=font(22))
    sheet.paste(left, (GAP, BAR))
    sheet.paste(right, (left.width + GAP * 2, BAR))
    sheet.save(out / f"{sc['id']}.jpg", quality=88)


def diff_md(sc):
    ids = ", ".join(sc.get("decisions", [])) or "-"
    return (f"## {sc['id']} · {sc.get('name', '')}\n"
            f"Decisões: {ids} · folha: `{sc['id']}.jpg`\n\n"
            "| # | elemento | maqueta | Unity | classe (igual / ainda não feito <bloco> / errado) | decisão |\n"
            "|---|---|---|---|---|---|\n"
            "| 1 |  |  |  |  |  |\n\n")


def source(path):
    text = path.read_text(encoding="utf-8")
    if path.suffix != ".md":
        return json.loads(text)
    screens = []
    for part in re.split(r"(?m)^## (?=\d+\. )", text)[1:]:
        m = re.search(r"!\[agora\]\(([^)]+)\)", part)
        if m:
            p = (path.parent / m.group(1)).resolve()
            screens.append({"id": p.stem, "name": part.split("\n", 1)[0], "mockup": str(p)})
    return {"domain": path.stem.strip("_"), "screens": screens}


LOOKS = ("premium_light", "premium_dark", "playful_light", "playful_dark")
CELL_W, CELL_H, ZOOM = 240, 520, 300
MIN_DIFF = 0.03  # least colour difference between two options' close-ups, same look, in their most-changed region
REGIONS = 8  # the close-up cut in REGIONS x REGIONS: a small part (a chevron, a light) that changes reads as a change


def box(im, w, h, bg=(32, 32, 32)):
    k = min(w / im.width, h / im.height)
    im = im.resize((max(1, round(im.width * k)), max(1, round(im.height * k))), Image.LANCZOS)
    cell = Image.new("RGB", (w, h), bg)
    cell.paste(im, ((w - im.width) // 2, (h - im.height) // 2))
    return cell


def opened(path):
    return Image.open(path).convert("RGB") if path and Path(path).is_file() else None


def grey(w, h, words):
    im = Image.new("RGB", (w, h), (90, 90, 90))
    ImageDraw.Draw(im).text((10, h // 2), words, fill=(230, 230, 230), font=font(16))
    return im


def difference(a, b):
    """Mean colour difference in the most-changed of REGIONS x REGIONS regions (0..1)."""
    a, b = a.resize((128, 128)), b.resize((128, 128))
    d = ImageChops.difference(a, b).convert("L")
    s = 128 // REGIONS
    return max(ImageStat.Stat(d.crop((x, y, x + s, y + s))).mean[0] / 255 for x in range(0, 128, s) for y in range(0, 128, s))


def wide(im, w, h, bg=(32, 32, 32)):
    """The image at width w (its piece widths kept equal across a row), in a cell w x h."""
    k = w / im.width
    im = im.resize((w, max(1, round(im.height * k))), Image.LANCZOS)
    cell = Image.new("RGB", (w, h), bg)
    cell.paste(im, (0, (h - im.height) // 2))
    return cell


def noted(cell, words):
    if words:
        d = ImageDraw.Draw(cell)
        d.rectangle((0, 0, 12 + 11 * len(words), 30), fill=(0, 0, 0))
        d.text((6, 4), words, fill=(255, 230, 120), font=font(20))
    return cell


def skin_part(part, raw, root):
    """One part's sheet, its least option difference per look, and the prints it expected but did not find."""
    mock = opened(root / part["mockup"]) if part.get("mockup") else None
    crop = part.get("crop")
    cut = lambda box_: mock.crop(tuple(round(c * (mock.width if i % 2 == 0 else mock.height)) for i, c in enumerate(box_))) if mock and box_ else None
    mock_zoom, extra_zoom = cut(crop), cut(part.get("extra_crop"))
    mock_full = cut(part.get("mockup_crop")) or mock  # the mockup's picture alone, without its notes
    zooms = [""] + ([part["extra_zoom"]] if part.get("extra_zoom") else [])
    looks, pre = part.get("looks", LOOKS), part.get("prefix", part["id"] + "_")
    zoom_expected = not part.get("decided") and not part.get("no_zoom")
    rows, worst, missing = [], {}, []
    for k, opt in enumerate(part["options"]):
        label = opt + ("  (decided, not reopened)" if part.get("decided") else "  (rec.)" if k == 0 and len(part["options"]) > 1 else "")
        full = [box(mock_full, CELL_W, CELL_H) if mock and k == 0 else grey(CELL_W, CELL_H, "")]
        for look in looks:
            path = raw / f"{pre}{opt}__{look}.png"
            im = opened(path)
            if im is None:
                missing.append(path.name)
            full.append(box(im, CELL_W, CELL_H) if im else grey(CELL_W, CELL_H, "no print"))
        rows.append((label, full, CELL_H))
        for suffix in zooms:
            shown = extra_zoom if suffix else mock_zoom
            paths = [raw / f"{pre}{opt}{suffix}__{look}.zoom.png" for look in looks]
            shots = [opened(p) for p in paths]
            if suffix or zoom_expected:
                missing += [p.name for p, im in zip(paths, shots) if im is None]
            if not any(shots):
                continue
            notes = [(raw / f"{pre}{opt}{suffix}__{look}.note.txt") for look in looks]
            notes = [n.read_text(encoding="utf-8").strip() if n.is_file() else "" for n in notes]
            if part.get("same_width"):
                ims = [i for i in [shown] + shots if i]
                h = min(2 * ZOOM, max(round(ZOOM * i.height / i.width) for i in ims))
                close = [wide(shown, ZOOM, h) if shown and k == 0 else grey(ZOOM, h, "")]
                close += [noted(wide(im, ZOOM, h), n) if im else grey(ZOOM, h, "no close-up") for im, n in zip(shots, notes)]
            else:
                h = ZOOM
                close = [box(shown, ZOOM, ZOOM) if shown and k == 0 else grey(ZOOM, ZOOM, "")]
                close += [noted(box(im, ZOOM, ZOOM), n) if im else grey(ZOOM, ZOOM, "no close-up") for im, n in zip(shots, notes)]
            rows.append((label + " close-up" + (" " + suffix.strip("_") if suffix else ""), close, h))
    for look in ([] if part.get("decided") else looks):
        ims = [opened(raw / f"{pre}{o}__{look}.zoom.png") or opened(raw / f"{pre}{o}__{look}.png") for o in part["options"]]
        ims = [i for i in ims if i]
        pairs = [difference(ims[i], ims[j]) for i in range(len(ims)) for j in range(i + 1, len(ims))]
        if pairs:
            worst[look] = min(pairs)
    width = GAP + max(sum(c.width for c in cells) + GAP * len(cells) for _, cells, _ in rows)
    height = BAR + sum(h + 34 + GAP for _, _, h in rows)
    sheet = Image.new("RGB", (width, height), (24, 24, 24))
    d = ImageDraw.Draw(sheet)
    least = min(worst.values()) if worst else 0.0
    d.text((GAP, 10), f"{part['id']} · {part.get('name', '')}", fill=(240, 240, 240), font=font(30))
    d.text((GAP, 48), f"mockup: {part.get('mockup', '-')} · least option difference {least * 100:.1f} % (floor {MIN_DIFF * 100:.0f} %) · columns: mockup | "
           + " | ".join(looks), fill=(190, 190, 190), font=font(18))
    y = BAR
    for label, cells, h in rows:
        d.text((GAP, y + 6), label, fill=(240, 220, 160), font=font(22))
        x, y = GAP, y + 34
        for c in cells:
            sheet.paste(c, (x, y))
            x += c.width + GAP
        y += h + GAP
    return sheet, worst, missing


def skin(spec_path):
    spec = json.loads(Path(spec_path).read_text(encoding="utf-8"))
    raw, out = ROOT / spec["raw"], ROOT / spec["out"]
    out.mkdir(parents=True, exist_ok=True)
    blocks, red, html = [], [], ["<!DOCTYPE html><meta charset='utf-8'><title>Skin options</title><body style='background:#181818;color:#eee;font-family:sans-serif'>"]
    for part in spec["parts"]:
        sheet, worst, missing = skin_part(part, raw, ROOT)
        if missing:
            red.append(f"{part['id']}: {len(missing)} print(s) missing, first {missing[0]}")
            print(f"skin {part['id']}: MISSING {len(missing)}: " + ", ".join(missing[:6]))
        sheet.save(out / f"skin_{part['id']}.jpg", quality=86)
        if part.get("also"):
            sheet.save(out / part["also"], quality=86)
        blocks.append(sheet)
        least = min(worst.values()) if worst else 0.0
        ok = part.get("decided") or len(part["options"]) < 2 or least >= MIN_DIFF
        if not ok:
            red.append(f"{part['id']}: {least * 100:.1f} %")
        print(f"skin {part['id']}: least option difference {least * 100:.1f} % " + ("ok" if ok else "RED") + " · " + ", ".join(f"{k} {v * 100:.1f}" for k, v in worst.items()))
        html.append(f"<h2>{part['id']} · {part.get('name', '')}</h2><img src='skin_{part['id']}.jpg' style='max-width:100%'>")
    w = max(b.width for b in blocks)
    whole = Image.new("RGB", (w, sum(b.height for b in blocks)), (24, 24, 24))
    y = 0
    for b in blocks:
        whole.paste(b, (0, y))
        y += b.height
    whole.save(out / "skin.jpg", quality=82)
    (out / "index.html").write_text("".join(html), encoding="utf-8")
    print(f"skin: {len(blocks)} part sheet(s) + skin.jpg + index.html in {out}" + (" · RED: " + "; ".join(red) if red else ""))
    return 1 if red else 0


def main():
    if len(sys.argv) == 3 and sys.argv[1] == "--skin":
        return skin(sys.argv[2])
    ap = argparse.ArgumentParser()
    ap.add_argument("screens_json")
    ap.add_argument("--unity-dir")
    ap.add_argument("--out", default="sheets_out")
    ap.add_argument("--only", default="")
    a = ap.parse_args()
    data = source(Path(a.screens_json))
    only = {x for x in a.only.split(",") if x}
    out = Path(a.out)
    out.mkdir(parents=True, exist_ok=True)
    md = [f"# Folha maqueta | Unity · {data.get('domain', '')}\n\n"]
    n = 0
    for sc in data["screens"]:
        if only and sc["id"] not in only:
            continue
        make(sc, a.unity_dir, out)
        md.append(diff_md(sc))
        n += 1
    (out / "diff_list.md").write_text("".join(md), encoding="utf-8")
    print(f"sheet: {n} sheet(s) + diff_list.md in {out}")
    return 0 if n else 1


if __name__ == "__main__":
    sys.exit(main())
