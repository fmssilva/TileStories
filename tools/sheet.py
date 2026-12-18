#!/usr/bin/env python3
"""Side-by-side sheets: mockup | Unity, one per screen, plus an empty diff-list table (markdown).

Run: python tools/sheet.py <screens.json | domains/<d>/_<d>.md> [--unity-dir DIR] [--out DIR] [--only id,id]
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

from PIL import Image, ImageDraw, ImageFont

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


def main():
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
