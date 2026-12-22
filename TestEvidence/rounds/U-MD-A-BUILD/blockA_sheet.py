"""U-MD-A-BUILD sheet: per screen one row = mockup | Unity PL PD PlL PlD, a band saying what to look at. Out: blockA_sheet.jpg (+ rows/<id>.jpg)."""
import sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(r"C:/Users/franc/Desktop/TileStories")
RAW = ROOT / "TileStories/TestEvidence/U-MD-A-BUILD/raw"
OUT = ROOT / "TestEvidence/rounds/U-MD-A-BUILD"
SCR = ROOT / "proj_guides/domains/media/screens"
PAIRS = ["premium_light", "premium_dark", "playful_light", "playful_dark"]
LOOKS = ["PL", "PD", "PlL", "PlD"]
H, BAND, GAP = 640, 64, 12
ROWS = [
    ("md-01 §1 galeria", "M3: 1.a peca grande, video alto ao lado do 3D e do 360; esqueleto do kit TsScrollPage", "md-01-gallery-s.jpg", "a1_gallery"),
    ("md-01 §1 audio", "M3: a linha larga do audio (AUDIO · 3:11 · 3 CHAPTERS, ▶)", "md-01-gallery-s.jpg", "a2_gallery_audio"),
    ("md-22 §2 filtros", "Q1 um so vidro; Q4 segmentado compacto; segunda linha fechada (Q7)", "filtros.jpg", "b1_filters"),
    ("md-22 §2 segunda linha", "Q7: 1755 escolhido, a segunda linha aberta; Q5 ponto escolhido", "filtros.jpg", "b2_filters_second_line"),
    ("md-03 §3 linha do tempo", "M2: o fio ate ao fim em cada cabecalho; Q3 ano da parede na face do acento", "timeline.jpg", "c1_timeline"),
    ("md-03 §3 fim", "M1: a ultima faixa «Undated» com os itens sem data", "timeline.jpg", "c2_timeline_end"),
    ("md-02 §4 doca alta", "Q8 a pega visivel; sem «● N» na doca alta (Q2); sem Roomy (Q6)", "md-02-gallery-wall.jpg", "d1_dock"),
    ("md-28 §5 doca baixa", "a fita: «N media · ● N on the wall» + filtros", "md-28-dock-shrink.jpg", "e1_dock_low"),
]


def font(n, bold=False):
    for f in (("arialbd.ttf" if bold else "arial.ttf"), "DejaVuSans.ttf"):
        try:
            return ImageFont.truetype(f, n)
        except OSError:
            pass
    return ImageFont.load_default()


def fit(path):
    if not path.is_file():
        im = Image.new("RGB", (300, H), (200, 200, 200))
        ImageDraw.Draw(im).text((10, 10), "missing", fill="black", font=font(20))
        return im
    im = Image.open(path).convert("RGB")
    return im.resize((round(im.width * H / im.height), H), Image.LANCZOS)


def row(title, sub, mock, name):
    ims = [fit(SCR / mock)] + [fit(RAW / f"{name}_{p}.png") for p in PAIRS]
    labels = ["MAQUETA"] + ["UNITY " + l for l in LOOKS]
    w = sum(i.width for i in ims) + GAP * (len(ims) + 1)
    out = Image.new("RGB", (w, BAND + 30 + H + GAP), "white")
    d = ImageDraw.Draw(out)
    d.text((GAP, 8), title, fill="black", font=font(28, True))
    d.text((GAP, 40), sub, fill=(70, 70, 70), font=font(18))
    x = GAP
    for im, lab in zip(ims, labels):
        d.text((x, BAND + 4), lab, fill=(150, 30, 30) if lab.startswith("MAQ") else (20, 60, 140), font=font(18, True))
        out.paste(im, (x, BAND + 30))
        x += im.width + GAP
    return out


rows = [(r[3], row(*r)) for r in ROWS]
(OUT / "rows").mkdir(parents=True, exist_ok=True)
for name, r in rows:
    r.save(OUT / "rows" / f"{name}.jpg", quality=85)
w = max(r.width for _, r in rows)
sheet = Image.new("RGB", (w, 90 + sum(r.height + 6 for _, r in rows)), (230, 230, 230))
d = ImageDraw.Draw(sheet)
d.text((GAP, 10), "U-MD-A-BUILD · bloco A (galeria §1–5): maqueta | Unity 4 looks", fill="black", font=font(34, True))
d.text((GAP, 52), "Prints Unity reais (MediaGallerySceneTests.Prints_BlockA), 390×844 pt, parede plana normal", fill=(60, 60, 60), font=font(20))
y = 90
for _, r in rows:
    sheet.paste(r, (0, y))
    y += r.height + 6
sheet.save(OUT / "blockA_sheet.jpg", quality=82)
print("wrote", OUT / "blockA_sheet.jpg", sheet.size)
