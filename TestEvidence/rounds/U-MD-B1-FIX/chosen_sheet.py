"""U-MD-B1-FIX: chosen.jpg = mockup md-16 | the 4 looks (s13_points: point 2 chosen) and a 5x zoom of the chosen point and its gold frame.
In: TileStories/TestEvidence/U-CL-PROP-MEDIA/final/<shot>_<pair>_normal.png. Usage: python chosen_sheet.py X Y W H (the zoom crop, print pixels)."""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(r"C:/Users/franc/Desktop/TileStories")
RAW = ROOT / "TileStories/TestEvidence/U-CL-PROP-MEDIA/final"
MOCK = ROOT / "proj_guides/domains/media/screens/md-16-points-links.jpg"
OUT = ROOT / "TestEvidence/rounds/U-MD-B1-FIX"
PAIRS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
LOOKS = ["Premium claro", "Premium escuro", "Playful claro", "Playful escuro"]
X, Y, W, H = (int(v) for v in sys.argv[1:5])


def font(n):
    for f in ("arialbd.ttf", "DejaVuSans.ttf"):
        try: return ImageFont.truetype(f, n)
        except OSError: pass
    return ImageFont.load_default()


def fit(im, h):
    return im.resize((round(im.width * h / im.height), h), Image.LANCZOS)


PH, BAND, GAP, Z = 700, 64, 14, 5
full = [fit(Image.open(MOCK).convert("RGB"), PH)] + [fit(Image.open(RAW / f"s13_points_{p}_normal.png").convert("RGB"), PH) for p in PAIRS]
zoom = [Image.open(RAW / f"s13_points_{p}_normal.png").convert("RGB").crop((X, Y, X + W, Y + H)).resize((W * Z, H * Z), Image.LANCZOS) for p in PAIRS]
row1 = sum(i.width for i in full) + GAP * 6
row2 = sum(i.width for i in zoom) + GAP * 5
sheet = Image.new("RGB", (max(row1, row2), BAND * 2 + 60 + PH + H * Z + GAP * 3), "white")
d = ImageDraw.Draw(sheet)
d.text((GAP, 14), "§13 ponto escolhido: aro branco, linha azul por fora, brilho branco; moldura dourada; o numero ao lado da moldura", fill="black", font=font(26))
x = GAP
for im, lab in zip(full, ["MAQUETA"] + ["UNITY " + l for l in LOOKS]):
    d.text((x, BAND + 2), lab, fill=(150, 30, 30) if lab == "MAQUETA" else (20, 60, 140), font=font(18))
    sheet.paste(im, (x, BAND + 28)); x += im.width + GAP
y = BAND + 28 + PH + GAP
d.text((GAP, y + 8), "Zoom x5 do ponto 2 escolhido e da sua moldura, nos 4 looks (devem ser iguais)", fill="black", font=font(26))
x, y = GAP, y + BAND
for im, lab in zip(zoom, LOOKS):
    d.text((x, y - 24), lab, fill=(20, 60, 140), font=font(18))
    sheet.paste(im, (x, y)); x += im.width + GAP
sheet.save(OUT / "chosen.jpg", quality=88)
print("chosen.jpg", sheet.size)
