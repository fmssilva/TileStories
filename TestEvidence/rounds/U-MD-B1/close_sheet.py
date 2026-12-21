"""U-MD-B1 close: unity/md-06,07,09,11,13.jpg (4 looks side by side, the README's format) and b1_sheet.jpg (mockup | 4 looks per section,
the chosen point's look: U-MD-B1-FIX chosen.jpg). In: TileStories/TestEvidence/U-CL-PROP-MEDIA/final/<shot>_<pair>_normal.png."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(r"C:/Users/franc/Desktop/TileStories")
RAW = ROOT / "TileStories/TestEvidence/U-CL-PROP-MEDIA/final"
MD = ROOT / "proj_guides/domains/media"
OUT = ROOT / "TestEvidence/rounds/U-MD-B1"
PAIRS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
LOOKS = ["Premium claro", "Premium escuro", "Playful claro", "Playful escuro"]
SECTIONS = [("md-06", "s06_item", "item-aspeto.jpg", "§6 bloco do item a1: um vidro, comandos sem painel, andar do item afundado"),
            ("md-07", "s07_video", "md-03-item-video.jpg", "§7 video: sem espaco entre o video e os comandos; Make it yours no fim"),
            ("md-09", "s09_3d", "md-05-item-3d.jpg", "§9 3D: titulo The Ribeira Palace, lista fechada"),
            ("md-11", "s11_then_now", "md-07-item-then-now.jpg", "§11 entao e agora: sem olho, o texto do painel"),
            ("md-13", "s13_points", "md-16-points-links.jpg", "§13 pontos: cor por numero, anel, moldura dourada, ponto 2 aberto com a ligacao")]


def font(n, bold=False):
    for f in (("arialbd.ttf" if bold else "arial.ttf"), "DejaVuSans.ttf"):
        try: return ImageFont.truetype(f, n)
        except OSError: pass
    return ImageFont.load_default()


def fit(path, h):
    im = Image.open(path).convert("RGB")
    return im.resize((round(im.width * h / im.height), h), Image.LANCZOS)


def strip(shot, h, gap=0):
    ims = [fit(RAW / f"{shot}_{p}_normal.png", h) for p in PAIRS]
    out = Image.new("RGB", (sum(i.width for i in ims) + gap * 3, h), "white")
    x = 0
    for im in ims:
        out.paste(im, (x, 0)); x += im.width + gap
    return out


for md, shot, _, _ in SECTIONS:
    s = strip(shot, 430)
    s.save(MD / "unity" / f"{md}.jpg", quality=88)

H, BAND, GAP = 640, 64, 14
rows = []
for md, shot, mock, title in SECTIONS + [("link", "s13_link", "md-16-points-links.jpg", "§13 o painel desliza: ponto 2 aberto com a ligacao 3D · The palace in 3D")]:
    ims = [fit(MD / "screens" / mock, H)] + [fit(RAW / f"{shot}_{p}_normal.png", H) for p in PAIRS]
    labels = ["MAQUETA"] + ["UNITY " + l for l in LOOKS]
    w = sum(i.width for i in ims) + GAP * (len(ims) + 1)
    row = Image.new("RGB", (w, BAND + 30 + H + GAP), "white")
    d = ImageDraw.Draw(row)
    d.text((GAP, 14), title, fill="black", font=font(28, True))
    x = GAP
    for im, lab in zip(ims, labels):
        d.text((x, BAND + 4), lab, fill=(150, 30, 30) if lab == "MAQUETA" else (20, 60, 140), font=font(18, True))
        row.paste(im, (x, BAND + 30)); x += im.width + GAP
    rows.append(row)
W = max(r.width for r in rows)
sheet = Image.new("RGB", (W, sum(r.height for r in rows)), "white")
y = 0
for r in rows:
    sheet.paste(r, (0, y)); y += r.height
sheet.save(OUT / "b1_sheet.jpg", quality=85)
print("b1_sheet.jpg", sheet.size)
